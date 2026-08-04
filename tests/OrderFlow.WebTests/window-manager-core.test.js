const test = require("node:test");
const assert = require("node:assert/strict");
const {
  clamp,
  calculateTranslationBounds,
  calculateBoundedTranslation,
  promoteToFront,
  createDisclosureLabel
} = require("../../src/OrderFlow.Web/window-manager-core.js");

test("clamp keeps a value inside inclusive bounds", () => {
  assert.equal(clamp(-10, 0, 20), 0);
  assert.equal(clamp(12, 0, 20), 12);
  assert.equal(clamp(40, 0, 20), 20);
});

test("translation bounds keep the full window width inside the desktop", () => {
  const bounds = calculateTranslationBounds({
    baseLeft: 300,
    baseTop: 80,
    windowWidth: 420,
    titlebarHeight: 27,
    desktopLeft: 20,
    desktopTop: 40,
    desktopRight: 1020,
    desktopBottom: 900
  });

  assert.deepEqual(bounds, { minX: -280, maxX: 300, minY: -40, maxY: 793 });
});

test("translation bounds remain valid when a window is wider than its desktop", () => {
  const bounds = calculateTranslationBounds({
    baseLeft: 20,
    baseTop: 50,
    windowWidth: 1200,
    titlebarHeight: 27,
    desktopLeft: 20,
    desktopTop: 40,
    desktopRight: 900,
    desktopBottom: 700
  });

  assert.equal(bounds.minX, 0);
  assert.equal(bounds.maxX, 0);
});

test("dragging applies pointer delta to the original translation", () => {
  const position = calculateBoundedTranslation({
    originX: 10,
    originY: -5,
    pointerStartX: 100,
    pointerStartY: 100,
    pointerX: 145,
    pointerY: 125,
    bounds: { minX: -200, maxX: 200, minY: -100, maxY: 300 }
  });

  assert.deepEqual(position, { x: 55, y: 20 });
});

test("dragging is clamped before a title bar can leave the desktop", () => {
  const position = calculateBoundedTranslation({
    originX: 0,
    originY: 0,
    pointerStartX: 200,
    pointerStartY: 200,
    pointerX: 1200,
    pointerY: -500,
    bounds: { minX: -100, maxX: 240, minY: -50, maxY: 500 }
  });

  assert.deepEqual(position, { x: 240, y: -50 });
});

test("promoting a window keeps a bounded unique z-order", () => {
  assert.deepEqual(promoteToFront(["access", "catalog", "reports"], "catalog"), [
    "access",
    "reports",
    "catalog"
  ]);
});

test("collapse labels describe state changes in both interface languages", () => {
  assert.equal(
    createDisclosureLabel({ title: "Katalog produktów", collapsed: false, language: "pl" }),
    "Zwiń okno: Katalog produktów"
  );
  assert.equal(
    createDisclosureLabel({ title: "Product catalog", collapsed: true, language: "en" }),
    "Expand window: Product catalog"
  );
});
