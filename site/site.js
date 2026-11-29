(function () {
  var root = document.documentElement;

  function setTheme(theme) {
    root.setAttribute("data-theme", theme);
    try { localStorage.setItem("taptapgo:theme", theme); } catch (e) {}
    document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
      var dark = theme === "dark";
      button.setAttribute("aria-pressed", String(dark));
      button.setAttribute("aria-label", dark ? "Switch to light theme" : "Switch to dark theme");
      var label = button.querySelector("[data-theme-label]");
      if (label) label.textContent = dark ? "LIGHT" : "DARK";
    });
  }

  setTheme(root.getAttribute("data-theme") || "light");
  document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
    button.addEventListener("click", function () {
      setTheme(root.getAttribute("data-theme") === "dark" ? "light" : "dark");
    });
  });

  var dialog = document.getElementById("demo-dialog");
  document.querySelectorAll("[data-open-demo]").forEach(function (button) {
    button.addEventListener("click", function () { if (dialog && dialog.showModal) dialog.showModal(); });
  });
  document.querySelectorAll("[data-close-demo]").forEach(function (button) {
    button.addEventListener("click", function () { if (dialog) dialog.close(); });
  });
  if (dialog) dialog.addEventListener("click", function (event) { if (event.target === dialog) dialog.close(); });
  // Single choke point: fires for button, backdrop, AND Esc closes alike.
  // The video element outlives the dialog, so stop + rewind it here, always.
  if (dialog) dialog.addEventListener("close", function () {
    dialog.querySelectorAll("video").forEach(function (video) {
      try { video.pause(); } catch (e) {}
      try { video.currentTime = 0; } catch (e) {}
    });
  });

  document.querySelectorAll("[data-year]").forEach(function (element) { element.textContent = new Date().getFullYear(); });

  var pad = document.getElementById("tap-pad");
  if (pad) {
    var count = 0;
    function hit() {
      count++;
      pad.textContent = "TAPS: " + count;
      pad.classList.add("flash");
      window.setTimeout(function () { pad.classList.remove("flash"); }, 350);
    }
    pad.addEventListener("click", hit);
    pad.addEventListener("keydown", function (event) {
      if (event.key === "Enter" || event.key === " ") { event.preventDefault(); hit(); }
    });
  }

  function fit() {
    var canvas = document.getElementById("unity-canvas");
    if (!canvas) return;
  }
  window.addEventListener("resize", fit);
  fit();
})();
