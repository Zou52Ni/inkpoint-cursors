(() => {
  const art = globalThis.inkpointArt;
  delete globalThis.inkpointArt;
  if (globalThis.inkpointStop) {
    globalThis.inkpointStop();
    return;
  }

  // A paused cursor-only effect leaves the page's styles and animations intact.
  const cursors = new Map();
  const controller = new AbortController();
  const options = { capture: true, passive: true, signal: controller.signal };
  let current, target, frame;

  function clear() {
    if (current) current.effect.target = null;
    current = null;
    cancelAnimationFrame(frame);
    frame = null;
    target = null;
  }

  function update() {
    const element = target;
    // Read the underlying cursor after the page has handled the pointer event.
    clear();
    if (!element?.isConnected) return;
    const cursor = getComputedStyle(element).cursor;
    if (!Object.hasOwn(art, cursor)) return;
    if (!cursors.has(cursor)) {
      const value = art[cursor];
      const effect = new KeyframeEffect(null, { cursor: [value, value] },
                                       { duration: 1, fill: "both" });
      const animation = new Animation(effect);
      animation.currentTime = 0;
      cursors.set(cursor, animation);
    }
    current = cursors.get(cursor);
    current.effect.target = element;
  }

  function schedule(event) {
    if (event.pointerType === "touch") return;
    target = event.composedPath().find(node => node instanceof Element);
    if (!frame) frame = requestAnimationFrame(update);
  }

  function stop() {
    controller.abort();
    clear();
    delete globalThis.inkpointStop;
    chrome.runtime.sendMessage(false).catch(() => {});
  }

  for (const name of ["pointerover", "pointermove", "pointerdown", "pointerup"]) {
    window.addEventListener(name, schedule, options);
  }
  window.addEventListener("pointerout", event => {
    if (!event.relatedTarget) clear();
  }, options);
  window.addEventListener("pointercancel", clear, options);
  window.addEventListener("blur", clear, { signal: controller.signal });
  window.addEventListener("pagehide", stop, options);
  globalThis.inkpointStop = stop;
  chrome.runtime.sendMessage(true).catch(() => {});
})();
