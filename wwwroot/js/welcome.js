(() => {
  const key = "guroup-theme";
  const apply = (dark) => {
    document.documentElement.dataset.theme = dark ? "dark" : "light";
    const btn = document.getElementById("landing-theme");
    if (btn) {
      btn.setAttribute("aria-pressed", String(dark));
      btn.textContent = dark ? "Light mode" : "Dark mode";
    }
  };
  let saved = null;
  try { saved = localStorage.getItem(key); } catch {}
  apply(saved ? saved === "dark" : matchMedia("(prefers-color-scheme: dark)").matches);

  const esc = (v) => String(v ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));

  document.addEventListener("DOMContentLoaded", async () => {
    apply(document.documentElement.dataset.theme === "dark");
    document.getElementById("landing-theme")?.addEventListener("click", () => {
      const dark = document.documentElement.dataset.theme !== "dark";
      apply(dark);
      try { localStorage.setItem(key, dark ? "dark" : "light"); } catch {}
    });

    const menu = document.getElementById("landing-menu");
    const nav = document.getElementById("landing-nav");
    menu?.addEventListener("click", () => {
      const open = nav.classList.toggle("open");
      menu.setAttribute("aria-expanded", String(open));
    });

    // Hydrate live stats, featured resources, and recent discussions from /api/data
    try {
      const res = await fetch("/api/data", { cache: "no-store" });
      if (!res.ok) return;
      const data = await res.json();
      const profiles = data.profiles || [];
      const resources = data.resources || [];
      const topics = data.topics || [];
      const regions = new Set([
        ...profiles.map((p) => p.region),
        ...resources.map((r) => r.region),
        ...topics.map((t) => t.region),
      ].filter(Boolean));

      const set = (id, val) => { const el = document.getElementById(id); if (el) el.textContent = val; };
      set("liveEducators", profiles.length);
      set("liveResources", resources.length);
      set("liveTopics", topics.length);
      set("liveRegions", `${regions.size} / 17`);

      const featured = [...resources]
        .sort((a, b) => (b.downloadCount || 0) + (b.endorsementCount || 0) * 5 - ((a.downloadCount || 0) + (a.endorsementCount || 0) * 5))
        .slice(0, 3);
      const grid = document.getElementById("landingResources");
      if (grid && featured.length) {
        grid.innerHTML = featured.map((r) => `
          <a class="showcase-card" href="${esc(r.url || "/resources/" + r.id)}">
            <div class="showcase-meta">
              <span class="pill">${esc(r.subject || "General")}</span>
              <span class="pill pill-teal">${esc(r.gradeLevel || "All grades")}</span>
              ${r.format && r.format !== "Summary" ? `<span class="pill">${esc(r.format)}</span>` : ""}
            </div>
            <h3>${esc(r.title)}</h3>
            <p>${esc(r.summary)}</p>
            <div class="showcase-foot">
              <span><strong>${esc(r.author)}</strong> · ${esc(r.region)}</span>
              <span>${r.downloadCount || 0} downloads</span>
            </div>
          </a>
        `).join("");
      }

      const topicList = document.getElementById("landingTopics");
      if (topicList && topics.length) {
        topicList.innerHTML = topics.slice(0, 3).map((t) => `
          <a class="mini-topic" href="${esc(t.url || "/discussions/" + t.id)}">
            <h3>${esc(t.title)}</h3>
            <div class="mini-topic-meta">
              ${t.helpfulReplyId ? `<span class="solved-badge">Solved</span>` : ""}
              <span>${esc(t.author)} · ${esc(t.region)}</span>
              <span>${(t.replies || []).length} ${(t.replies || []).length === 1 ? "reply" : "replies"}</span>
            </div>
          </a>
        `).join("");
      }
    } catch {}
  });
})();
