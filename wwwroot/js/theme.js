(() => {
  const key = "guroup-theme";
  const root = document.documentElement;
  const button = document.getElementById("portal-theme");
  const apply = (theme) => {
    root.dataset.theme = theme;
    if (button) {
      button.setAttribute("aria-pressed", String(theme === "dark"));
      button.textContent = theme === "dark" ? "Light mode" : "Dark mode";
    }
  };
  let saved = null;
  try { saved = localStorage.getItem(key) || localStorage.getItem("guroup.theme"); } catch {}
  apply(saved === "dark" ? "dark" : "light");
  button?.addEventListener("click", () => {
    const next = root.dataset.theme === "dark" ? "light" : "dark";
    apply(next);
    try { localStorage.setItem(key, next); } catch {}
  });
})();
