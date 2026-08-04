(function initializeWindowManager(global) {
  "use strict";

  const core = global.OrderFlowWindowManagerCore;
  const desktop = document.querySelector(".desktop-grid");
  const windows = Array.from(document.querySelectorAll(".classic-window"));
  const desktopMode = global.matchMedia("(min-width: 901px)");
  const stateByWindow = new WeakMap();
  let zOrder = [...windows];
  let activeWindow = null;
  let activeDrag = null;

  if (!core || !desktop || !windows.length) return;

  function setTranslation(windowNode, x, y) {
    const state = stateByWindow.get(windowNode);
    state.x = Math.round(x);
    state.y = Math.round(y);
    windowNode.dataset.windowX = String(state.x);
    windowNode.dataset.windowY = String(state.y);
    windowNode.style.setProperty("--window-x", `${state.x}px`);
    windowNode.style.setProperty("--window-y", `${state.y}px`);
  }

  function reorderWindows(windowNode) {
    zOrder = core.promoteToFront(zOrder, windowNode);
    zOrder.forEach((item, index) => {
      item.style.zIndex = String(index + 1);
    });
  }

  function activateWindow(windowNode) {
    if (!windowNode || windowNode.hidden) return;
    activeWindow = windowNode;
    reorderWindows(windowNode);
    windows.forEach((item) => {
      const isActive = item === windowNode;
      item.classList.toggle("is-active-window", isActive);
      item.querySelector(".window-titlebar")?.classList.toggle("active", isActive);
    });
  }

  function visibleWindow(preferredId = "dispatchPanel") {
    const preferred = document.getElementById(preferredId);
    if (preferred && !preferred.hidden) return preferred;
    return windows.find((item) => !item.hidden) || null;
  }

  function ensureActiveWindow() {
    if (!activeWindow || activeWindow.hidden) activateWindow(visibleWindow());
  }

  function activateWindowById(windowId) {
    const windowNode = document.getElementById(windowId);
    if (!windowNode || windowNode.hidden || !stateByWindow.has(windowNode)) return false;
    activateWindow(windowNode);
    return true;
  }

  function controlLabel(windowNode) {
    const title = windowNode.querySelector(".window-titlebar strong")?.textContent?.trim() || windowNode.id;
    const collapsed = stateByWindow.get(windowNode).collapsed;
    return core.createDisclosureLabel({ title, collapsed, language: document.documentElement.lang });
  }

  function updateControl(windowNode) {
    const state = stateByWindow.get(windowNode);
    const control = windowNode.querySelector(".window-control");
    control.setAttribute("aria-expanded", String(!state.collapsed));
    control.setAttribute("aria-label", controlLabel(windowNode));
    control.title = control.getAttribute("aria-label");
  }

  function setCollapsed(windowNode, collapsed) {
    const state = stateByWindow.get(windowNode);
    state.collapsed = collapsed;
    windowNode.classList.toggle("is-collapsed", collapsed);
    state.body.hidden = collapsed;
    updateControl(windowNode);
  }

  function refreshLabels() {
    windows.forEach(updateControl);
  }

  function calculateBounds(windowNode, state) {
    const windowRect = windowNode.getBoundingClientRect();
    const desktopRect = desktop.getBoundingClientRect();
    const titlebarRect = state.titlebar.getBoundingClientRect();

    return core.calculateTranslationBounds({
      baseLeft: windowRect.left - state.x,
      baseTop: windowRect.top - state.y,
      windowWidth: windowRect.width,
      titlebarHeight: titlebarRect.height,
      desktopLeft: desktopRect.left,
      desktopTop: desktopRect.top,
      desktopRight: desktopRect.right,
      desktopBottom: desktopRect.bottom
    });
  }

  function stopDrag(pointerId) {
    if (!activeDrag || (pointerId !== undefined && activeDrag.pointerId !== pointerId)) return;
    const { titlebar } = activeDrag;
    titlebar.classList.remove("is-dragging");
    if (titlebar.hasPointerCapture?.(activeDrag.pointerId)) {
      titlebar.releasePointerCapture(activeDrag.pointerId);
    }
    activeDrag = null;
  }

  function startDrag(event, windowNode, state) {
    if (!desktopMode.matches || event.button !== 0 || event.target.closest(".window-control")) return;

    event.preventDefault();
    activateWindow(windowNode);
    activeDrag = {
      windowNode,
      titlebar: state.titlebar,
      pointerId: event.pointerId,
      pointerStartX: event.clientX,
      pointerStartY: event.clientY,
      originX: state.x,
      originY: state.y,
      bounds: calculateBounds(windowNode, state)
    };
    state.titlebar.classList.add("is-dragging");
    state.titlebar.setPointerCapture(event.pointerId);
  }

  function moveDrag(event) {
    if (!activeDrag || activeDrag.pointerId !== event.pointerId) return;
    event.preventDefault();
    const position = core.calculateBoundedTranslation({
      originX: activeDrag.originX,
      originY: activeDrag.originY,
      pointerStartX: activeDrag.pointerStartX,
      pointerStartY: activeDrag.pointerStartY,
      pointerX: event.clientX,
      pointerY: event.clientY,
      bounds: activeDrag.bounds
    });
    setTranslation(activeDrag.windowNode, position.x, position.y);
  }

  function constrainWindow(windowNode) {
    if (!desktopMode.matches || windowNode.hidden) return;
    const state = stateByWindow.get(windowNode);
    const bounds = calculateBounds(windowNode, state);
    setTranslation(
      windowNode,
      core.clamp(state.x, bounds.minX, bounds.maxX),
      core.clamp(state.y, bounds.minY, bounds.maxY)
    );
  }

  function resetLayout() {
    stopDrag();
    windows.forEach((windowNode) => {
      setTranslation(windowNode, 0, 0);
      setCollapsed(windowNode, false);
    });
    activateWindow(visibleWindow());
  }

  windows.forEach((windowNode, index) => {
    const titlebar = windowNode.querySelector(".window-titlebar");
    const control = windowNode.querySelector(".window-control");
    const body = windowNode.querySelector(".window-body");
    if (!windowNode.id || !titlebar || !control || !body) return;

    const bodyId = `${windowNode.id}Content`;
    body.id = bodyId;
    control.setAttribute("aria-controls", bodyId);
    stateByWindow.set(windowNode, { x: 0, y: 0, collapsed: false, titlebar, body });
    windowNode.dataset.windowManaged = "true";
    windowNode.dataset.windowX = "0";
    windowNode.dataset.windowY = "0";
    windowNode.style.zIndex = String(index + 1);

    windowNode.addEventListener("pointerdown", () => activateWindow(windowNode));
    control.addEventListener("click", () => {
      const state = stateByWindow.get(windowNode);
      setCollapsed(windowNode, !state.collapsed);
      activateWindow(windowNode);
    });
    titlebar.addEventListener("pointerdown", (event) => startDrag(event, windowNode, stateByWindow.get(windowNode)));
    updateControl(windowNode);
  });

  global.addEventListener("pointermove", moveDrag, { passive: false });
  global.addEventListener("pointerup", (event) => stopDrag(event.pointerId));
  global.addEventListener("pointercancel", (event) => stopDrag(event.pointerId));
  document.getElementById("resetWindowLayout")?.addEventListener("click", resetLayout);
  desktopMode.addEventListener("change", () => {
    stopDrag();
    if (desktopMode.matches) global.requestAnimationFrame(() => windows.forEach(constrainWindow));
  });
  global.addEventListener("resize", () => {
    if (desktopMode.matches) global.requestAnimationFrame(() => windows.forEach(constrainWindow));
  });

  activateWindow(visibleWindow());

  global.OrderFlowWindowManager = Object.freeze({
    activateWindowById,
    ensureActiveWindow,
    refreshLabels,
    resetLayout,
    getState: () => windows.map((windowNode) => {
      const state = stateByWindow.get(windowNode);
      return {
        id: windowNode.id,
        x: state.x,
        y: state.y,
        collapsed: state.collapsed,
        active: windowNode === activeWindow,
        zIndex: Number(windowNode.style.zIndex)
      };
    })
  });
})(globalThis);
