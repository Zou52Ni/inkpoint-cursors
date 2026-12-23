chrome.action.onClicked.addListener(async ({ id: tabId }) => {
  try {
    await chrome.scripting.executeScript({
      target: { tabId },
      files: ["art.js", "toggle.js"]
    });
  } catch {
    // Browser settings, extension stores and other protected pages block scripts.
    await chrome.action.setBadgeText({ tabId, text: "!" }).catch(() => {});
  }
});

chrome.runtime.onMessage.addListener((enabled, sender) => {
  if (sender.tab && typeof enabled === "boolean") {
    chrome.action.setBadgeText({
      tabId: sender.tab.id, text: enabled ? "ON" : ""
    }).catch(() => {});
  }
});
