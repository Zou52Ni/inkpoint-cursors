"""Validate the generated Inkpoint cursors without installing or activating them."""

import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SYSTEM = (
    "Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE "
    "SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person"
).split()
EXTRAS = (
    "ColResize RowResize ZoomIn ZoomOut Grab Grabbing Cell VerticalText Copy Alias ContextMenu"
).split()
STATIC = (32, 40, 48, 56, 64, 72, 80, 96, 112, 128)
ANIMATED = (32, 40, 48, 64, 80, 96)


def require(ok, message):
    if not ok:
        raise ValueError(message)


def chunks(data):
    """Walk RIFF children, skipping the padding byte after odd-sized chunks."""
    pos = 0
    while pos < len(data):
        tag, size = struct.unpack_from("<4sI", data, pos)
        end = pos + 8 + size
        require(end <= len(data), f"truncated {tag!r} chunk")
        yield tag, data[pos + 8:end]
        pos = end + size % 2


def animation(data):
    tag, size, kind = struct.unpack_from("<4sI4s", data)
    require((tag, size, kind) == (b"RIFF", len(data) - 8, b"ACON"), "invalid ANI header")
    blocks = dict(chunks(data[12:]))
    header = struct.unpack("<9I", blocks[b"anih"])
    require(header[:3] == (36, 24, 24) and header[7] > 0 and header[8] == 1,
            "expected 24 sequential frames with positive duration")
    items = blocks[b"LIST"]
    require(items[:4] == b"fram", "missing frame list")
    frames = [frame for tag, frame in chunks(items[4:]) if tag == b"icon"]
    require(len(frames) == 24, "expected 24 embedded cursors")
    return frames


def check_image(dib, n):
    require(struct.unpack_from("<IiiHHI", dib) == (40, n, 2*n, 1, 32, 0), "bad DIB header")
    stride = ((n + 31) // 32) * 4
    require(len(dib) == 40 + n * (4*n + stride), "incomplete pixels or AND mask")
    pixels = dib[40:40 + 4*n*n]
    alpha = pixels[3::4]
    require(0 in alpha and 255 in alpha, "blank or missing transparency")
    require(sum(32 < a < 224 for a in alpha) >= 8, "missing soft outer edges")
    # A blurred shadow alone must not pass as antialiasing on the black/white boundary.
    solid = [g for g, a in zip(pixels[1::4], alpha) if a >= 230]
    require(min(solid) < 96 and max(solid) > 160, "missing ink or outline")
    require(sum(32 < g < 224 for g in solid) >= 4, "aliased inner edges")
    return pixels


def check_file(path, animated):
    raw = path.read_bytes()
    frames = animation(raw) if animated else [raw]
    sizes = ANIMATED if animated else STATIC
    for frame in frames:
        require(struct.unpack_from("<3H", frame) == (0, 2, len(sizes)), "bad CUR header")
    hotspots = {}
    for index, n in enumerate(sizes):
        unique = set()
        for frame_index, frame in enumerate(frames):
            try:
                w, h, _, _, x, y, size, pos = struct.unpack_from("<4B2H2I", frame, 6 + index * 16)
                require(w == h == n, "unexpected dimensions or order")
                require(pos >= 6 + 16 * len(sizes) and pos + size <= len(frame), "bad DIB extent")
                require(x < n and y < n, f"hotspot ({x}, {y}) outside cursor")
                require(hotspots.setdefault(n, (x, y)) == (x, y), "hotspot shifts during animation")
                unique.add(check_image(frame[pos:pos + size], n))
            except (struct.error, ValueError) as error:
                raise ValueError(f"{n}px frame {frame_index + 1} - {error}") from error
        require(len(unique) == len(frames), f"repeated frames at {n}px")
        # Allow one pixel of rounding at both sizes.
        require(all(abs(a * 32 / n - b) <= 1 + 32 / n for a, b in zip(hotspots[n], hotspots[32])),
                f"misaligned hotspot at {n}px")
        if sys.platform == "win32":
            check_native(path, n, hotspots[n])
    return hotspots


if sys.platform == "win32":
    import ctypes as ct
    from ctypes import wintypes as wt

    class IconInfo(ct.Structure):
        _fields_ = [("icon", wt.BOOL), ("x", wt.DWORD), ("y", wt.DWORD),
                    ("mask", wt.HBITMAP), ("color", wt.HBITMAP)]

    class Bitmap(ct.Structure):
        _fields_ = [("kind", wt.LONG), ("width", wt.LONG), ("height", wt.LONG),
                    ("stride", wt.LONG), ("planes", wt.WORD), ("bits", wt.WORD),
                    ("data", ct.c_void_p)]

    user = ct.WinDLL("user32", use_last_error=True)
    gdi = ct.WinDLL("gdi32", use_last_error=True)
    user.LoadImageW.argtypes = [wt.HANDLE, wt.LPCWSTR, wt.UINT, ct.c_int, ct.c_int, wt.UINT]
    user.LoadImageW.restype = wt.HANDLE
    user.GetIconInfo.argtypes = [wt.HANDLE, ct.POINTER(IconInfo)]
    user.DestroyCursor.argtypes = [wt.HANDLE]
    gdi.GetObjectW.argtypes = [wt.HANDLE, ct.c_int, ct.POINTER(Bitmap)]
    gdi.DeleteObject.argtypes = [wt.HANDLE]

    def check_native(path, n, hotspot):
        # IMAGE_CURSOR and LR_LOADFROMFILE only load a private handle.
        cursor = user.LoadImageW(None, str(path), 2, n, n, 0x10)
        if not cursor:
            raise ValueError(f"Windows could not load {n}px - {ct.WinError(ct.get_last_error())}")
        info, bitmap = IconInfo(), Bitmap()
        try:
            require(user.GetIconInfo(cursor, ct.byref(info)), "GetIconInfo failed")
            require(gdi.GetObjectW(info.color, ct.sizeof(bitmap), ct.byref(bitmap)), "no color bitmap")
            require(not info.icon and (info.x, info.y) == hotspot, f"wrong Windows hotspot at {n}px")
            require(bitmap.width == bitmap.height == n, f"wrong Windows bitmap at {n}px")
        finally:
            if info.mask:
                gdi.DeleteObject(info.mask)
            if info.color:
                gdi.DeleteObject(info.color)
            user.DestroyCursor(cursor)


def main():
    points = {}
    for folder, roles in (("cursors", SYSTEM), ("extras", EXTRAS)):
        for role in roles:
            animated = role in ("AppStarting", "Wait")
            path = ROOT / folder / (role + (".ani" if animated else ".cur"))
            try:
                points[role] = check_file(path, animated)
            except (OSError, ValueError, KeyError, struct.error) as error:
                raise SystemExit(f"{path.name} - {error}") from error

    for group in (("Arrow", "Help", "AppStarting"), ("Pin", "Person"), ("ZoomIn", "ZoomOut")):
        for role in group[1:]:
            for n, hotspot in points[role].items():
                require(hotspot == points[group[0]][n], f"hotspots differ in {group} at {n}px")
    print(f"Passed {len(points)} cursors, including both 24-frame animations.")
    print("Windows loader passed." if sys.platform == "win32" else "Native checks require Windows.")


if __name__ == "__main__":
    main()
