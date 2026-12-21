(() => {
  const form = document.getElementById("access-form");
  const error = document.getElementById("access-error");
  const button = form.querySelector("button[type=submit]");
  const demoFill = document.getElementById("use-demo-account");
  const demoInstant = document.getElementById("instant-demo-login");
  const pwdInput = document.getElementById("access-password");
  const togglePwd = document.getElementById("toggle-password");

  togglePwd?.addEventListener("click", () => {
    const show = pwdInput.type === "password";
    pwdInput.type = show ? "text" : "password";
    togglePwd.textContent = show ? "Hide" : "Show";
    togglePwd.setAttribute("aria-label", show ? "Hide password" : "Show password");
  });

  const checklist = document.getElementById("pwd-checklist");
  if (checklist && pwdInput) {
    const updateChecklist = () => {
      const v = pwdInput.value;
      const rules = {
        len: v.length >= 10,
        upper: /[A-Z]/.test(v),
        lower: /[a-z]/.test(v),
        digit: /[0-9]/.test(v),
        symbol: /[^A-Za-z0-9]/.test(v),
      };
      for (const [k, ok] of Object.entries(rules)) {
        checklist.querySelector(`[data-rule="${k}"]`)?.classList.toggle("ok", ok);
      }
    };
    pwdInput.addEventListener("input", updateChecklist);
  }

  let csrf;
  async function initialize() {
    const response = await fetch("/api/session", { cache: "no-store" });
    if (!response.ok) throw new Error("Account service is unavailable. Try again shortly.");
    csrf = (await response.json()).csrfToken;
    const region = document.getElementById("access-region");
    if (region && region.options.length === 1) {
      const optionsResponse = await fetch("/api/options");
      if (!optionsResponse.ok) throw new Error("Regions could not be loaded. Refresh to try again.");
      const options = await optionsResponse.json();
      for (const name of options.regions) region.add(new Option(name, name));
    }
  }
  function showError(message) {
    error.textContent = message;
    error.hidden = false;
  }

  async function submitCredentials(mode, data, activeBtn) {
    error.hidden = true;
    button.disabled = true;
    if (demoInstant) demoInstant.disabled = true;
    const prevLabel = activeBtn.textContent;
    activeBtn.textContent = mode === "register" ? "Creating account…" : "Signing in…";
    try {
      if (!csrf) await initialize();
      const response = await fetch("/api/auth/" + mode, {
        method: "POST",
        headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": csrf },
        body: JSON.stringify(data),
      });
      const result = await response.json();
      if (!response.ok) {
        const fields = Object.values(result.fields || {});
        throw new Error(fields.join(" ") || result.message || "Check your details and try again.");
      }
      location.assign("/staffroom");
    } catch (e) {
      showError(e.message);
      button.disabled = false;
      if (demoInstant) demoInstant.disabled = false;
      activeBtn.textContent = prevLabel;
    }
  }

  demoFill?.addEventListener("click", () => {
    form.elements.namedItem("email").value = "demo@guroup.example";
    form.elements.namedItem("password").value = "GuroUPDemo!2026";
    button.focus();
  });

  demoInstant?.addEventListener("click", () => {
    form.elements.namedItem("email").value = "demo@guroup.example";
    form.elements.namedItem("password").value = "GuroUPDemo!2026";
    submitCredentials("login", { email: "demo@guroup.example", password: "GuroUPDemo!2026" }, demoInstant);
  });

  initialize().catch((e) => showError(e.message));
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (button.disabled) return;
    const data = Object.fromEntries(new FormData(form));
    await submitCredentials(form.dataset.mode, data, button);
  });
})();
