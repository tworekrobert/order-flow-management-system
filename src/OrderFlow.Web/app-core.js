(function exposeAppCore(root, factory) {
  const api = factory();

  if (typeof module === "object" && module.exports) {
    module.exports = api;
  }

  root.OrderFlowAppCore = api;
})(typeof globalThis !== "undefined" ? globalThis : window, function createAppCore() {
  "use strict";

  function mergeOrderSummary(order, summary) {
    if (!order || !summary || order.id !== summary.id) return order;
    return { ...order, ...summary };
  }

  function reconcileOrderReferences({ role, lastOrder, selectedOrder, orders }) {
    const safeOrders = Array.isArray(orders) ? orders : [];
    const summaryById = new Map(safeOrders.map((order) => [order.id, order]));
    const latestCustomerOrder = role === "Customer" ? safeOrders[0] || null : null;

    return {
      lastOrder: lastOrder
        ? mergeOrderSummary(lastOrder, summaryById.get(lastOrder.id))
        : latestCustomerOrder,
      selectedOrder: selectedOrder
        ? mergeOrderSummary(selectedOrder, summaryById.get(selectedOrder.id))
        : null,
      selectedOrderExists: Boolean(selectedOrder && summaryById.has(selectedOrder.id))
    };
  }

  function canSimulatePayment(role, order) {
    return role === "Customer" && order?.status === "PendingPayment";
  }

  function hasAnyRole(role, allowedRoles) {
    return Boolean(role) && allowedRoles.includes(role);
  }

  return Object.freeze({
    mergeOrderSummary,
    reconcileOrderReferences,
    canSimulatePayment,
    hasAnyRole
  });
});
