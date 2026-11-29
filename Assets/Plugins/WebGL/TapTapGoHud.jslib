// TapTapGo HUD bridge: Unity (C# via DllImport __Internal) -> browser.
// Each entry forwards to window.TapTapGoHud when the page defines it,
// and silently no-ops otherwise (e.g. Unity's default template page).
mergeInto(LibraryManager.library, {
  TapTapGoLevel: function (levelPtr) {
    try {
      var name = UTF8ToString(levelPtr);
      if (window.TapTapGoHud && typeof window.TapTapGoHud.onLevel === "function") {
        window.TapTapGoHud.onLevel(name);
      }
    } catch (e) {}
  },
  TapTapGoCrash: function () {
    try {
      if (window.TapTapGoHud && typeof window.TapTapGoHud.onCrash === "function") {
        window.TapTapGoHud.onCrash();
      }
    } catch (e) {}
  },
  TapTapGoWin: function () {
    try {
      if (window.TapTapGoHud && typeof window.TapTapGoHud.onWin === "function") {
        window.TapTapGoHud.onWin();
      }
    } catch (e) {}
  },
  TapTapGoMuted: function (muted) {
    try {
      if (window.TapTapGoHud && typeof window.TapTapGoHud.onMuted === "function") {
        window.TapTapGoHud.onMuted(muted ? true : false);
      }
    } catch (e) {}
  }
});
