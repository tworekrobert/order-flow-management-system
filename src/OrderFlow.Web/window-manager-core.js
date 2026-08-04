(function exposeWindowManagerCore(root, factory) {
  const api = factory();

  if (typeof module === "object" && module.exports) {
    module.exports = api;
  }

  root.OrderFlowWindowManagerCore = api;
})(typeof globalThis !== "undefined" ? globalThis : window, function createWindowManagerCore() {
  "use strict";

  function clamp(value, minimum, maximum) {
    const safeMaximum = Math.max(minimum, maximum);
    return Math.min(Math.max(value, minimum), safeMaximum);
  }

  function calculateTranslationBounds({
    baseLeft,
    baseTop,
    windowWidth,
    titlebarHeight,
    desktopLeft,
    desktopTop,
    desktopRight,
    desktopBottom
  }) {
    const minX = desktopLeft - baseLeft;
    const maxX = desktopRight - baseLeft - windowWidth;
    const minY = desktopTop - baseTop;
    const maxY = desktopBottom - baseTop - titlebarHeight;

    return {
      minX,
      maxX: Math.max(minX, maxX),
      minY,
      maxY: Math.max(minY, maxY)
    };
  }

  function calculateBoundedTranslation({
    originX,
    originY,
    pointerStartX,
    pointerStartY,
    pointerX,
    pointerY,
    bounds
  }) {
    return {
      x: clamp(originX + pointerX - pointerStartX, bounds.minX, bounds.maxX),
      y: clamp(originY + pointerY - pointerStartY, bounds.minY, bounds.maxY)
    };
  }

  function promoteToFront(items, selectedItem) {
    return items.filter((item) => item !== selectedItem).concat(selectedItem);
  }

  function createDisclosureLabel({ title, collapsed, language }) {
    if (language === "pl") return `${collapsed ? "Rozwiń" : "Zwiń"} okno: ${title}`;
    return `${collapsed ? "Expand" : "Collapse"} window: ${title}`;
  }

  return Object.freeze({
    clamp,
    calculateTranslationBounds,
    calculateBoundedTranslation,
    promoteToFront,
    createDisclosureLabel
  });
});
