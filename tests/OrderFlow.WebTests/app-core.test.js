const test = require("node:test");
const assert = require("node:assert/strict");
const {
  mergeOrderSummary,
  reconcileOrderReferences,
  canSimulatePayment,
  hasAnyRole
} = require("../../src/OrderFlow.Web/app-core.js");

test("an updated order summary replaces stale status without dropping timeline details", () => {
  const details = { id: "order-1", status: "PendingPayment", history: ["PendingPayment"], items: ["item-1"] };
  const summary = { id: "order-1", status: "Paid", totalAmount: 199.99 };

  assert.deepEqual(mergeOrderSummary(details, summary), {
    id: "order-1",
    status: "Paid",
    totalAmount: 199.99,
    history: ["PendingPayment"],
    items: ["item-1"]
  });
});

test("history reconciliation restores the latest customer order after page reload", () => {
  const result = reconcileOrderReferences({
    role: "Customer",
    lastOrder: null,
    selectedOrder: null,
    orders: [
      { id: "latest", status: "Paid" },
      { id: "older", status: "Completed" }
    ]
  });

  assert.deepEqual(result.lastOrder, { id: "latest", status: "Paid" });
});

test("history reconciliation refreshes visible references and removes unavailable selection", () => {
  const refreshed = reconcileOrderReferences({
    role: "Customer",
    lastOrder: { id: "order-1", status: "PendingPayment" },
    selectedOrder: { id: "order-1", status: "PendingPayment", history: [] },
    orders: [{ id: "order-1", status: "Paid" }]
  });
  const missing = reconcileOrderReferences({
    role: "Customer",
    lastOrder: null,
    selectedOrder: { id: "missing", status: "PendingPayment" },
    orders: []
  });

  assert.equal(refreshed.lastOrder.status, "Paid");
  assert.equal(refreshed.selectedOrder.status, "Paid");
  assert.equal(refreshed.selectedOrderExists, true);
  assert.equal(missing.selectedOrderExists, false);
});

test("payment and role guards match the UI authorization model", () => {
  assert.equal(canSimulatePayment("Customer", { status: "PendingPayment" }), true);
  assert.equal(canSimulatePayment("Customer", { status: "Paid" }), false);
  assert.equal(canSimulatePayment("Administrator", { status: "PendingPayment" }), false);
  assert.equal(hasAnyRole("Manager", ["Manager", "Administrator"]), true);
  assert.equal(hasAnyRole("Customer", ["Manager", "Administrator"]), false);
});
