(() => {
  const $ = (s, root = document) => root.querySelector(s);
  const $$ = (s, root = document) => [...root.querySelectorAll(s)];
  const esc = (v) =>
    String(v ?? "").replace(
      /[&<>"']/g,
      (c) =>
        ({
          "&": "&amp;",
          "<": "&lt;",
          ">": "&gt;",
          '"': "&quot;",
          "'": "&#39;",
        })[c],
    );
  const state = {
    data: { profiles: [], resources: [], topics: [] },
    session: { authenticated: false },
    options: {},
    saved: new Set(),
    collections: [],
    collectionId: "",
    notifications: [],
    reports: [],
    myReports: [],
    moderationLog: [],
    mine: [],
    savedOnly: false,
    region: "",
    lens: "",
    forumFilter: "all",
    mapPaths: [],
    adminSummary: null,
  };
  const regions = window.starLinkRegions || [];
  const aliases = {
    ARMM: "BARMM",
    CAR: "Cordillera Administrative Region",
    Calabarzon: "CALABARZON",
    Mimaropa: "MIMAROPA",
    Soccsksargen: "SOCCSKSARGEN",
  };
  try {
    state.lens = localStorage.getItem("starlink.region-lens") || "";
  } catch {}
  const iconPaths = {
    home: '<path d="m3 10 9-7 9 7v10a1 1 0 0 1-1 1h-5v-7H9v7H4a1 1 0 0 1-1-1Z"/>',
    book: '<path d="M12 5c-3-2-6-2-9-1v15c3-1 6-1 9 1 3-2 6-2 9-1V4c-3-1-6-1-9 1Z"/><path d="M12 5v15"/>',
    chat: '<path d="M21 11a8 8 0 0 1-8 8H8l-5 3 1-6a8 8 0 1 1 17-5Z"/><path d="M8 9h8M8 13h5"/>',
    map: '<path d="m3 5 6-2 6 2 6-2v16l-6 2-6-2-6 2Z"/><path d="M9 3v16M15 5v16"/>',
    people:
      '<circle cx="9" cy="8" r="3"/><path d="M3 21v-3a6 6 0 0 1 12 0v3M16 5a3 3 0 0 1 0 6M18 14a5 5 0 0 1 3 5v2"/>',
    chart: '<path d="M4 3v18h17M9 16v-4M14 16V8M19 16V4"/>',
    bookmark: '<path d="M6 3h12v18l-6-4-6 4Z"/>',
    search: '<circle cx="10" cy="10" r="6"/><path d="m15 15 6 6"/>',
    menu: '<path d="M3 6h18M3 12h18M3 18h18"/>',
    plus: '<path d="M12 4v16M4 12h16"/>',
    settings: '<path d="m16 4 4 4-9 12-7 1 1-7Z"/><path d="m13 7 4 4"/>',
    edit: '<path d="m16 3 5 5-12 12-6 1 1-6Z"/><path d="m13 6 5 5"/>',
    reset: '<path d="M3 10a9 9 0 1 1 1 8M3 4v6h6"/>',
    lock: '<rect x="4" y="10" width="16" height="11" rx="2"/><path d="M8 10V6a4 4 0 0 1 8 0v4M12 14v3"/>',
    download: '<path d="M12 3v12m-5-5 5 5 5-5M3 16v5h18v-5"/>',
    info: '<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7v.2"/>',
  };
  const icon = (name) =>
    `<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">${iconPaths[name] || iconPaths.book}</svg>`;
  $$("[data-icon]").forEach((el) => (el.innerHTML = icon(el.dataset.icon)));
  const shortRegion = (region) =>
    region === "Cordillera Administrative Region" ? "Cordillera" : region;

  const initials = (name) =>
    String(name || "?")
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map((s) => s[0])
      .join("")
      .toUpperCase();
  const relativeDate = (value) => {
    const date = new Date(value);
    if (!Number.isFinite(date.getTime())) return "";
    const hours = Math.max(
      0,
      Math.floor((Date.now() - date.getTime()) / 3600000),
    );
    return hours < 1
      ? "just now"
      : hours < 24
        ? `${hours}h ago`
        : hours < 168
          ? `${Math.floor(hours / 24)}d ago`
          : date.toLocaleDateString("en-PH", {
              month: "short",
              day: "numeric",
              year:
                date.getFullYear() === new Date().getFullYear()
                  ? undefined
                  : "numeric",
            });
  };
  const regionName = (geo) => aliases[geo] || geo;
  const authenticated = () => state.session.authenticated;
  const isAdmin = () => state.session.account?.roles.includes("Admin");
  const setToast = (message) => {
    const t = $("#toast");
    t.textContent = message;
    t.classList.add("show");
    clearTimeout(setToast.timer);
    setToast.timer = setTimeout(() => t.classList.remove("show"), 3500);
  };
  async function request(path, { method = "GET", data, raw } = {}) {
    const headers = {};
    if (method !== "GET")
      headers["X-CSRF-TOKEN"] = state.session.csrfToken || "";
    if (data !== undefined) headers["Content-Type"] = "application/json";
    const response = await fetch(path, {
      method,
      headers,
      body: raw || (data !== undefined ? JSON.stringify(data) : undefined),
      credentials: "same-origin",
    });
    const value = await response
      .json()
      .catch(() => ({ message: "The server could not complete the request." }));
    if (!response.ok) {
      const error = new Error(
        value.message || `Request failed (${response.status}).`,
      );
      error.fields = value.fields;
      error.status = response.status;
      throw error;
    }
    return value;
  }
  async function loadSession() {
    state.session = await request("/api/session");
    renderAccount();
  }
  async function loadPersonal() {
    if (!authenticated()) {
      state.collections = [];
      state.saved = new Set();
      state.notifications = [];
      state.myReports = [];
      renderShelfCounts();
      renderAccount();
      return;
    }
    const [shelf, notifications, reports] = await Promise.all([
      request("/api/collections"),
      request("/api/notifications"),
      request("/api/me/reports"),
    ]);
    state.collections = shelf.collections;
    state.notifications = notifications;
    state.myReports = reports;
    state.unavailableCount = shelf.unavailableCount;
    if (!state.collections.some((c) => c.id === state.collectionId))
      state.collectionId = state.collections[0]?.id || "";
    state.saved = new Set(state.collections.flatMap((c) => c.resourceIds));
    renderShelfCounts();
    renderAccount();
  }
  async function refresh() {
    state.data = await request("/api/data");
    $("#loadError").classList.add("hidden");
    renderAll();
  }
  const viewNames = {
    home: "The staffroom",
    resources: "Resource library",
    forum: "Conversations",
    map: "Regional atlas",
    profile: "Educator directory",
    admin: "Platform insights",
    work: "My contributions",
    notifications: "Notifications",
    moderation: "Moderation queue",
  };
  const reader = $("#resourceReader"),
    dialog = $("#workspaceDialog");
  let readerResource = null,
    readerPrevious = "/staffroom#resources",
    dialogPrevious = null,
    readerSkipClose = false,
    dialogSkipClose = false;
  const closeNavigation = () => {
    $("#sidebar").classList.remove("open");
    $("#navScrim").classList.add("hidden");
    $("#mobileMenu").setAttribute("aria-expanded", "false");
    $("#mainContent").inert = false;
    $("#sidebar").inert = true;
  };
  function closeOverlays() {
    if (reader.open) {
      readerSkipClose = true;
      reader.close();
    }
    if (dialog.open) {
      dialogSkipClose = true;
      dialog.close();
    }
  }
  function navTo(view, { url = true, focus = true, overlays = true } = {}) {
    const name = Object.hasOwn(viewNames, view) ? view : "home";
    if (overlays) closeOverlays();
    $$(".view").forEach((v) =>
      v.classList.toggle("active", v.id === `view-${name}`),
    );
    $$(".nav-link, .portal-nav [data-view]").forEach((b) => {
      const active = b.dataset.view === name;
      b.classList.toggle("active", active);
      if (active) b.setAttribute("aria-current", "page");
      else b.removeAttribute("aria-current");
    });
    $("#pageCrumb").textContent = viewNames[name];
    document.title = `${viewNames[name]} · GuroUP`;
    closeNavigation();
    if (url && location.pathname + location.hash !== `/staffroom#${name}`)
      history.pushState(null, "", `/staffroom#${name}`);
    window.scrollTo({ top: 0, behavior: "instant" });
    const h = $(`#view-${name} h1`);
    if (focus && h) {
      h.tabIndex = -1;
      h.focus({ preventScroll: true });
    }
    if (name === "map") drawMap();
    if (name === "admin") loadAdmin();
    if (name === "work") loadWork();
    if (name === "notifications") loadNotifications();
    if (name === "moderation") loadModeration();
  }
  async function route() {
    closeOverlays();
    const parts = location.pathname.split("/").filter(Boolean);
    try {
      if (parts[0] === "resources" && parts[1]) {
        navTo("resources", { url: false, focus: false });
        await openResource(decodeURIComponent(parts[1]), false, false);
      } else if (parts[0] === "discussions" && parts[1]) {
        navTo("forum", { url: false, focus: false });
        await openTopic(decodeURIComponent(parts[1]), false);
      } else if (parts[0] === "educators" && parts[1]) {
        navTo("profile", { url: false, focus: false });
        await openEducator(decodeURIComponent(parts[1]), false);
      } else {
        const query = new URLSearchParams(location.search).get("q")?.trim();
        if (parts[0] === "staffroom" && query) {
          findResources(query.slice(0, 140), { url: false });
        } else {
          navTo(location.hash.slice(1) || "home", { url: false });
        }
      }
    } catch (e) {
      showMessage("This link is unavailable", e.message);
    }
  }
  window.addEventListener("popstate", route);
  window.addEventListener("hashchange", () => {
    if (/^\/staffroom\/?$/i.test(location.pathname))
      navTo(location.hash.slice(1), { url: false });
  });
  $("#mobileMenu").onclick = () => {
    const open = !$("#sidebar").classList.contains("open");
    $("#sidebar").classList.toggle("open", open);
    $("#navScrim").classList.toggle("hidden", !open);
    $("#mobileMenu").setAttribute("aria-expanded", String(open));
    $("#mainContent").inert = open;
    $("#sidebar").inert = !open;
    if (open) $("#sidebar .brand").focus();
  };
  $("#navScrim").onclick = () => {
    closeNavigation();
    $("#mobileMenu").focus();
  };
  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && $("#sidebar").classList.contains("open")) {
      closeNavigation();
      $("#mobileMenu").focus();
    }
    if (
      (e.metaKey || e.ctrlKey) &&
      e.key.toLowerCase() === "k" &&
      !dialog.open &&
      !reader.open
    ) {
      e.preventDefault();
      openSearch();
    }
  });
  $("#sidebar").addEventListener("keydown", (e) => {
    if (e.key !== "Tab" || !$("#sidebar").classList.contains("open")) return;
    const items = $$("a,button", $("#sidebar")).filter((item) => item.getClientRects().length && !item.disabled);
    if (e.shiftKey && document.activeElement === items[0]) {
      e.preventDefault();
      items.at(-1).focus();
    } else if (!e.shiftKey && document.activeElement === items.at(-1)) {
      e.preventDefault();
      items[0].focus();
    }
  });
  matchMedia("(min-width:961px)").addEventListener("change", (e) => {
    if (e.matches) closeNavigation();
  });
  $(".skip-link").onclick = (e) => {
    e.preventDefault();
    $("#mainContent").focus();
  };
  const profileTemplate = $(".profile-card").innerHTML;
  function renderAccount() {
    $("#sideName").textContent =
      state.session.profile?.name || "Visitor";
    const hint = $("#sideRoleHint");
    if (hint) {
      hint.textContent = authenticated()
        ? state.session.account?.email === "demo@guroup.example"
          ? "Demo teacher account"
          : "Your educator profile"
        : "Browse or sign in";
    }
    $$(".avatar-me").forEach(
      (el) =>
        (el.textContent = authenticated()
          ? initials(state.session.profile.name)
          : "G"),
    );
    $("#accountAction").textContent = authenticated()
      ? "Your account"
      : "Teacher Login";
    $("#adminNav").classList.toggle("hidden", !isAdmin());
    $("#adminNavLabel").classList.toggle("hidden", !isAdmin());
    $("#moderationNav").classList.toggle("hidden", !isAdmin());
    const unread = state.notifications.filter((n) => !n.isRead).length;
    $("#navUnread").textContent = unread;
    $("#navUnread").classList.toggle("hidden", !unread);

    const banner = $("#visitorBanner");
    if (banner) {
      if (!authenticated()) {
        banner.classList.remove("hidden", "is-demo");
        banner.innerHTML =
          '<div class="visitor-banner-copy"><span class="visitor-pill">Visitor Mode</span><span>Explore freely, or try the live demo teacher account to upload, endorse, and download materials.</span></div><div class="visitor-banner-actions"><button class="button button-accent" type="button" data-demo-signin="1">1-Click Demo Sign-In</button><a class="button button-outline" href="/register">Create Account</a></div>';
      } else if (state.session.account?.email === "demo@guroup.example") {
        banner.classList.remove("hidden");
        banner.classList.add("is-demo");
        banner.innerHTML =
          `<div class="visitor-banner-copy"><span class="visitor-pill">Demo Session</span><span>Signed in as <b>${esc(state.session.profile?.name || "Elena Bautista")}</b> (<code>${esc(state.session.account.email)}</code>). All uploads, collections, and endorsements are live.</span></div><div class="visitor-banner-actions"><a class="button button-outline" href="/register">Create Your Own Account</a></div>`;
      } else {
        banner.classList.add("hidden");
        banner.innerHTML = "";
      }
    }

    const card = $(".profile-card");
    if (!authenticated()) {
      card.innerHTML =
        '<div class="account-empty"><h2>Your educator profile</h2><p>Create an account or try the visitor demo to publish resources, join conversations, and keep your reading collections across devices.</p><div class="reader-actions"><button class="button button-primary" data-auth="register">Create educator account</button><button class="button button-accent" type="button" data-demo-signin="1">1-Click Demo Sign-In</button></div><button class="text-action" data-auth="login">Already registered? Sign in</button></div>';
    } else {
      card.innerHTML = profileTemplate;
      const p = state.session.profile;
      const values = {
        profileName: p.name,
        profileSchool: p.school,
        profileRegion: p.region,
        profileRegionTag: p.region,
        profileSubject: p.subject || "Subject not set",
        profileSubjectTag: p.subject || "Subject not set",
        profileBio:
          p.bio || "Add a short introduction to your teaching practice.",
        profileInitials: initials(p.name),
      };
      Object.entries(values).forEach(
        ([id, value]) => ($("#" + id).textContent = value),
      );
      $(".verified-tag", card).textContent =
        p.role === "Admin"
          ? "WORKSPACE ADMINISTRATOR"
          : state.session.account?.email === "demo@guroup.example"
            ? "DEMO TEACHER ACCOUNT"
            : "VERIFIED EDUCATOR";
    }
  }
  function renderShelfCounts() {
    const available = state.data.resources.filter((r) =>
      state.saved.has(r.id),
    ).length;
    $("#sideSavedCount").textContent = available;
    $("#savedCount").textContent = available;
    $("#allResources").classList.toggle("selected", !state.savedOnly);
    $("#allResources").setAttribute("aria-pressed", String(!state.savedOnly));
    $("#savedResources").classList.toggle("selected", state.savedOnly);
    $("#savedResources").setAttribute("aria-pressed", String(state.savedOnly));
    $("#collectionTools").classList.toggle(
      "hidden",
      !state.savedOnly || !authenticated(),
    );
    $("#collectionSelect").innerHTML = state.collections
      .map((c) => `<option value="${esc(c.id)}">${esc(c.name)}</option>`)
      .join("");
    $("#collectionSelect").value = state.collectionId;
    let legacy = [];
    try {
      legacy = JSON.parse(
        localStorage.getItem("starlink.reading-shelf") || "[]",
      );
    } catch {}
    $("#importShelf").classList.toggle(
      "hidden",
      !authenticated() || !Array.isArray(legacy) || !legacy.length,
    );
  }
  const readingNote = (r) =>
    `<article class="reading-note"><div class="note-spine">${icon("book")}</div><div><span class="note-type">${esc(r.type)}${r.isSample ? " · sample" : ""}</span><button class="title-button" data-resource="${esc(r.id)}">${esc(r.title)}</button><div class="note-meta">${esc(r.subject)} · ${esc(r.author)}</div></div></article>`;
  function renderOverview() {
    const selected = (x) => !state.lens || x.region === state.lens;
    const ps = state.data.profiles.filter(selected),
      rs = state.data.resources.filter(selected),
      ts = state.data.topics.filter(selected);
    const counts = {};
    state.data.profiles.forEach(
      (p) => (counts[p.region] = (counts[p.region] || 0) + 1),
    );
    [
      ["statEducators", ps.length, "educator"],
      ["statResources", rs.length, "resource"],
      ["statTopics", ts.length, "conversation"],
    ].forEach(([id, count, word]) => {
      $("#" + id).textContent = count;
      $("#" + id).nextElementSibling.textContent =
        word + (count === 1 ? "" : "s");
    });
    $("#statRegions").textContent = Object.keys(counts).length;
    $("#statReplies").textContent = state.data.topics.reduce(
      (n, t) => n + t.replies.length,
      0,
    );
    $("#lensTitle").textContent = state.lens
      ? shortRegion(state.lens) + "."
      : "Across the Philippines.";
    $("#lensDescription").textContent = state.lens
      ? `Find the educators and published classroom practice recorded in ${state.lens}.`
      : "A shared desk for research, practical questions, and classroom ideas from across the network.";
    $("#resetLens").classList.toggle("hidden", !state.lens);
    $("#exploreLens").textContent = state.lens
      ? "Explore this region"
      : "Open regional atlas";
    $("#homeResources").innerHTML = rs.length
      ? rs.slice(0, 2).map(readingNote).join("")
      : empty(
          "Room for a first resource",
          "No published resources from this region yet.",
        );
    $("#homeTopics").innerHTML = ts.length
      ? ts
          .slice(0, 3)
          .map(
            (t) =>
              `<div class="activity-item"><span class="activity-avatar">${esc(initials(t.author))}</span><div><button class="title-button" data-topic-link="${esc(t.id)}">${esc(t.title)}</button><small>${esc(t.author)} · ${esc(shortRegion(t.region))}<br/>${t.replies.length} ${t.replies.length === 1 ? "reply" : "replies"} · ${relativeDate(t.createdAt)}</small></div></div>`,
          )
          .join("")
      : empty(
          "The conversation is open",
          "Bring a question from your classroom.",
        );
    $("#homeRegions").innerHTML = regions
      .filter((r) => counts[r])
      .map(
        (r) =>
          `<button class="region-index-button" data-lens="${esc(r)}"><span>${esc(shortRegion(r))}</span><small>${counts[r]} educator${counts[r] === 1 ? "" : "s"}</small></button>`,
      )
      .join("");
  }
  function empty(title, body) {
    return `<div class="empty-state"><h3>${esc(title)}</h3><p>${esc(body)}</p></div>`;
  }
  function setOptions(id, items, label) {
    const el = $("#" + id),
      keep = el.value;
    el.innerHTML =
      `<option value="">${label}</option>` +
      items.map((x) => `<option>${esc(x)}</option>`).join("");
    if (items.includes(keep)) el.value = keep;
  }
  function fillFilters() {
    setOptions(
      "subjectFilter",
      [...new Set(state.data.resources.map((r) => r.subject))].sort(),
      "All subjects",
    );
    setOptions("typeFilter", state.options.resourceTypes || [], "All types");
    setOptions("resourceRegionFilter", regions, "All regions");
    setOptions("forumRegionFilter", regions, "All regions");
    setOptions("gradeFilter", state.options.grades || [], "Any grade");
    setOptions(
      "languageFilter",
      [...new Set(state.data.resources.map((r) => r.language))].sort(),
      "All languages",
    );
    setOptions(
      "requirementFilter",
      state.options.requirements || [],
      "Any classroom",
    );
    setOptions(
      "topicTagFilter",
      [
        ...new Set(
          state.data.topics.flatMap((t) =>
            t.tags
              .split(",")
              .map((v) => v.trim())
              .filter(Boolean),
          ),
        ),
      ].sort(),
      "All tags",
    );
  }
  function clearFilters() {
    [
      "resourceSearch",
      "subjectFilter",
      "resourceRegionFilter",
      "typeFilter",
      "gradeFilter",
      "languageFilter",
      "formatFilter",
      "requirementFilter",
    ].forEach((id) => ($("#" + id).value = ""));
  }
  function currentCollection() {
    return (
      state.collections.find((c) => c.id === state.collectionId) ||
      state.collections[0]
    );
  }
  function renderResources() {
    const c = currentCollection(),
      saved = new Set(c?.resourceIds || []),
      q = $("#resourceSearch").value.trim().toLowerCase();
    const collection = state.data.resources.filter(
      (r) => !state.savedOnly || saved.has(r.id),
    );
    const filters = [
      ["subjectFilter", "subject"],
      ["resourceRegionFilter", "region"],
      ["typeFilter", "type"],
      ["gradeFilter", "gradeLevel"],
      ["languageFilter", "language"],
      ["formatFilter", "format"],
    ];
    const list = collection.filter(
      (r) =>
        (!q ||
          [r.title, r.summary, r.author, r.subject, r.region]
            .join(" ")
            .toLowerCase()
            .includes(q)) &&
        filters.every(
          ([id, key]) => !$("#" + id).value || r[key] === $("#" + id).value,
        ) &&
        (!$("#requirementFilter").value ||
          r.requirements
            .split(",")
            .map((x) => x.trim())
            .includes($("#requirementFilter").value)),
    );
    const sortBy = $("#resourceSort")?.value || "recent";
    list.sort((a, b) => {
      if (sortBy === "endorsed")
        return (b.endorsementCount || 0) - (a.endorsementCount || 0) || (b.downloadCount || 0) - (a.downloadCount || 0);
      if (sortBy === "downloads")
        return (b.downloadCount || 0) - (a.downloadCount || 0) || (b.endorsementCount || 0) - (a.endorsementCount || 0);
      if (sortBy === "discussed")
        return (b.discussionCount || 0) - (a.discussionCount || 0);
      return new Date(b.updatedAt) - new Date(a.updatedAt);
    });
    $("#resourceCount").textContent =
      `${list.length} of ${collection.length} ${state.savedOnly ? "saved " : ""}resources`;
    renderShelfCounts();
    $("#resourceGrid").innerHTML = list
      .map(
        (r) =>
          `<article class="resource-card"><div class="resource-card-top">${icon("book")}<button class="save-button" data-bookmark="${esc(r.id)}" aria-pressed="${saved.has(r.id)}" aria-label="${saved.has(r.id) ? "Remove from" : "Save to"} collection: ${esc(r.title)}">${icon("bookmark")}</button></div><span class="resource-type">${esc(r.type)}${r.isSample ? " · featured" : ""}</span><h3><button class="title-button" data-resource="${esc(r.id)}">${esc(r.title)}</button></h3><p>${esc(r.summary)}</p><div class="resource-meta"><span>${esc(r.subject)}</span><span>${esc(r.gradeLevel)}</span><span>${esc(shortRegion(r.region))}</span><span>${esc(r.format)}</span></div><div class="engagement-bar"><button class="engage-btn ${r.endorsed ? "active" : ""}" type="button" data-endorse="${esc(r.id)}" aria-pressed="${!!r.endorsed}">★ Useful (${r.endorsementCount || 0})</button><span class="metric-chip">↓ ${r.downloadCount || 0}</span>${r.discussionCount ? `<span class="metric-chip">💬 ${r.discussionCount}</span>` : ""}</div><div class="resource-author">Shared by <a href="/educators/${encodeURIComponent(r.ownerId || state.data.profiles.find((p) => p.name === r.author)?.id || "")}" data-internal>${esc(r.author)}</a></div></article>`,
      )
      .join("");
    $("#resourceGrid").classList.toggle("hidden", !list.length);
    $("#resourceEmpty").classList.toggle("hidden", !!list.length);
    $("#resourceEmptyTitle").textContent =
      state.savedOnly && !authenticated()
        ? "Your shelf belongs to your account."
        : state.savedOnly && !collection.length
          ? "Your next lesson starts here."
          : "No matching resources";
    $("#resourceEmptyText").textContent =
      state.savedOnly && !authenticated()
        ? "Sign in to save resources and use collections across devices."
        : state.savedOnly && !collection.length
          ? `Save a published resource to ${c?.name || "your reading shelf"}. ${state.unavailableCount ? "Some previously saved resources are no longer published." : ""}`
          : "Try a different search or clear your filters.";
  }
  function renderTopics() {
    const q = $("#topicSearch").value.trim().toLowerCase(),
      region = $("#forumRegionFilter").value,
      tag = $("#topicTagFilter").value;
    let topics = state.data.topics.filter(
      (t) =>
        (!region || t.region === region) &&
        (!q ||
          [t.title, t.body, t.author, t.tags]
            .join(" ")
            .toLowerCase()
            .includes(q)) &&
        (!tag ||
          t.tags
            .split(",")
            .map((s) => s.trim())
            .includes(tag)),
    );
    if (state.forumFilter === "following")
      topics = topics.filter((t) => t.region === state.session.profile?.region);
    else if (state.forumFilter === "solved")
      topics = topics.filter((t) => !!t.helpfulReplyId);
    else if (state.forumFilter === "unanswered")
      topics = topics.filter((t) => (t.replies || []).length === 0);
    $("#topicList").innerHTML = topics.length
      ? topics
          .map(
            (t) =>
              `<article class="topic-card" data-topic="${esc(t.id)}"><div class="topic-header"><span class="avatar">${esc(initials(t.author))}</span><span class="topic-author">${esc(t.author)}<small>${relativeDate(t.createdAt)}${t.updatedAt !== t.createdAt ? " · edited" : ""}</small></span>${t.helpfulReplyId ? '<span class="solved-chip">✓ Solved</span>' : ""}<span class="topic-region">${esc(shortRegion(t.region))}</span></div>${t.resourceId ? `<button class="resource-context" data-resource="${esc(t.resourceId)}">Discussion of a resource</button>` : ""}<h3><a href="/discussions/${encodeURIComponent(t.id)}" data-internal>${esc(t.title)}</a></h3><p class="preserve-lines">${esc(t.body)}</p><div class="tag-list">${t.tags
                .split(",")
                .map((s) => s.trim())
                .filter(Boolean)
                .map(
                  (tag) =>
                    `<button data-tag="${esc(tag)}">${esc(tag)}</button>`,
                )
                .join(
                  "",
                )}</div><div class="topic-footer"><div class="inline-actions"><button class="engage-btn ${t.voted ? "active" : ""}" type="button" data-upvote="${esc(t.id)}" aria-pressed="${!!t.voted}">▲ Upvote (${t.voteCount || 0})</button><span>${t.replies.length} ${t.replies.length === 1 ? "reply" : "replies"}</span></div><div class="inline-actions"><button class="text-action" data-follow="${esc(t.id)}">${t.following ? "Unfollow" : "Follow"}</button>${t.canEdit ? `<button class="text-action" data-edit-topic="${esc(t.id)}">Edit</button>` : ""}<button class="text-action" data-report-topic="${esc(t.id)}">Report</button><button class="text-action" data-copy="/discussions/${esc(t.id)}">Copy link</button></div></div><div class="replies">${t.replies.map((r) => `<div class="reply ${t.helpfulReplyId === r.id ? "helpful-reply" : ""}"><b>${esc(r.author)}</b> · ${relativeDate(r.updatedAt || r.createdAt)} ${t.helpfulReplyId === r.id ? '<span class="helpful-label">Helpful answer</span>' : ""}<p class="preserve-lines">${esc(r.body)}</p><div class="inline-actions">${r.canEdit ? `<button class="text-action" data-edit-reply="${esc(r.id)}" data-parent="${esc(t.id)}">Edit reply</button>` : ""}${t.canEdit ? `<button class="text-action" data-helpful="${esc(r.id)}" data-parent="${esc(t.id)}">${t.helpfulReplyId === r.id ? "Unmark helpful" : "Mark helpful"}</button>` : ""}<button class="text-action" data-report-reply="${esc(r.id)}">Report</button></div></div>`).join("") || '<p class="muted">No replies yet.</p>'}${authenticated() ? `<form class="reply-form" data-reply-form="${esc(t.id)}"><input name="body" autocomplete="off" maxlength="2000" required placeholder="Share a practical reply" aria-label="Reply to ${esc(t.title)}"/><button type="submit">Reply</button></form><p class="inline-form-error" data-reply-error="${esc(t.id)}" role="alert"></p>` : '<button class="text-action" data-auth="login">Sign in to reply</button>'}</div></article>`,
          )
          .join("")
      : empty(
          "No conversations in this view",
          "Try another region, tag, or search.",
        );
  }
  function renderDirectory() {
    const q = $("#profileSearch").value.toLowerCase();
    $("#profileDirectory").innerHTML =
      state.data.profiles
        .filter((p) =>
          [p.name, p.school, p.region, p.subject]
            .join(" ")
            .toLowerCase()
            .includes(q),
        )
        .map(
          (p) =>
            `<div class="directory-person"><span class="avatar">${esc(initials(p.name))}</span><span><a href="/educators/${encodeURIComponent(p.id)}" data-internal><b>${esc(p.name)}</b></a><small>${esc(p.subject || p.role)} · ${esc(p.school)}${p.isSample ? " · demonstration profile" : ""}</small></span><span class="person-region">${esc(shortRegion(p.region))}</span></div>`,
        )
        .join("") ||
      empty("No educators found", "Try a name, school, subject, or region.");
  }
  function renderAll() {
    fillFilters();
    renderAccount();
    renderOverview();
    renderResources();
    renderTopics();
    renderDirectory();
    if (typeof updateMapChoropleth === "function") updateMapChoropleth();
    if (state.region) selectRegion(state.region);
  }
  function setLens(region) {
    state.lens = regions.includes(region) ? region : "";
    $("#homeRegionLens").value = state.lens;
    try {
      localStorage.setItem("starlink.region-lens", state.lens);
    } catch {}
    renderOverview();
  }
  function selectRegion(name) {
    state.region = name;
    $("#mapRegionPicker").value = name;
    state.mapPaths.forEach((p) => {
      p.el.classList.toggle("selected", p.name === name);
      p.el.setAttribute("aria-pressed", String(p.name === name));
    });
    const ps = state.data.profiles.filter((p) => p.region === name),
      rs = state.data.resources.filter((r) => r.region === name),
      ts = state.data.topics.filter((t) => t.region === name);
    const kind = state.regionKind || "resources";
    const regionItems = kind === "educators" ? ps : kind === "discussions" ? ts : rs;
    const regionRows = regionItems.map((item) => {
      const url = kind === "educators" ? "/educators/" : kind === "discussions" ? "/discussions/" : "/resources/";
      return `<li><a href="${url}${encodeURIComponent(item.id)}" data-internal>${esc(item.title || item.name)}</a></li>`;
    }).join("");
    $("#regionDetail").innerHTML =
      `<div class="eyebrow">REGION FIELD NOTES</div><h3>${esc(name)}</h3><p>Educators and published work recorded in this region.</p><div class="detail-data">${[
        [ps.length, "Educator", "Educators"],
        [rs.length, "Resource", "Resources"],
        [ts.length, "Conversation", "Conversations"],
        [ts.reduce((n, t) => n + t.replies.length, 0), "Reply", "Replies"],
      ]
        .map(
          ([n, singular, plural]) =>
            `<div class="detail-metric"><strong>${n}</strong><small>${n === 1 ? singular : plural}</small></div>`,
        )
        .join(
          "",
        )}</div><div class="regional-activity"><div class="regional-tabs" role="group" aria-label="Regional activity type">${[["resources", "Resources"], ["discussions", "Discussions"], ["educators", "Educators"]].map(([value, label]) => `<button type="button" data-region-kind="${value}" aria-pressed="${kind === value}">${label}</button>`).join("")}</div><p>${regionItems.length} ${regionItems.length === 1 ? kind.slice(0, -1) : kind} in ${esc(name)}</p>${regionRows ? `<ul>${regionRows}</ul>` : '<p class="muted">No activity of this type is recorded in this region. Choose another type or region.</p>'}</div><div class="detail-actions"><button data-region-library="${esc(name)}">Browse regional resources</button><button data-region-forum="${esc(name)}">Open regional conversations</button></div><div class="detail-callout">Participation reflects recorded activity, not the level of educational need. Supplied boundaries are a legacy dataset.</div>`;
  }
  function showMessage(title, message) {
    showDialog(
      title,
      `<p>${esc(message)}</p><button class="button button-primary" data-close-dialog>Close</button>`,
    );
  }
  function showDialog(title, html) {
    dialogPrevious = null;
    $("#workspaceDialogContent").innerHTML =
      `<h2 id="workspaceDialogTitle">${esc(title)}</h2>${html}`;
    if (!dialog.open) dialog.showModal();
  }
  $("#workspaceDialogClose").onclick = () => dialog.close();
  $("#readerClose").onclick = () => reader.close();
  for (const native of [dialog, reader])
    native.addEventListener("click", (e) => {
      if (e.target === native) {
        const r = native.getBoundingClientRect();
        if (
          e.clientX < r.left ||
          e.clientX > r.right ||
          e.clientY < r.top ||
          e.clientY > r.bottom
        )
          native.close();
      }
    });
  dialog.addEventListener("close", () => {
    if (dialogSkipClose) {
      dialogSkipClose = false;
      return;
    }
    if (dialogPrevious) {
      history.replaceState(null, "", dialogPrevious);
      dialogPrevious = null;
      route();
    }
  });
  reader.addEventListener("close", () => {
    if (readerSkipClose) {
      readerSkipClose = false;
      return;
    }
    const id = readerResource?.id;
    if (location.pathname.startsWith("/resources/")) {
      history.replaceState(null, "", readerPrevious);
      route().then(() => {
        if (id)
          $(`.view.active [data-resource="${CSS.escape(id)}"]`)?.focus({
            preventScroll: true,
          });
      });
    }
  });
  function input(
    name,
    label,
    { value = "", type = "text", required = true, max = 140, hint = "" } = {},
  ) {
    return `<div class="form-field"><label for="wf-${name}">${esc(label)}${required ? "" : " (optional)"}</label><input id="wf-${name}" name="${name}" type="${type}" ${required ? "required" : ""} ${type === "password" ? 'minlength="10" maxlength="128" autocomplete="current-password"' : `maxlength="${max}" autocomplete="${type === "email" ? "email" : "off"}"`} value="${esc(value)}"/><small class="field-error" data-field-error="${name}"></small>${hint ? `<small class="form-hint">${esc(hint)}</small>` : ""}</div>`;
  }
  function area(name, label, value = "", max = 4000, required = true) {
    return `<div class="form-field"><label for="wf-${name}">${esc(label)}${required ? "" : " (optional)"}</label><textarea id="wf-${name}" name="${name}" maxlength="${max}" ${required ? "required" : ""}>${esc(value)}</textarea><small class="field-error" data-field-error="${name}"></small></div>`;
  }
  function select(name, label, options, value = "", required = true) {
    return `<div class="form-field"><label for="wf-${name}">${esc(label)}</label><select id="wf-${name}" name="${name}" ${required ? "required" : ""}>${options
      .map((o) => {
        const v = typeof o === "string" ? o : o.value,
          l = typeof o === "string" ? o : o.label;
        return `<option value="${esc(v)}" ${v === value ? "selected" : ""}>${esc(l)}</option>`;
      })
      .join(
        "",
      )}</select><small class="field-error" data-field-error="${name}"></small></div>`;
  }
  function formDialog(
    title,
    html,
    onSubmit,
    { label = "Save", actions = "" } = {},
  ) {
    showDialog(
      title,
      `<form id="workspaceForm">${html}<p id="workspaceFormError" class="form-message" role="alert"></p><div class="form-actions">${actions || `<button class="button button-primary" type="submit">${esc(label)}</button>`}<button class="button button-outline" type="button" data-close-dialog>Cancel</button></div></form>`,
    );
    const form = $("#workspaceForm");
    form.addEventListener("submit", async (e) => {
      e.preventDefault();
      if (form.dataset.pending) return;
      form.dataset.pending = "1";
      const buttons = $$("button", form);
      buttons.forEach((b) => (b.disabled = true));
      $("#workspaceFormError").textContent = "";
      $$("[data-field-error]", form).forEach((el) => (el.textContent = ""));
      $$("[aria-invalid]", form).forEach((el) =>
        el.removeAttribute("aria-invalid"),
      );
      try {
        await onSubmit(
          Object.fromEntries(new FormData(form)),
          e.submitter?.value || "save",
          form,
        );
      } catch (error) {
        $("#workspaceFormError").textContent = error.message;
        let first = null;
        for (const [name, message] of Object.entries(error.fields || {})) {
          const el = form.elements.namedItem(name === "fileId" ? "file" : name);
          if (el && el.setAttribute) {
            el.setAttribute("aria-invalid", "true");
            first ||= el;
          }
          const text = $(`[data-field-error="${CSS.escape(name)}"]`, form);
          if (text) text.textContent = message;
        }
        if (first) first.focus();
        else $("#workspaceFormError").scrollIntoView({ block: "nearest" });
      } finally {
        form.dataset.pending = "";
        buttons.forEach((b) => (b.disabled = false));
      }
    });
  }
  function requireAccount() {
    if (authenticated()) return true;
    openAuth("login");
    return false;
  }
  function openAuth(mode = "login") {
    if (authenticated()) {
      showDialog(
        "Your account",
        `<p><b>${esc(state.session.profile.name)}</b><br/>${esc(state.session.account.email)}</p><p>${isAdmin() ? "Administrator" : "Educator"} account</p><button class="button button-primary" data-signout>Sign out</button>`,
      );
      return;
    }
    const register = mode === "register";
    formDialog(
      register ? "Create an educator account" : "Sign in to GuroUP",
      `${register ? input("name", "Your name") + input("school", "School or organization") + select("region", "Region", regions, state.lens || "NCR") : ""}${input("email", "Email address", { type: "email", max: 254 })}${input("password", "Password", { type: "password", hint: register ? "At least 10 characters, including uppercase, lowercase, a number, and a symbol." : "" })}${!register ? '<div class="reader-note"><strong>Demo Teacher:</strong> <code>demo@guroup.example</code> / <code>GuroUPDemo!2026</code> <button type="button" class="text-action" data-demo-signin="1" style="margin-left:8px">1-Click Demo Sign-In</button></div>' : ""}<p>${register ? "Already have an account?" : "New to the workspace?"} <button type="button" class="text-action" data-auth="${register ? "login" : "register"}">${register ? "Sign in" : "Create account"}</button></p>`,
      async (values) => {
        await request("/api/auth/" + (register ? "register" : "login"), {
          method: "POST",
          data: values,
        });
        dialog.close();
        await loadSession();
        await loadPersonal();
        await refresh();
        setToast(register ? "Your educator account is ready." : "Signed in.");
        await route();
      },
      { label: register ? "Create account" : "Sign in" },
    );
    if (!register) $("#wf-password").removeAttribute("minlength");
    else $("#wf-password").setAttribute("autocomplete", "new-password");
  }
  async function signOut() {
    await request("/api/auth/logout", { method: "POST", data: {} });
    closeOverlays();
    await loadSession();
    await loadPersonal();
    await refresh();
    navTo("home");
    setToast("Signed out.");
  }
  $("#accountAction").onclick = () => openAuth();
  $("#adminSignIn").onclick = () => openAuth();
  $("#adminSignOut").onclick = () =>
    signOut().catch((e) => setToast(e.message));
  function editProfile() {
    if (!requireAccount()) return;
    const p = state.session.profile;
    formDialog(
      "Edit your educator profile",
      input("name", "Your name", { value: p.name }) +
        input("school", "School or organization", { value: p.school }) +
        select("region", "Region", regions, p.region) +
        input("subject", "Subject or learning area", {
          value: p.subject,
          required: false,
        }) +
        area("bio", "About your practice", p.bio, 500, false),
      async (values) => {
        await request("/api/profile", { method: "PUT", data: values });
        dialog.close();
        await loadSession();
        await refresh();
        setToast("Profile updated.");
      },
    );
  }
  $("#editProfile").onclick = editProfile;
  async function openEducator(id, updateUrl = true) {
    const p = await request("/api/educators/" + encodeURIComponent(id));
    const previous = location.pathname.startsWith("/educators/")
      ? "/staffroom#profile"
      : location.pathname + location.hash;
    showDialog(
      p.name,
      `<div class="profile-tags"><span>${esc(p.region)}</span><span>${esc(p.subject || p.role)}</span>${p.isSample ? "<span>Demonstration profile</span>" : ""}</div><p><b>${esc(p.school)}</b></p><p class="preserve-lines">${esc(p.bio || "No introduction has been added yet.")}</p><div class="inline-actions"><button class="button button-outline" data-copy="/educators/${esc(p.id)}">Copy profile link</button>${p.accountId === state.session.account?.id ? '<button class="button button-primary" data-edit-profile>Edit my profile</button>' : ""}</div>`,
    );
    dialogPrevious = previous;
    if (updateUrl)
      history.pushState(null, "", `/educators/${encodeURIComponent(id)}`);
  }
  async function openResource(id, preview = false, updateUrl = true) {
    const r = await request(
      `/api/resources/${encodeURIComponent(id)}${preview ? "?preview=true" : ""}`,
    );
    const previous = location.pathname.startsWith("/resources/")
      ? "/staffroom#resources"
      : location.pathname + location.hash;
    readerResource = r;
    readerPrevious = previous;
    navTo("resources", { url: false, focus: false, overlays: false });
    const draft = preview || r.status !== "Published";
    const fileUrl = `/api/resources/${encodeURIComponent(id)}/file${preview ? "?preview=true" : ""}`;
    $("#readerContent").innerHTML =
      `<div class="eyebrow">${esc(r.type)} / ${draft ? "PRIVATE PREVIEW" : "RESOURCE"}${r.isSample ? " / FEATURED" : ""}</div><h2 class="reader-heading" id="readerTitle">${esc(r.title)}</h2><div class="reader-byline">${esc(r.author)} · ${esc(r.subject || "Subject not set")} · ${esc(r.region || "Region not set")}</div><div class="reader-facts"><span><b>For</b>${esc(r.gradeLevel)}</span><span><b>Language</b>${esc(r.language)}</span><span><b>Permission</b>${esc(r.license)}</span><span><b>Classroom</b>${esc(r.requirements || "No special requirements")}</span><span><b>Impact</b>${r.endorsementCount || 0} useful · ${r.downloadCount || 0} downloads</span></div><p class="reader-summary preserve-lines">${esc(r.summary || "Add a summary before publishing.")}</p>${r.file ? `<div class="attachment-panel"><span>${icon("book")}</span><div><b>${esc(r.file.name)}</b><small>${esc(r.file.format)} · ${(r.file.size / 1024).toFixed(1)} KB</small></div></div><div class="reader-actions">${authenticated() ? `<a class="button button-primary" href="${fileUrl}" download>Download document</a>${["PDF", "TXT"].includes(r.file.format) ? `<a class="button button-outline" href="${fileUrl}${preview ? "&" : "?"}inline=true" target="_blank" rel="noopener">Preview document</a>` : '<span class="muted">Download DOCX to view it in your document app.</span>'}` : '<button class="button button-primary" data-auth="login">Sign in to download</button><button class="button button-accent" type="button" data-demo-signin="1">1-Click Demo Sign-In</button>'}</div>` : '<div class="reader-note">No document is attached. This entry contains a summary only.</div>'}${
        draft
          ? '<p class="reader-note">This is a private working preview. Published readers do not see pending changes until you publish them.</p>'
          : `<div class="reader-actions"><button class="engage-btn ${r.endorsed ? "active" : ""}" type="button" data-endorse="${esc(id)}" aria-pressed="${!!r.endorsed}">★ Useful in class (${r.endorsementCount || 0})</button><button class="button button-outline" data-reader-save="${esc(id)}">${icon("bookmark")}Save to a collection</button><button class="button button-outline" data-resource-discussion="${esc(id)}">Ask about this resource</button><button class="text-action" data-copy="/resources/${esc(id)}">Copy link</button></div><section class="resource-discussions"><h3>Conversations about this resource</h3>${
              state.data.topics
                .filter((t) => t.resourceId === id)
                .map(
                  (t) =>
                    `<button class="title-button" data-topic-link="${esc(t.id)}">${esc(t.title)}</button>`,
                )
                .join("") ||
              '<p class="muted">No questions yet. Start a conversation with the author.</p>'
            }</section>`
      }`;
    if (!reader.open) reader.showModal();
    if (updateUrl)
      history.pushState(null, "", `/resources/${encodeURIComponent(id)}`);
  }
  async function bookmark(id) {
    if (!requireAccount()) return;
    const c = currentCollection();
    if (!c) throw new Error("Create a collection first.");
    const saved = c.resourceIds.includes(id);
    await request(`/api/collections/${c.id}/resources/${id}`, {
      method: saved ? "DELETE" : "PUT",
      data: saved ? undefined : {},
    });
    await loadPersonal();
    renderResources();
    setToast(saved ? "Removed from this collection." : `Saved to ${c.name}.`);
    if (!reader.open)
      ($(`[data-bookmark="${CSS.escape(id)}"]`) || $("#savedResources")).focus({
        preventScroll: true,
      });
  }
  function saveToCollection(id) {
    if (!requireAccount()) return;
    formDialog(
      "Save to a collection",
      select(
        "collectionId",
        "Collection",
        state.collections.map((c) => ({ value: c.id, label: c.name })),
        state.collectionId,
      ),
      async (values) => {
        await request(
          `/api/collections/${values.collectionId}/resources/${id}`,
          { method: "PUT", data: {} },
        );
        dialog.close();
        state.collectionId = values.collectionId;
        await loadPersonal();
        renderResources();
        setToast("Saved to your account collection.");
      },
      { label: "Save resource" },
    );
  }
  function editCollection(rename = false) {
    if (!requireAccount()) return;
    const current = currentCollection();
    formDialog(
      rename ? "Rename collection" : "New collection",
      input("name", "Collection name", {
        value: rename ? current.name : "",
        max: 80,
      }),
      async (values) => {
        const response = await request(
          "/api/collections" + (rename ? "/" + current.id : ""),
          { method: rename ? "PUT" : "POST", data: values },
        );
        dialog.close();
        state.collectionId = response.id;
        await loadPersonal();
        renderResources();
      },
      { label: rename ? "Rename collection" : "Create collection" },
    );
  }
  async function importBookmarks() {
    if (!requireAccount()) return;
    let ids;
    try {
      ids = JSON.parse(localStorage.getItem("starlink.reading-shelf") || "[]");
    } catch {
      ids = [];
    }
    for (const id of ids.filter((id) =>
      state.data.resources.some((r) => r.id === id),
    ))
      await request(
        `/api/collections/${currentCollection().id}/resources/${id}`,
        { method: "PUT", data: {} },
      );
    try {
      localStorage.removeItem("starlink.reading-shelf");
    } catch {}
    await loadPersonal();
    renderResources();
    setToast("Previous device bookmarks imported into your account.");
  }
  function resourceEditor(resource = null) {
    if (!requireAccount()) return;
    let current = resource,
      uploadedFile = null,
      uploadedId = resource?.fileId || null;
    const r = resource || {
      title: "",
      subject: state.session.profile.subject || "",
      region: state.session.profile.region,
      type: "Teaching resource",
      summary: "",
      gradeLevel: "All grades",
      language: "English",
      requirements: "",
      license: "All rights reserved",
    };
    const published = r.status === "Published";
    const html = `${published ? '<p class="reader-note">Save privately to prepare a revision. The current publication remains unchanged until you publish the update.</p>' : ""}<div class="editor-grid">${input("title", "Resource title", { value: r.title })}${input("subject", "Learning area / subject", { value: r.subject, required: false })}${select("region", "Region", regions, r.region)}${select("type", "Resource type", state.options.resourceTypes, r.type)}${select("gradeLevel", "Intended learners", state.options.grades, r.gradeLevel)}${input("language", "Language", { value: r.language, max: 80 })}</div>${area("summary", "Summary and classroom context", r.summary, 4000, false)}<fieldset class="requirements-field"><legend>Works with these classroom constraints</legend>${state.options.requirements
      .map(
        (v) =>
          `<label><input type="checkbox" name="requirements" value="${esc(v)}" ${
            r.requirements
              .split(",")
              .map((x) => x.trim())
              .includes(v)
              ? "checked"
              : ""
          }/> ${esc(v)}</label>`,
      )
      .join(
        "",
      )}</fieldset>${select("license", "Usage permission", state.options.licenses, r.license)}<p class="form-hint">Choose permissions you are entitled to grant for this document.</p><div class="form-field"><label for="wf-file">${r.file ? "Replace document" : "Attach document"} (PDF, DOCX, or UTF-8 text)</label><input id="wf-file" name="file" type="file" accept=".pdf,.docx,.txt"/><small class="field-error" data-field-error="fileId"></small><small class="form-hint">${r.file ? "Current attachment: " + esc(r.file.name) + ". " : ""}Maximum 10 MB; text documents up to 1 MB. A document is required to publish.</small></div>`;
    formDialog(
      resource ? "Edit resource" : "Prepare a resource",
      html,
      async (values, action, form) => {
        const file = form.elements.file.files[0];
        if (file && file !== uploadedFile) {
          const data = new FormData();
          data.append("file", file);
          const uploaded = await request("/api/files", {
            method: "POST",
            raw: data,
          });
          uploadedFile = file;
          uploadedId = uploaded.id;
        }
        const body = {
          ...values,
          fileId: uploadedId,
          requirements: [
            ...form.querySelectorAll('input[name="requirements"]:checked'),
          ]
            .map((el) => el.value)
            .join(", "),
          revision: current?.revision || 0,
        };
        delete body.file;
        const saved = await request(
          "/api/resources" + (current ? "/" + current.id : ""),
          { method: current ? "PUT" : "POST", data: body },
        );
        current = { ...current, ...saved };
        if (action === "publish")
          await request(`/api/resources/${current.id}/publish`, {
            method: "POST",
            data: { revision: current.revision },
          });
        dialog.close();
        await refresh();
        await loadWork();
        navTo("work");
        if (action === "preview") await openResource(current.id, true);
        else
          setToast(
            action === "publish"
              ? "Resource published."
              : "Draft saved privately.",
          );
      },
      {
        actions:
          '<button class="button button-outline" type="submit" value="save">Save draft</button><button class="button button-outline" type="submit" value="preview">Save & preview</button><button class="button button-primary" type="submit" value="publish">Publish</button>',
      },
    );
  }
  async function loadWork() {
    const list = $("#workList");
    if (!authenticated()) {
      list.innerHTML =
        empty(
          "Your contributions need an account",
          "Sign in to prepare and manage resources.",
        ) +
        '<button class="button button-primary" data-auth="login">Sign in</button>';
      return;
    }
    try {
      state.mine = await request("/api/me/resources");
      renderWork();
    } catch (e) {
      list.innerHTML = empty("Could not load your contributions", e.message);
    }
  }
  function renderWork() {
    const filter = $("#workStatus").value;
    $("#workList").innerHTML =
      state.mine
        .filter((r) => !filter || r.status === filter)
        .map(
          (r) =>
            `<article class="contribution"><div><div class="inline-actions"><span class="status-badge ${r.status.toLowerCase()}">${esc(r.status)}</span>${r.hasDraft ? '<span class="status-badge">Unpublished changes</span>' : ""}</div><h2>${esc(r.title)}</h2><p>${esc(r.subject || "Subject not set")} · ${esc(r.file?.name || "No attachment")} · ${relativeDate(r.updatedAt)}</p></div><div class="inline-actions">${r.status === "Archived" ? `<button class="button button-outline" data-restore-resource="${esc(r.id)}">Restore as draft</button>` : `<button class="button button-outline" data-edit-resource="${esc(r.id)}">Edit</button><button class="button button-outline" data-preview-resource="${esc(r.id)}">Preview</button>${r.status === "Draft" || r.hasDraft ? `<button class="button button-primary" data-publish-resource="${esc(r.id)}">Publish${r.hasDraft ? " update" : ""}</button>` : ""}<button class="text-action" data-archive-resource="${esc(r.id)}">Archive</button>`}${r.status === "Published" ? `<a class="text-action" href="/resources/${encodeURIComponent(r.id)}" data-internal>View publication</a>` : ""}</div></article>`,
        )
        .join("") ||
      empty(
        "A place for your next contribution",
        "Prepare a resource privately, then publish it when ready.",
      );
  }
  function resourceAction(id, action) {
    const r = state.mine.find((r) => r.id === id);
    if (!r) return;
    const explanations = {
      publish:
        "Make this version available in the library. All publication fields and a document must be complete.",
      archive:
        "Remove this publication from discovery and downloads. Its records and bookmarks are retained, and you can restore it as a draft.",
      restore:
        "Restore this resource privately as a draft. It will remain hidden until you publish it again.",
    };
    formDialog(
      `${action[0].toUpperCase() + action.slice(1)} resource`,
      `<p><b>${esc(r.title)}</b></p><p>${explanations[action]}</p>`,
      async () => {
        await request(`/api/resources/${id}/${action}`, {
          method: "POST",
          data: { revision: r.revision },
        });
        dialog.close();
        await refresh();
        await loadPersonal();
        await loadWork();
        setToast(
          action === "archive"
            ? "Archived. You can restore it from My contributions."
            : action === "restore"
              ? "Restored as a private draft."
              : "Publication updated.",
        );
      },
      { label: action[0].toUpperCase() + action.slice(1) },
    );
  }
  function topicEditor(topic = null, resourceId = null) {
    if (!requireAccount()) return;
    const linked = resourceId || topic?.resourceId || null;
    formDialog(
      topic ? "Edit your discussion" : "Start a discussion",
      `${linked ? '<p class="reader-note">This conversation is linked to the resource you selected.</p>' : ""}${input("title", "Conversation title", { value: topic?.title || "" })}${select("region", "Region", regions, topic?.region || state.session.profile.region)}${input("tags", "Topic tags, separated by commas", { value: topic?.tags || "", max: 200, required: false, hint: "Up to six tags, such as science, assessment, or offline." })}${area("body", "Question and classroom context", topic?.body || "", 4000)}`,
      async (values) => {
        const result = await request(
          "/api/topics" + (topic ? "/" + topic.id : ""),
          {
            method: topic ? "PUT" : "POST",
            data: {
              ...values,
              resourceId: linked,
              revision: topic?.revision || 0,
            },
          },
        );
        dialog.close();
        if (reader.open) {
          readerSkipClose = true;
          reader.close();
        }
        await refresh();
        await loadPersonal();
        await openTopic(result.id);
      },
      { label: topic ? "Save changes" : "Post discussion" },
    );
  }
  async function openTopic(id, updateUrl = true) {
    let t = state.data.topics.find((t) => t.id === id);
    if (!t) {
      t = await request("/api/topics/" + encodeURIComponent(id));
      state.data.topics.unshift(t);
    }
    navTo("forum", { url: false, focus: false });
    $("#topicSearch").value = "";
    $("#topicTagFilter").value = "";
    $("#forumRegionFilter").value = "";
    state.forumFilter = "all";
    $$(".forum-tab").forEach((b) =>
      b.classList.toggle("selected", b.dataset.forumFilter === "all"),
    );
    renderTopics();
    if (updateUrl)
      history.pushState(null, "", `/discussions/${encodeURIComponent(id)}`);
    const el = $(`[data-topic="${CSS.escape(id)}"]`);
    el?.scrollIntoView({ behavior: "instant", block: "center" });
    el?.classList.add("highlight");
    const target = $("input", el) || $("h3 a", el);
    target?.focus({ preventScroll: true });
  }
  function editReply(id, topicId) {
    const t = state.data.topics.find((t) => t.id === topicId),
      r = t?.replies.find((r) => r.id === id);
    if (!r || !r.canEdit) return;
    formDialog(
      "Edit your reply",
      area("body", "Your reply", r.body, 2000),
      async (values) => {
        await request("/api/replies/" + id, {
          method: "PUT",
          data: { body: values.body, revision: r.revision },
        });
        dialog.close();
        await refresh();
        await openTopic(topicId, false);
      },
    );
  }
  async function toggleFollow(id) {
    if (!requireAccount()) return;
    const t = state.data.topics.find((t) => t.id === id);
    await request(`/api/topics/${id}/follow`, {
      method: t.following ? "DELETE" : "POST",
      data: t.following ? undefined : {},
    });
    await refresh();
    setToast(
      t.following
        ? "Unfollowed this conversation."
        : "Following this conversation. Replies will appear in Notifications.",
    );
  }
  async function markHelpful(replyId, topicId) {
    const t = state.data.topics.find((t) => t.id === topicId);
    if (!t?.canEdit) return;
    await request(`/api/topics/${topicId}/helpful`, {
      method: "POST",
      data: {
        replyId: t.helpfulReplyId === replyId ? null : replyId,
        revision: t.revision,
      },
    });
    await refresh();
    await openTopic(topicId, false);
  }
  function reportContent(type, id) {
    if (!requireAccount()) return;
    formDialog(
      "Report content",
      `<p>Explain the concern so an administrator can review it in context. Reports do not automatically hide content.</p>${select("reason", "Reason", ["Harassment", "Personal information", "Spam", "Other"])}${area("detail", "Details", "", 1000, false)}`,
      async (values) => {
        await request("/api/reports", {
          method: "POST",
          data: { targetType: type, targetId: id, ...values },
        });
        dialog.close();
        await loadPersonal();
        setToast("Report recorded. Its decision will appear in Notifications.");
      },
      { label: "Submit report" },
    );
  }
  async function loadNotifications() {
    if (!authenticated()) {
      $("#notificationList").innerHTML =
        empty(
          "Sign in to follow your work",
          "Your notifications and report decisions are private to your account.",
        ) +
        '<button class="button button-primary" data-auth="login">Sign in</button>';
      $("#myReportList").innerHTML = "";
      return;
    }
    try {
      await loadPersonal();
      renderNotifications();
    } catch (e) {
      $("#notificationList").innerHTML = empty(
        "Could not load notifications",
        e.message,
      );
    }
  }
  function renderNotifications() {
    $("#notificationList").innerHTML = state.notifications.length
      ? state.notifications
          .map(
            (n) =>
              `<article class="notification-item ${n.isRead ? "" : "unread"}"><div><small>${relativeDate(n.createdAt)}${n.isRead ? "" : " · unread"}</small><p>${esc(n.message)}</p></div><div class="inline-actions"><button class="text-action" data-open-notification="${esc(n.id)}">Open</button>${!n.isRead ? `<button class="text-action" data-read-notification="${esc(n.id)}">Mark read</button>` : ""}</div></article>`,
          )
          .join("")
      : empty(
          "You are up to date",
          "Follow a discussion or save a resource to receive relevant updates.",
        );
    $("#myReportList").innerHTML = state.myReports.length
      ? state.myReports
          .map(
            (r) =>
              `<article class="report-receipt"><span class="status-badge">${esc(r.status)}</span><b>${esc(r.reason)}</b><small>${relativeDate(r.createdAt)}</small>${r.decision ? `<p>${esc(r.decision)}: ${esc(r.decisionNote)}</p>` : '<p class="muted">Awaiting an administrator decision.</p>'}</article>`,
          )
          .join("")
      : empty(
          "No reports submitted",
          "Any content reports you submit will be listed here.",
        );
  }
  async function markRead(id, open = false) {
    const n = state.notifications.find((x) => x.id === id);
    if (!n) return;
    await request(`/api/notifications/${id}/read`, {
      method: "POST",
      data: {},
    });
    n.isRead = true;
    renderAccount();
    renderNotifications();
    if (open) {
      history.pushState(null, "", n.url.startsWith("/#") ? "/staffroom" + n.url.slice(1) : n.url);
      await refresh();
      await route();
    }
  }
  async function loadModeration() {
    if (!isAdmin()) {
      $("#reportList").innerHTML = empty(
        "Administrator access required",
        "Sign in with an administrator account to review reports.",
      );
      $("#moderationLog").innerHTML = "";
      return;
    }
    try {
      [state.reports, state.moderationLog] = await Promise.all([
        request("/api/admin/reports"),
        request("/api/admin/moderation-log"),
      ]);
      renderModeration();
    } catch (e) {
      $("#reportList").innerHTML = empty("Could not load the queue", e.message);
    }
  }
  function renderModeration() {
    const status = $("#reportStatus").value;
    $("#reportList").innerHTML =
      state.reports
        .filter((x) => !status || x.report.status === status)
        .map((x) => {
          const r = x.report;
          return `<article class="moderation-case"><div class="inline-actions"><span class="status-badge">${esc(r.status)}</span><span>${esc(r.targetType)} · ${esc(r.reason)}</span></div><h2>${esc(x.title || "Reported content")}</h2><blockquote class="preserve-lines">${esc(x.body || "Content unavailable")}</blockquote><p><b>Reported by ${esc(x.reporter)}</b> · ${relativeDate(r.createdAt)}</p><p>${esc(r.detail || "No additional details.")}</p>${r.status === "Open" ? `<button class="button button-primary" data-review-report="${esc(r.id)}">Review and decide</button>` : `<p class="decision-note"><b>${esc(r.decision)}</b>: ${esc(r.decisionNote)}<br/><small>${esc(x.resolvedBy || "Administrator")} · ${relativeDate(r.resolvedAt)}</small></p>${r.decision === "Hide" && x.isHidden ? `<button class="button button-outline" data-restore-report="${esc(r.id)}">Restore content</button>` : ""}`}</article>`;
        })
        .join("") ||
      empty(
        "No reports in this view",
        "New reports will appear here when submitted.",
      );
    $("#moderationLog").innerHTML = state.moderationLog.length
      ? state.moderationLog
          .map(
            (a) =>
              `<div class="audit-row"><b>${esc(a.action)}</b><span>${esc(a.note)}</span><small>${relativeDate(a.createdAt)}</small></div>`,
          )
          .join("")
      : empty(
          "No decisions recorded",
          "Decisions and restorations will be recorded here.",
        );
  }
  function reviewReport(id, restore = false) {
    const item = state.reports.find((x) => x.report.id === id);
    if (!item) return;
    const r = item.report;
    formDialog(
      restore ? "Restore moderated content" : "Review reported content",
      `<blockquote class="preserve-lines">${esc(item.body)}</blockquote><p><b>${esc(r.reason)}</b> · ${esc(r.detail)}</p>${
        restore
          ? ""
          : select("decision", "Decision", [
              {
                value: "Dismiss",
                label: "Dismiss report — keep content visible",
              },
              { value: "Hide", label: "Hide content — retain it for review" },
            ])
      }${area("note", restore ? "Reason for restoration" : "Reason for your decision", "", 1000)}`,
      async (values) => {
        await request(
          `/api/admin/reports/${id}/${restore ? "restore" : "resolve"}`,
          {
            method: "POST",
            data: {
              decision: restore ? "Restore" : values.decision,
              note: values.note,
              revision: r.revision,
            },
          },
        );
        dialog.close();
        await loadModeration();
        await refresh();
        await loadPersonal();
        setToast(
          restore
            ? "Content restored; action recorded."
            : "Decision recorded and affected accounts notified.",
        );
      },
      { label: restore ? "Restore content" : "Record decision" },
    );
  }
  async function loadAdmin() {
    if (!isAdmin()) {
      $("#adminGate").classList.remove("hidden");
      $("#adminDashboard").classList.add("hidden");
      state.adminSummary = null;
      return;
    }
    try {
      const s = await request("/api/admin/summary");
      state.adminSummary = s;
      $("#adminGate").classList.add("hidden");
      $("#adminDashboard").classList.remove("hidden");
      $("#adminEducators").textContent = s.educatorCount;
      $("#adminResources").textContent = s.resourceCount;
      $("#adminReplies").textContent = s.replyCount;
      $("#adminRegionCount").textContent = s.regions;
      const sorted = Object.entries(s.byRegion).sort((a, b) => b[1] - a[1]);
      $("#regionChart").innerHTML =
        sorted
          .map(
            ([r, n]) =>
              `<div class="bar-row"><span>${esc(r)}</span><div class="bar-track"><div class="bar-fill" style="width:${(n / Math.max(1, sorted[0]?.[1] || 0)) * 100}%"></div></div><strong>${n}</strong></div>`,
          )
          .join("") || "<p>No educator profiles yet.</p>";
      $("#insightList").innerHTML = [
        [
          "Registered accounts",
          `${s.accounts} accounts; ${s.sampleProfiles} labeled demonstration profiles remain in the directory.`,
        ],
        [
          "Reports awaiting review",
          `${s.openReports} reports are open. Review the moderation queue for context.`,
        ],
        [
          "Visible conversations",
          `${s.topics} discussions and ${s.replyCount} visible replies.`,
        ],
        [
          "Evidence limit",
          "Participation is recorded activity, not proof of educational needs or learning outcomes.",
        ],
      ]
        .map(
          ([title, body]) =>
            `<div class="insight-item"><span class="insight-marker">${icon("info")}</span><span><b>${esc(title)}</b><p>${esc(body)}</p></span></div>`,
        )
        .join("");
    } catch (e) {
      setToast(e.message);
    }
  }
  async function backupWorkspace() {
    if (!isAdmin()) return;
    const response = await fetch("/api/admin/backup", {
      method: "POST",
      headers: { "X-CSRF-TOKEN": state.session.csrfToken },
    });
    if (!response.ok) throw new Error("Backup could not be created.");
    const blob = await response.blob(),
      url = URL.createObjectURL(blob),
      link = document.createElement("a");
    link.href = url;
    link.download = `guroup-backup-${new Date().toISOString().slice(0, 10)}.zip`;
    link.click();
    setTimeout(() => URL.revokeObjectURL(url), 10000);
    setToast("Database and attachment backup downloaded.");
  }
  async function copyLink(path) {
    try {
      await navigator.clipboard.writeText(location.origin + path);
      setToast("Permanent link copied.");
    } catch {
      showDialog(
        "Permanent link",
        input("permalink", "Copy this address", {
          value: location.origin + path,
        }),
      );
      $("#wf-permalink").select();
    }
  }
  document.addEventListener("click", (e) => {
    const target = e.target.closest("button,a");
    if (!target) return;
    if (
      target.matches("[data-internal]") &&
      !e.metaKey &&
      !e.ctrlKey &&
      !e.shiftKey
    ) {
      e.preventDefault();
      history.pushState(null, "", target.getAttribute("href"));
      route();
      return;
    }
    const data = target.dataset;
    let operation;
    try {
      if (data.regionKind) {
        state.regionKind = data.regionKind;
        selectRegion(state.region);
        return;
      }
      if (data.closeDialog !== undefined) {
        dialog.close();
        return;
      }
      if (data.auth) {
        openAuth(data.auth);
        return;
      }
      if (data.signout !== undefined) {
        operation = signOut();
      } else if (data.editProfile !== undefined) {
        editProfile();
        return;
      } else if (data.view) {
        e.preventDefault();
        navTo(data.view);
        return;
      } else if (data.resource) {
        operation = openResource(data.resource);
      } else if (data.bookmark) {
        operation = bookmark(data.bookmark);
      } else if (data.readerSave) {
        saveToCollection(data.readerSave);
        return;
      } else if (data.topicLink) {
        operation = openTopic(data.topicLink);
      } else if (data.resourceDiscussion) {
        if (reader.open) {
          readerSkipClose = true;
          reader.close();
        }
        topicEditor(null, data.resourceDiscussion);
        return;
      } else if (data.editTopic) {
        topicEditor(state.data.topics.find((t) => t.id === data.editTopic));
        return;
      } else if (data.editReply) {
        editReply(data.editReply, data.parent);
        return;
      } else if (data.demoSignin) {
        operation = signInAsDemo();
      } else if (data.endorse) {
        operation = toggleEndorse(data.endorse);
      } else if (data.upvote) {
        operation = toggleUpvote(data.upvote);
      } else if (data.follow) {
        operation = toggleFollow(data.follow);
      } else if (data.helpful) {
        operation = markHelpful(data.helpful, data.parent);
      } else if (data.reportTopic) {
        reportContent("topic", data.reportTopic);
        return;
      } else if (data.reportReply) {
        reportContent("reply", data.reportReply);
        return;
      } else if (data.editResource) {
        resourceEditor(state.mine.find((r) => r.id === data.editResource));
        return;
      } else if (data.previewResource) {
        operation = openResource(data.previewResource, true);
      } else if (data.publishResource) {
        resourceAction(data.publishResource, "publish");
        return;
      } else if (data.archiveResource) {
        resourceAction(data.archiveResource, "archive");
        return;
      } else if (data.restoreResource) {
        resourceAction(data.restoreResource, "restore");
        return;
      } else if (data.openNotification) {
        operation = markRead(data.openNotification, true);
      } else if (data.readNotification) {
        operation = markRead(data.readNotification);
      } else if (data.reviewReport) {
        reviewReport(data.reviewReport);
        return;
      } else if (data.restoreReport) {
        reviewReport(data.restoreReport, true);
        return;
      } else if (data.copy) {
        operation = copyLink(data.copy);
      } else if (data.lens) {
        setLens(data.lens);
        $("#lensTitle").scrollIntoView({ behavior: "smooth", block: "center" });
        return;
      } else if (data.tag) {
        $("#topicTagFilter").value = data.tag;
        renderTopics();
        return;
      } else if (data.regionLibrary) {
        state.savedOnly = false;
        clearFilters();
        navTo("resources");
        $("#resourceRegionFilter").value = data.regionLibrary;
        renderResources();
        return;
      } else if (data.regionForum) {
        state.forumFilter = "all";
        navTo("forum");
        $("#forumRegionFilter").value = data.regionForum;
        renderTopics();
        return;
      }
      if (operation) {
        target.disabled = true;
        operation
          .catch((error) => setToast(error.message))
          .finally(() => {
            target.disabled = false;
          });
      }
    } catch (error) {
      setToast(error.message);
    }
  });
  $("#topicList").addEventListener("submit", async (e) => {
    const form = e.target.closest("[data-reply-form]");
    if (!form) return;
    e.preventDefault();
    if (form.dataset.pending) return;
    form.dataset.pending = "1";
    const button = $("button", form),
      error = $(`[data-reply-error="${CSS.escape(form.dataset.replyForm)}"]`);
    button.disabled = true;
    error.textContent = "";
    try {
      await request(`/api/topics/${form.dataset.replyForm}/replies`, {
        method: "POST",
        data: { body: form.elements.body.value },
      });
      await refresh();
      await loadPersonal();
      setToast("Reply posted.");
    } catch (e) {
      error.textContent = e.message;
    } finally {
      form.dataset.pending = "";
      button.disabled = false;
    }
  });
  function openSearch(options) {
    state.savedOnly = false;
    navTo("resources", options);
    renderResources();
    $("#resourceSearch").focus();
  }
  function findResources(query, options) {
    clearFilters();
    $("#resourceSearch").value = query;
    openSearch(options);
  }
  $("#homeSearchForm").onsubmit = (event) => {
    event.preventDefault();
    findResources($("#homeSearch").value.trim());
  };
  $("#quickSearch").onclick = () => openCommandPalette();
  $("#openShelf").onclick = () => {
    state.savedOnly = true;
    clearFilters();
    navTo("resources");
    renderResources();
  };
  $("#allResources").onclick = () => {
    state.savedOnly = false;
    renderResources();
  };
  $("#savedResources").onclick = () => {
    state.savedOnly = true;
    renderResources();
  };
  $("#collectionSelect").onchange = (e) => {
    state.collectionId = e.target.value;
    renderResources();
  };
  $("#newCollection").onclick = () => editCollection();
  $("#renameCollection").onclick = () => editCollection(true);
  $("#importShelf").onclick = () =>
    importBookmarks().catch((e) => setToast(e.message));
  $("#homeShare").onclick = () => resourceEditor();
  $("#openResourceForm").onclick = () => resourceEditor();
  $("#newDraft").onclick = () => resourceEditor();
  $("#refreshWork").onclick = loadWork;
  $("#workStatus").onchange = renderWork;
  $("#openTopicForm").onclick = () => topicEditor();
  $("#promptStart").onclick = () => topicEditor();
  $("#homeRegionLens").innerHTML =
    '<option value="">Across the Philippines</option>' +
    regions
      .map((r) => `<option value="${esc(r)}">${esc(shortRegion(r))}</option>`)
      .join("");
  $("#homeRegionLens").value = state.lens;
  $("#homeRegionLens").onchange = (e) => setLens(e.target.value);
  $("#resetLens").onclick = () => setLens("");
  $("#exploreLens").onclick = () => {
    navTo("map");
    if (state.lens) selectRegion(state.lens);
  };
  $("#mapRegionPicker").innerHTML =
    '<option value="">Choose a region</option>' +
    regions.map((r) => `<option>${esc(r)}</option>`).join("");
  $("#mapRegionPicker").onchange = (e) => {
    if (e.target.value) selectRegion(e.target.value);
  };
  [
    "resourceSearch",
    "subjectFilter",
    "resourceRegionFilter",
    "typeFilter",
    "gradeFilter",
    "languageFilter",
    "formatFilter",
    "requirementFilter",
    "resourceSort",
  ].forEach((id) =>
    $("#" + id)?.addEventListener(
      id === "resourceSearch" ? "input" : "change",
      renderResources,
    ),
  );
  $("#clearResourceFilters").onclick = () => {
    clearFilters();
    renderResources();
  };
  $("#topicSearch").oninput = renderTopics;
  $("#topicTagFilter").onchange = renderTopics;
  $("#forumRegionFilter").onchange = renderTopics;
  $$(".forum-tab").forEach(
    (b) =>
      (b.onclick = () => {
        state.forumFilter = b.dataset.forumFilter;
        $$(".forum-tab").forEach((el) =>
          el.classList.toggle("selected", el === b),
        );
        renderTopics();
      }),
  );
  $("#profileSearch").oninput = renderDirectory;
  $("#refreshAnalytics").onclick = loadAdmin;
  $("#refreshNotifications").onclick = loadNotifications;
  $("#refreshReports").onclick = loadModeration;
  $("#reportStatus").onchange = renderModeration;
  $("#markAllRead").onclick = async () => {
    if (!requireAccount()) return;
    try {
      await request("/api/notifications/read-all", {
        method: "POST",
        data: {},
      });
      await loadNotifications();
    } catch (e) {
      setToast(e.message);
    }
  };
  const backup = document.createElement("button");
  backup.className = "button button-outline";
  backup.id = "backupWorkspace";
  backup.textContent = "Download workspace backup";
  backup.onclick = () => backupWorkspace().catch((e) => setToast(e.message));
  $(".report-actions").prepend(backup);
  const drawMap = async () => {
    const svg = $("#philMap");
    if (svg.dataset.ready) return;
    try {
      const geo = await fetch("/data/philippines-adm1.geojson").then((r) => {
        if (!r.ok) throw new Error("Map data unavailable");
        return r.json();
      });
      const points = [];
      const flatten = (c) => {
        if (typeof c[0] === "number") points.push(c);
        else c.forEach(flatten);
      };
      geo.features.forEach((f) => flatten(f.geometry.coordinates));
      const xs = points.map((p) => p[0]),
        ys = points.map((p) => p[1]),
        minX = Math.min(...xs),
        maxX = Math.max(...xs),
        minY = Math.min(...ys),
        maxY = Math.max(...ys);
      const pad = 30,
        sx = 700 / (maxX - minX),
        sy = 800 / (maxY - minY),
        scale = Math.min(sx, sy),
        ox = (760 - (maxX - minX) * scale) / 2,
        oy = (860 - (maxY - minY) * scale) / 2;
      const point = (p) =>
        `${(ox + (p[0] - minX) * scale).toFixed(1)},${(860 - oy - (p[1] - minY) * scale).toFixed(1)}`;
      svg.innerHTML = "";
      state.mapPaths = [];
      for (const feature of geo.features) {
        const name = regionName(feature.properties.shapeName);
        let polygons =
          feature.geometry.type === "Polygon"
            ? [feature.geometry.coordinates]
            : feature.geometry.coordinates;
        const d = polygons
          .map((poly) =>
            poly.map((ring) => "M" + ring.map(point).join("L") + "Z").join(""),
          )
          .join("");
        const path = document.createElementNS(
          "http://www.w3.org/2000/svg",
          "path",
        );
        path.setAttribute("d", d);
        path.setAttribute("class", "map-region region-shape lvl-0");
        path.setAttribute("tabindex", "0");
        path.setAttribute("role", "button");
        path.setAttribute("aria-label", name);
        path.setAttribute("aria-pressed", "false");
        path.addEventListener("click", () => {
          if (!path.dataset.suppressClick) selectRegion(name);
        });
        path.addEventListener("pointerenter", (e) => showMapTooltip(name, e));
        path.addEventListener("pointermove", (e) => showMapTooltip(name, e));
        path.addEventListener("pointerleave", () => $("#mapTooltip")?.classList.add("hidden"));
        path.addEventListener("keydown", (e) => {
          if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            selectRegion(name);
          }
        });
        svg.appendChild(path);
        state.mapPaths.push({ el: path, name });
      }
      svg.dataset.ready = "1";
      updateMapChoropleth();
      if (state.region) selectRegion(state.region);
    } catch {
      svg.innerHTML =
        '<text x="380" y="420" text-anchor="middle" fill="#788079" font-size="15">Region boundaries could not be loaded.</text>';
    }
  };
  const mapSvg = $("#philMap");
  mapSvg.addEventListener(
    "wheel",
    (e) => {
      if (!mapSvg.dataset.ready) return;
      e.preventDefault();
      const b = mapSvg.viewBox.baseVal,
        rect = mapSvg.getBoundingClientRect(),
        factor = e.deltaY < 0 ? 0.86 : 1.16,
        nw = Math.min(760, Math.max(250, b.width * factor)),
        nh = (nw * 860) / 760,
        rx = (e.clientX - rect.left) / rect.width,
        ry = (e.clientY - rect.top) / rect.height;
      const nx = b.x + (b.width - nw) * rx,
        ny = b.y + (b.height - nh) * ry;
      mapSvg.setAttribute("viewBox", `${nx} ${ny} ${nw} ${nh}`);
    },
    { passive: false },
  );
  let mapDrag = null;
  mapSvg.addEventListener("pointerdown", (e) => {
    if (e.button !== 0) return;
    mapDrag = {
      x: e.clientX,
      y: e.clientY,
      box:
        mapSvg.viewBox.baseVal.x +
        " " +
        mapSvg.viewBox.baseVal.y +
        " " +
        mapSvg.viewBox.baseVal.width +
        " " +
        mapSvg.viewBox.baseVal.height,
      moved: false,
    };
  });
  mapSvg.addEventListener("pointermove", (e) => {
    if (!mapDrag) return;
    const [x, y, w, h] = mapDrag.box.split(" ").map(Number),
      rect = mapSvg.getBoundingClientRect(),
      dx = e.clientX - mapDrag.x,
      dy = e.clientY - mapDrag.y;
    if (Math.abs(dx) + Math.abs(dy) > 4) {
      mapDrag.moved = true;
      mapSvg.setPointerCapture(e.pointerId);
    }
    if (mapDrag.moved)
      mapSvg.setAttribute(
        "viewBox",
        `${x - (dx / rect.width) * w} ${y - (dy / rect.height) * h} ${w} ${h}`,
      );
  });
  mapSvg.addEventListener("pointerup", () => {
    if (mapDrag?.moved) {
      const paths = $$(".map-region", mapSvg);
      paths.forEach((p) => (p.dataset.suppressClick = "1"));
      setTimeout(
        () => paths.forEach((p) => delete p.dataset.suppressClick),
        80,
      );
    }
    mapDrag = null;
  });
  mapSvg.addEventListener("dblclick", () =>
    mapSvg.setAttribute("viewBox", "0 0 760 860"),
  );
  mapSvg.addEventListener("pointercancel", () => {
    mapDrag = null;
  });
  const zoomMap = (factor) => {
    const b = mapSvg.viewBox.baseVal,
      width = Math.min(760, Math.max(250, b.width * factor)),
      height = (width * 860) / 760;
    mapSvg.setAttribute(
      "viewBox",
      `${b.x + (b.width - width) / 2} ${b.y + (b.height - height) / 2} ${width} ${height}`,
    );
  };
  $("#mapZoomIn").addEventListener("click", () => zoomMap(0.8));
  $("#mapZoomOut").addEventListener("click", () => zoomMap(1.25));
  $("#mapReset").addEventListener("click", () =>
    mapSvg.setAttribute("viewBox", "0 0 760 860"),
  );
  async function signInAsDemo() {
    await request("/api/auth/login", {
      method: "POST",
      data: { email: "demo@guroup.example", password: "GuroUPDemo!2026" },
    });
    if (dialog.open) dialog.close();
    await loadSession();
    await loadPersonal();
    await refresh();
    if (reader.open && readerResource) await openResource(readerResource.id, false, false);
    setToast("Signed in as Demo Teacher (Elena Bautista).");
  }

  async function toggleEndorse(id) {
    if (!requireAccount()) return;
    const item = state.data.resources.find((r) => r.id === id) || readerResource;
    const endorsed = !!item?.endorsed;
    const res = await request(`/api/resources/${encodeURIComponent(id)}/endorse`, {
      method: endorsed ? "DELETE" : "POST",
      data: endorsed ? undefined : {},
    });
    await refresh();
    if (reader.open && readerResource?.id === id) await openResource(id, false, false);
    setToast(res.endorsed ? "Marked useful in class!" : "Endorsement removed.");
  }

  async function toggleUpvote(id) {
    if (!requireAccount()) return;
    const item = state.data.topics.find((t) => t.id === id);
    const voted = !!item?.voted;
    const res = await request(`/api/topics/${encodeURIComponent(id)}/upvote`, {
      method: voted ? "DELETE" : "POST",
      data: voted ? undefined : {},
    });
    await refresh();
    setToast(res.voted ? "Discussion upvoted." : "Upvote removed.");
  }

  function regionActivityCount(name) {
    const p = state.data.profiles.filter((x) => x.region === name).length;
    const r = state.data.resources.filter((x) => x.region === name).length;
    const t = state.data.topics.filter((x) => x.region === name).length;
    return { p, r, t, total: p + r + t };
  }

  function updateMapChoropleth() {
    if (!state.mapPaths?.length) return;
    for (const { el, name } of state.mapPaths) {
      const { total } = regionActivityCount(name);
      const lvl = total >= 5 ? "lvl-3" : total >= 3 ? "lvl-2" : total >= 1 ? "lvl-1" : "lvl-0";
      el.classList.remove("lvl-0", "lvl-1", "lvl-2", "lvl-3");
      el.classList.add(lvl);
    }
  }

  function showMapTooltip(name, event) {
    const tip = $("#mapTooltip");
    const stage = $(".map-stage");
    if (!tip || !stage) return;
    const { p, r, t } = regionActivityCount(name);
    tip.innerHTML = `<strong>${esc(shortRegion(name))}</strong>${p} educator${p === 1 ? "" : "s"} · ${r} resource${r === 1 ? "" : "s"} · ${t} topic${t === 1 ? "" : "s"}`;
    tip.classList.remove("hidden");
    const rect = stage.getBoundingClientRect();
    const x = Math.min(rect.width - 210, Math.max(12, event.clientX - rect.left + 14));
    const y = Math.min(rect.height - 70, Math.max(12, event.clientY - rect.top - 12));
    tip.style.left = `${x}px`;
    tip.style.top = `${y}px`;
  }

  // Universal Command Palette (Cmd+K / Ctrl+K / /)
  const cpDialog = $("#commandPalette");
  const cpInput = $("#cpInput");
  const cpResults = $("#cpResults");
  let cpItems = [];
  let cpIndex = 0;

  function renderCommandPalette() {
    if (!cpResults) return;
    const q = (cpInput?.value || "").trim().toLowerCase();
    const actions = [
      { group: "Quick Actions", title: "Share a classroom resource", sub: "Create a private draft or upload a worksheet", tag: "Action", run: () => resourceEditor() },
      { group: "Quick Actions", title: "Start a classroom discussion", sub: "Ask a question or compare lesson approaches", tag: "Action", run: () => topicEditor() },
      { group: "Quick Actions", title: "Open Philippine Regional Atlas", sub: "Explore educators and resources across 17 regions", tag: "View", run: () => navTo("map") },
      { group: "Quick Actions", title: "Toggle Dark / Light theme", sub: "Switch workspace appearance", tag: "Theme", run: () => $("#portal-theme")?.click() },
      ...(!authenticated() ? [{ group: "Quick Actions", title: "1-Click Demo Teacher Sign-In", sub: "Sign in as demo@guroup.example", tag: "Demo", run: () => signInAsDemo().catch((e) => setToast(e.message)) }] : []),
    ];
    const resources = state.data.resources.map((r) => ({
      group: "Resources",
      title: r.title,
      sub: `${r.subject} · ${r.gradeLevel} · ${shortRegion(r.region)}`,
      tag: r.format || "Resource",
      run: () => openResource(r.id).catch((e) => setToast(e.message)),
    }));
    const topics = state.data.topics.map((t) => {
      const replyCount = (t.replies || []).length;
      return {
        group: "Discussions",
        title: t.title,
        sub: `${t.author} · ${shortRegion(t.region)} · ${replyCount} ${replyCount === 1 ? "reply" : "replies"}`,
        tag: t.helpfulReplyId ? "Solved" : "Topic",
        run: () => openTopic(t.id).catch((e) => setToast(e.message)),
      };
    });
    const educators = state.data.profiles.map((p) => ({
      group: "Educators",
      title: p.name,
      sub: `${p.subject || p.role} · ${p.school} · ${shortRegion(p.region)}`,
      tag: "Profile",
      run: () => openEducator(p.id).catch((e) => setToast(e.message)),
    }));
    const regionItems = regions.map((name) => ({
      group: "Philippine Regions",
      title: name,
      sub: "Inspect regional educators, resources, and discussions",
      tag: "Region",
      run: () => { navTo("map"); selectRegion(name); },
    }));

    const all = [...actions, ...resources, ...topics, ...educators, ...regionItems];
    cpItems = q
      ? all.filter((it) => `${it.title} ${it.sub} ${it.tag} ${it.group}`.toLowerCase().includes(q)).slice(0, 14)
      : [...actions, ...resources.slice(0, 4), ...topics.slice(0, 3)];
    cpIndex = 0;

    if (!cpItems.length) {
      cpResults.innerHTML = '<div class="cp-empty">No matching resources, discussions, or regions found.</div>';
      return;
    }
    let lastGroup = "";
    cpResults.innerHTML = cpItems
      .map((it, i) => {
        const heading = it.group !== lastGroup ? `<div class="cp-group">${esc(it.group)}</div>` : "";
        lastGroup = it.group;
        return `${heading}<button type="button" class="cp-item ${i === 0 ? "active" : ""}" data-cp-idx="${i}" role="option"><span class="cp-item-main"><strong>${esc(it.title)}</strong><small>${esc(it.sub)}</small></span><span class="cp-item-tag">${esc(it.tag)}</span></button>`;
      })
      .join("");
  }

  function openCommandPalette() {
    if (!cpDialog) return openSearch();
    cpInput.value = "";
    renderCommandPalette();
    if (!cpDialog.open) cpDialog.showModal();
    cpInput.focus();
  }

  cpInput?.addEventListener("input", renderCommandPalette);
  cpDialog?.addEventListener("click", (e) => {
    if (e.target === cpDialog) cpDialog.close();
    const btn = e.target.closest("[data-cp-idx]");
    if (btn) {
      const item = cpItems[Number(btn.dataset.cpIdx)];
      cpDialog.close();
      item?.run();
    }
  });
  cpInput?.addEventListener("keydown", (e) => {
    if (!cpItems.length) return;
    if (e.key === "ArrowDown" || e.key === "ArrowUp") {
      e.preventDefault();
      cpIndex = (cpIndex + (e.key === "ArrowDown" ? 1 : -1) + cpItems.length) % cpItems.length;
      $$(".cp-item", cpResults).forEach((el, idx) => {
        el.classList.toggle("active", idx === cpIndex);
        if (idx === cpIndex) el.scrollIntoView({ block: "nearest" });
      });
    } else if (e.key === "Enter") {
      e.preventDefault();
      const item = cpItems[cpIndex];
      cpDialog.close();
      item?.run();
    }
  });
  document.addEventListener("keydown", (e) => {
    const tag = document.activeElement?.tagName;
    const typing = ["INPUT", "TEXTAREA", "SELECT"].includes(tag) || document.activeElement?.isContentEditable;
    if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === "k") {
      e.preventDefault();
      if (cpDialog?.open) cpDialog.close();
      else openCommandPalette();
    } else if (e.key === "/" && !typing && !cpDialog?.open && !reader.open && !dialog.open) {
      e.preventDefault();
      openCommandPalette();
    }
  });

  async function start() {
    try {
      state.options = await request("/api/options");
      await loadSession();
      await loadPersonal();
      await refresh();
      await route();
      const url = new URL(location.href);
      const auth = url.searchParams.get("auth");
      if (url.pathname === "/staffroom" && ["login", "register"].includes(auth)) {
        url.searchParams.delete("auth");
        history.replaceState(null, "", url);
        openAuth(auth);
      }
    } catch (e) {
      $("#loadError").classList.remove("hidden");
      setToast(e.message);
    }
  }
  $("#retryLoad").onclick = start;
  setInterval(() => {
    if (authenticated() && !document.hidden)
      loadPersonal()
        .then(() => {
          if ($("#view-notifications").classList.contains("active"))
            renderNotifications();
        })
        .catch(() => {});
  }, 45000);
  start();
})();
