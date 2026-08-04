const API_BASE = `http://${window.location.hostname || "localhost"}:8080`;
const appCore = globalThis.OrderFlowAppCore;

const translations = {
  en: {
    accessManagerTitle: "Access Manager",
    session: "Session",
    notLoggedIn: "Not logged in",
    loggedIn: "Logged in",
    logout: "Log out",
    windowHelp: "Drag windows by the striped title bar",
    resetWindowLayout: "Reset windows",
    customer: "Customer",
    warehouse: "Warehouse",
    manager: "Manager",
    admin: "Admin",
    email: "Email",
    password: "Password",
    login: "Log in",
    createCustomerAccount: "Create customer account",
    firstName: "First name",
    lastName: "Last name",
    register: "Register and sign in",
    registrationComplete: "Customer account created",
    invalidCredentials: "Email or password is incorrect.",
    sessionExpired: "Your session expired. Sign in again to continue.",
    heroKicker: "OrderFlow control room",
    dashboardTitle: "Order dispatch board",
    dashboardSubtitle: "A practical operations screen for catalog lookup, stock reservation, payment simulation, warehouse handoff and reports.",
    currentStage: "Current stage",
    stageHint: "The interface follows your actual demo progress.",
    systemStatusTitle: "System Status",
    apiCardTitle: "Backend",
    productsCardTitle: "Catalog",
    cartCardTitle: "Cart",
    lastOrderCardTitle: "Last order",
    checkingApi: "Checking API...",
    apiReady: "API ready",
    apiDown: "API unavailable",
    noOrderYet: "No order yet",
    stageMapTitle: "One order, five concrete states",
    stageMapText: "Each step matches a backend operation and the active state changes while you move through the demo.",
    stageCatalog: "Catalog",
    stageCatalogText: "Choose products.",
    stageCart: "Cart",
    stageCartText: "Prepare order lines.",
    stagePayment: "Payment",
    stagePaymentText: "Reserve stock and confirm payment.",
    stageWarehouse: "Warehouse",
    stageWarehouseText: "Process, ship and complete.",
    stageReports: "Reports",
    stageReportsText: "Read operational metrics.",
    catalogTitle: "Product catalog",
    catalogSubtitle: "Search products, add items to the cart and create an order.",
    searchPlaceholder: "Search by name or SKU",
    sortName: "Name",
    sortCategory: "Category",
    loadProducts: "Load",
    noProducts: "No products match the current filter.",
    add: "Add",
    available: "Available",
    outOfStock: "Out of stock",
    edit: "Edit",
    deactivate: "Deactivate",
    confirmDeactivate: "Deactivate this product? Existing orders will remain unchanged.",
    cartTitle: "Cart and payment",
    cartSummaryTitle: "Prepared basket",
    items: "items",
    emptyCart: "Cart is empty.",
    remove: "Remove",
    createOrder: "Create order",
    simulatePayment: "Simulate payment",
    orderCreated: "Order created",
    paymentSucceeded: "Payment succeeded",
    paymentNotAvailable: "Only an order awaiting payment can be paid.",
    warehouseTitle: "Warehouse queue",
    warehouseSubtitle: "Log in as WarehouseEmployee to process, ship and complete orders.",
    statusPaid: "Paid",
    statusProcessing: "Processing",
    statusShipped: "Shipped",
    loadQueue: "Load queue",
    queueEmpty: "Queue is empty.",
    process: "Start processing",
    ship: "Ship",
    complete: "Complete",
    historyTitle: "Order history",
    historySubtitle: "Review orders and open the exact status timeline recorded by the backend.",
    loadHistory: "Load history",
    historyEmpty: "No order history loaded.",
    historyLoginRequired: "Sign in to load order history.",
    historyNoOrders: "No orders found for this account.",
    viewTimeline: "Open timeline",
    timeline: "Timeline",
    changedBy: "Actor",
    reportsTitle: "Operational reports",
    reportsSubtitle: "Log in as Manager or Administrator to view sales, statuses, top products and fulfilment time.",
    loadReports: "Load reports",
    reportsEmpty: "Reports will appear here after loading real backend data.",
    sales: "Sales",
    orders: "Orders",
    ordersByStatus: "Orders by status",
    topProducts: "Top products",
    fulfilmentTime: "Average fulfilment time",
    adminToolsTitle: "Catalog administration",
    productName: "Product name",
    category: "Category",
    price: "Price",
    description: "Description",
    initialStock: "Initial stock",
    createProduct: "Create product",
    saveChanges: "Save changes",
    cancelEdit: "Cancel edit",
    productCreated: "Product and stock item created",
    productUpdated: "Product updated",
    productDeactivated: "Product deactivated",
    loadStock: "Load stock",
    stockEmpty: "Select a warehouse to manage its stock.",
    stockDelta: "Stock change",
    reserved: "reserved",
    apply: "Apply",
    loadAudit: "Load audit log",
    auditEmpty: "Audit entries will appear here.",
    requiresLogin: "Please log in first.",
    requiresCustomer: "Use a Customer account to create an order.",
    success: "Success",
    error: "Error",
    quantity: "Quantity",
    total: "Total",
    status: "Status",
    pendingPayment: "Pending payment",
    paid: "Paid",
    processing: "Processing",
    shipped: "Shipped",
    completed: "Completed",
    cancelled: "Cancelled",
    refunded: "Refunded",
    draft: "Draft"
  },
  pl: {
    accessManagerTitle: "Menedżer dostępu",
    session: "Sesja",
    notLoggedIn: "Niezalogowany",
    loggedIn: "Zalogowano",
    logout: "Wyloguj",
    windowHelp: "Przeciągaj okna za kreskowany pasek tytułu",
    resetWindowLayout: "Ułóż okna",
    customer: "Klient",
    warehouse: "Magazyn",
    manager: "Manager",
    admin: "Administrator",
    email: "Email",
    password: "Hasło",
    login: "Zaloguj",
    createCustomerAccount: "Utwórz konto klienta",
    firstName: "Imię",
    lastName: "Nazwisko",
    register: "Zarejestruj i zaloguj",
    registrationComplete: "Utworzono konto klienta",
    invalidCredentials: "Email lub hasło są nieprawidłowe.",
    sessionExpired: "Sesja wygasła. Zaloguj się ponownie, aby kontynuować.",
    heroKicker: "Dyspozytornia OrderFlow",
    dashboardTitle: "Dyspozytornia zamówień",
    dashboardSubtitle: "Ekran operacyjny do pracy na przepływie: katalog, rezerwacja stanu, symulacja płatności, przekazanie do magazynu i raporty.",
    currentStage: "Aktualny etap",
    stageHint: "Interfejs podąża za faktycznym postępem demo.",
    systemStatusTitle: "Stan systemu",
    apiCardTitle: "Backend",
    productsCardTitle: "Katalog",
    cartCardTitle: "Koszyk",
    lastOrderCardTitle: "Ostatnie zamówienie",
    checkingApi: "Sprawdzam API...",
    apiReady: "API działa",
    apiDown: "API niedostępne",
    noOrderYet: "Brak zamówienia",
    stageMapTitle: "Jedno zamówienie, pięć konkretnych stanów",
    stageMapText: "Każdy krok odpowiada operacji w API, a aktywny etap zmienia się podczas przechodzenia demo.",
    stageCatalog: "Katalog",
    stageCatalogText: "Wybór produktów.",
    stageCart: "Koszyk",
    stageCartText: "Przygotowanie pozycji zamówienia.",
    stagePayment: "Płatność",
    stagePaymentText: "Rezerwacja stanu i potwierdzenie płatności.",
    stageWarehouse: "Magazyn",
    stageWarehouseText: "Kompletacja, wysyłka i zakończenie.",
    stageReports: "Raporty",
    stageReportsText: "Odczyt metryk operacyjnych.",
    catalogTitle: "Katalog produktów",
    catalogSubtitle: "Wyszukaj produkty, dodaj je do koszyka i utwórz zamówienie.",
    searchPlaceholder: "Szukaj po nazwie lub SKU",
    sortName: "Nazwa",
    sortCategory: "Kategoria",
    loadProducts: "Załaduj",
    noProducts: "Brak produktów pasujących do filtra.",
    add: "Dodaj",
    available: "Dostępne",
    outOfStock: "Brak stanu",
    edit: "Edytuj",
    deactivate: "Dezaktywuj",
    confirmDeactivate: "Dezaktywować ten produkt? Istniejące zamówienia pozostaną bez zmian.",
    cartTitle: "Koszyk i płatność",
    cartSummaryTitle: "Przygotowany koszyk",
    items: "szt.",
    emptyCart: "Koszyk jest pusty.",
    remove: "Usuń",
    createOrder: "Utwórz zamówienie",
    simulatePayment: "Symuluj płatność",
    orderCreated: "Zamówienie utworzone",
    paymentSucceeded: "Płatność potwierdzona",
    paymentNotAvailable: "Można opłacić tylko zamówienie oczekujące na płatność.",
    warehouseTitle: "Kolejka magazynu",
    warehouseSubtitle: "Zaloguj się jako pracownik magazynu, aby kompletować, wysyłać i kończyć zamówienia.",
    statusPaid: "Opłacone",
    statusProcessing: "W kompletacji",
    statusShipped: "Wysłane",
    loadQueue: "Załaduj kolejkę",
    queueEmpty: "Kolejka jest pusta.",
    process: "Rozpocznij kompletację",
    ship: "Wyślij",
    complete: "Zakończ",
    historyTitle: "Historia zamówień",
    historySubtitle: "Przeglądaj zamówienia i otwieraj dokładną oś statusów zapisaną przez backend.",
    loadHistory: "Załaduj historię",
    historyEmpty: "Historia zamówień nie została załadowana.",
    historyLoginRequired: "Zaloguj się, aby załadować historię zamówień.",
    historyNoOrders: "Brak zamówień dla tego konta.",
    viewTimeline: "Otwórz oś czasu",
    timeline: "Oś czasu",
    changedBy: "Użytkownik",
    reportsTitle: "Raporty operacyjne",
    reportsSubtitle: "Zaloguj się jako Manager lub Administrator, aby zobaczyć sprzedaż, statusy, top produkty i czas realizacji.",
    loadReports: "Załaduj raporty",
    reportsEmpty: "Raporty pojawią się tutaj po pobraniu danych z backendu.",
    sales: "Sprzedaż",
    orders: "Zamówienia",
    ordersByStatus: "Zamówienia według statusu",
    topProducts: "Najpopularniejsze produkty",
    fulfilmentTime: "Średni czas realizacji",
    adminToolsTitle: "Administracja katalogiem",
    productName: "Nazwa produktu",
    category: "Kategoria",
    price: "Cena",
    description: "Opis",
    initialStock: "Stan początkowy",
    createProduct: "Utwórz produkt",
    saveChanges: "Zapisz zmiany",
    cancelEdit: "Anuluj edycję",
    productCreated: "Utworzono produkt i stan magazynowy",
    productUpdated: "Zaktualizowano produkt",
    productDeactivated: "Dezaktywowano produkt",
    loadStock: "Załaduj stan",
    stockEmpty: "Wybierz magazyn, aby zarządzać jego stanem.",
    stockDelta: "Zmiana stanu",
    reserved: "zarezerwowane",
    apply: "Zastosuj",
    loadAudit: "Załaduj dziennik audytu",
    auditEmpty: "Tutaj pojawią się wpisy audytowe.",
    requiresLogin: "Najpierw się zaloguj.",
    requiresCustomer: "Do utworzenia zamówienia użyj konta klienta.",
    success: "Sukces",
    error: "Błąd",
    quantity: "Ilość",
    total: "Suma",
    status: "Status",
    pendingPayment: "Oczekuje na płatność",
    paid: "Opłacone",
    processing: "W kompletacji",
    shipped: "Wysłane",
    completed: "Zakończone",
    cancelled: "Anulowane",
    refunded: "Zwrócone",
    draft: "Szkic"
  }
};

const state = {
  language: localStorage.getItem("orderflow.language") || (navigator.language?.toLowerCase().startsWith("pl") ? "pl" : "en"),
  token: localStorage.getItem("orderflow.token") || "",
  email: localStorage.getItem("orderflow.email") || "",
  role: localStorage.getItem("orderflow.role") || "",
  products: [],
  warehouses: [],
  warehouseOrders: [],
  warehouseStock: [],
  cart: [],
  lastOrder: null,
  lastPayment: null,
  orderHistory: [],
  orderHistoryLoaded: false,
  selectedOrder: null,
  reports: null,
  auditEntries: [],
  apiOnline: null
};

const $ = (id) => document.getElementById(id);
const t = (key) => translations[state.language][key] || translations.en[key] || key;

function setText(id, value) {
  const node = $(id);
  if (node) node.textContent = value;
}

function statusLabel(status) {
  const keys = {
    Draft: "draft",
    PendingPayment: "pendingPayment",
    Paid: "paid",
    Processing: "processing",
    Shipped: "shipped",
    Completed: "completed",
    Cancelled: "cancelled",
    Refunded: "refunded"
  };
  return t(keys[status] || status);
}

function formatDate(value) {
  if (!value) return "—";
  return new Intl.DateTimeFormat(state.language === "pl" ? "pl-PL" : "en-GB", {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(new Date(value));
}

function cartItemsCount() {
  return state.cart.reduce((sum, item) => sum + item.quantity, 0);
}

function cartTotal() {
  return state.cart.reduce((sum, item) => sum + item.quantity * item.price, 0);
}

function currentStage() {
  if (state.reports) return "reports";
  if (["Paid", "Processing", "Shipped", "Completed"].includes(state.lastOrder?.status)) return "warehouse";
  if (state.lastOrder) return "payment";
  if (state.cart.length) return "cart";
  return "catalog";
}

function renderWorkbenchState() {
  const stage = currentStage();
  const stageKeys = {
    catalog: "stageCatalog",
    cart: "stageCart",
    payment: "stagePayment",
    warehouse: "stageWarehouse",
    reports: "stageReports"
  };

  setText("stageLabel", t(stageKeys[stage]));
  setText("productCount", state.products.length ? String(state.products.length) : "—");
  setText("cartItemCount", String(cartItemsCount()));
  setText("cartLineCount", String(cartItemsCount()));
  setText("cartTotalValue", `${cartTotal().toFixed(2)} PLN`);
  setText("lastOrderStatus", state.lastOrder ? statusLabel(state.lastOrder.status) : t("noOrderYet"));

  document.querySelectorAll("[data-stage]").forEach((node) => {
    node.classList.toggle("active", node.dataset.stage === stage);
  });
}

function renderRoleVisibility() {
  document.querySelectorAll("[data-roles]").forEach((node) => {
    const roles = node.dataset.roles.split(",");
    node.hidden = !state.token || !appCore.hasAnyRole(state.role, roles);
  });
  globalThis.OrderFlowWindowManager?.ensureActiveWindow();
}

function renderActionAvailability() {
  $("createOrderButton").disabled = !(state.token && state.role === "Customer" && state.cart.length);
  $("payButton").disabled = !appCore.canSimulatePayment(state.role, state.lastOrder);
  $("loadHistoryButton").disabled = !state.token;
}

function applyLanguage() {
  document.documentElement.lang = state.language;
  $("languageToggle").textContent = state.language === "en" ? "PL" : "EN";
  $("languageToggle").setAttribute("aria-label", state.language === "en" ? "Przełącz na polski" : "Switch to English");

  document.querySelectorAll("[data-i18n]").forEach((node) => {
    node.textContent = t(node.dataset.i18n);
  });
  document.querySelectorAll("[data-i18n-placeholder]").forEach((node) => {
    node.placeholder = t(node.dataset.i18nPlaceholder);
  });

  globalThis.OrderFlowWindowManager?.refreshLabels();

  renderAll();
}

function renderAll() {
  renderSession();
  renderApiStatus();
  renderProducts();
  renderCart();
  renderLastOrder();
  renderWarehouseOrders();
  renderOrderHistory();
  renderReports();
  renderWarehouseStock();
  renderAuditLog();
  renderWorkbenchState();
  renderActionAvailability();
}

function renderApiStatus() {
  setText("apiStatus", state.apiOnline === null ? t("checkingApi") : state.apiOnline ? t("apiReady") : t("apiDown"));
}

function renderSession() {
  setText("currentUser", state.token ? `${t("loggedIn")}: ${state.email} (${state.role})` : t("notLoggedIn"));
  $("logoutButton").hidden = !state.token;
  renderRoleVisibility();
  renderActionAvailability();
}

function notify(message, type = "success") {
  const node = document.createElement("div");
  node.className = `message ${type}`;
  node.textContent = message;
  $("messages").appendChild(node);
  setTimeout(() => node.remove(), 5200);
}

function reportError(error) {
  if (!error?.handled) notify(`${t("error")}: ${error?.message || error}`, "error");
}

async function runWithDisabledButton(buttonId, action) {
  await runWithDisabledElement($(buttonId), action);
}

async function runWithDisabledElement(button, action) {
  if (button?.disabled) return;
  if (button) {
    button.disabled = true;
    button.dataset.loading = "true";
  }

  try {
    await action();
  } finally {
    if (button) {
      button.disabled = false;
      delete button.dataset.loading;
    }
    renderActionAvailability();
  }
}

async function api(path, options = {}) {
  const { auth = true, ...fetchOptions } = options;
  const accessToken = auth ? state.token : "";
  const headers = {
    Accept: "application/json",
    ...(fetchOptions.body ? { "Content-Type": "application/json" } : {}),
    ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    ...fetchOptions.headers
  };
  const response = await fetch(`${API_BASE}${path}`, { ...fetchOptions, headers });
  const payload = parseJsonOrText(await response.text());

  if (!response.ok) {
    const detail = payload?.detail || payload?.title || payload || `${response.status} ${response.statusText}`;
    const error = new Error(detail);
    error.status = response.status;

    if (response.status === 401 && accessToken) {
      error.message = t("sessionExpired");
      error.handled = true;
      if (accessToken === state.token) {
        clearSession({ expired: true });
        notify(error.message, "error");
      }
    } else if (response.status === 401 && path === "/api/auth/login") {
      error.message = t("invalidCredentials");
    }

    throw error;
  }

  return payload;
}

function parseJsonOrText(text) {
  if (!text) return null;
  try {
    return JSON.parse(text);
  } catch {
    return text;
  }
}

async function checkApi() {
  try {
    await api("/health/live", { auth: false });
    state.apiOnline = true;
  } catch {
    state.apiOnline = false;
  }
  renderApiStatus();
}

function storeSession(payload) {
  state.token = payload.token;
  state.email = payload.email;
  state.role = payload.role;
  state.lastOrder = null;
  state.lastPayment = null;
  state.cart = [];
  state.orderHistory = [];
  state.orderHistoryLoaded = false;
  state.selectedOrder = null;
  state.warehouseOrders = [];
  state.warehouseStock = [];
  state.reports = null;
  state.auditEntries = [];
  $("warehouseStatus").value = "Paid";
  resetProductForm();
  localStorage.setItem("orderflow.token", state.token);
  localStorage.setItem("orderflow.email", state.email);
  localStorage.setItem("orderflow.role", state.role);
  renderAll();
  globalThis.OrderFlowWindowManager?.resetLayout();
}

function clearSession({ expired = false } = {}) {
  state.token = "";
  state.email = "";
  state.role = "";
  state.lastOrder = null;
  state.lastPayment = null;
  state.cart = [];
  state.orderHistory = [];
  state.orderHistoryLoaded = false;
  state.selectedOrder = null;
  state.warehouseOrders = [];
  state.warehouseStock = [];
  state.reports = null;
  state.auditEntries = [];
  localStorage.removeItem("orderflow.token");
  localStorage.removeItem("orderflow.email");
  localStorage.removeItem("orderflow.role");
  resetProductForm();
  renderAll();
  globalThis.OrderFlowWindowManager?.resetLayout();

  if (expired) {
    requestAnimationFrame(() => {
      globalThis.OrderFlowWindowManager?.activateWindowById("demo");
      $("demo").scrollIntoView({ behavior: "smooth", block: "start" });
      $("email").focus({ preventScroll: true });
    });
  }
}

async function restoreSession() {
  if (!state.token) return;
  try {
    const profile = await api("/api/users/me");
    state.email = profile.email;
    state.role = profile.role;
    localStorage.setItem("orderflow.email", state.email);
    localStorage.setItem("orderflow.role", state.role);
  } catch (error) {
    if (!error?.handled) clearSession();
  }
}

async function login(email = $("email").value) {
  try {
    const payload = await api("/api/auth/login", {
      auth: false,
      method: "POST",
      body: JSON.stringify({ email, password: $("password").value })
    });
    storeSession(payload);
    await loadRoleData();
    notify(`${t("loggedIn")}: ${payload.email}`);
  } catch (error) {
    reportError(error);
  }
}

async function registerCustomer() {
  try {
    const payload = await api("/api/auth/register", {
      auth: false,
      method: "POST",
      body: JSON.stringify({
        email: $("registerEmail").value,
        password: $("registerPassword").value,
        firstName: $("registerFirstName").value,
        lastName: $("registerLastName").value,
        phone: null
      })
    });
    storeSession(payload);
    $("email").value = payload.email;
    document.querySelector(".registration-panel").open = false;
    await loadRoleData();
    notify(`${t("registrationComplete")}: ${payload.email}`);
  } catch (error) {
    reportError(error);
  }
}

async function loadRoleData() {
  if (!state.token) return;

  const tasks = [loadOrderHistory()];
  if (appCore.hasAnyRole(state.role, ["WarehouseEmployee", "Administrator"])) tasks.push(loadWarehouseQueue());
  if (appCore.hasAnyRole(state.role, ["Manager", "Administrator"])) tasks.push(loadReports());

  if (state.role === "Administrator") {
    await loadWarehouses();
    tasks.push(loadWarehouseStock(), loadAuditLog());
  }

  await Promise.all(tasks);
}

async function loadProducts() {
  try {
    const search = encodeURIComponent($("search").value.trim());
    const sortBy = encodeURIComponent($("sortBy").value);
    const payload = await api(`/api/products?pageSize=100&search=${search}&sortBy=${sortBy}&sortDirection=asc`, { auth: false });
    state.products = payload.items || [];
    renderProducts();
  } catch (error) {
    reportError(error);
  }
}

function renderProducts() {
  const container = $("products");
  if (!state.products.length) {
    container.innerHTML = `<span class="muted">${escapeHtml(t("noProducts"))}</span>`;
    renderWorkbenchState();
    return;
  }

  container.innerHTML = state.products.map((product) => {
    const availableQuantity = Number(product.availableQuantity ?? 0);
    const isInStock = Boolean(product.isInStock) && availableQuantity > 0;
    const customerActions = state.role === "Customer" ? `
      <input min="1" max="${availableQuantity}" type="number" value="1" id="qty-${product.id}" aria-label="${escapeHtml(t("quantity"))}" ${isInStock ? "" : "disabled"} />
      <button type="button" data-add-product="${product.id}" ${isInStock ? "" : "disabled"}>${escapeHtml(isInStock ? t("add") : t("outOfStock"))}</button>
    ` : "";
    const adminActions = state.role === "Administrator" ? `
      <button type="button" data-edit-product="${product.id}">${escapeHtml(t("edit"))}</button>
      <button type="button" data-deactivate-product="${product.id}">${escapeHtml(t("deactivate"))}</button>
    ` : "";

    return `
      <article class="item">
        <div class="item-row">
          <div>
            <strong>${escapeHtml(product.name)}</strong>
            <small>${escapeHtml(product.sku)} · ${escapeHtml(product.category)} · ${escapeHtml(t("available"))}: ${availableQuantity}</small>
          </div>
          <span class="pill">${Number(product.price).toFixed(2)} PLN</span>
        </div>
        ${(customerActions || adminActions) ? `<div class="actions">${customerActions}${adminActions}</div>` : ""}
      </article>
    `;
  }).join("");
  renderWorkbenchState();
}

function addToCart(productId) {
  const product = state.products.find((item) => item.id === productId);
  if (!product) return;
  const availableQuantity = Number(product.availableQuantity ?? 0);
  const existing = state.cart.find((item) => item.productId === productId);
  const remainingQuantity = availableQuantity - (existing?.quantity || 0);
  if (remainingQuantity <= 0) return notify(t("outOfStock"), "error");

  const parsedQuantity = Number($(`qty-${productId}`)?.value);
  const requestedQuantity = Number.isFinite(parsedQuantity) ? Math.max(1, Math.trunc(parsedQuantity)) : 1;
  const quantity = Math.min(requestedQuantity, remainingQuantity);
  state.reports = null;

  if (existing) existing.quantity += quantity;
  else state.cart.push({ productId, quantity, name: product.name, price: product.price });
  renderCart();
}

function renderCart() {
  const container = $("cart");
  if (!state.cart.length) {
    container.classList.add("muted");
    container.textContent = t("emptyCart");
    renderWorkbenchState();
    renderActionAvailability();
    return;
  }

  container.classList.remove("muted");
  container.innerHTML = state.cart.map((item, index) => `
    <article class="item">
      <div class="item-row">
        <span>${escapeHtml(item.name)}</span>
        <span>${item.quantity} × ${Number(item.price).toFixed(2)} PLN</span>
      </div>
      <button type="button" data-remove-cart-index="${index}">${escapeHtml(t("remove"))}</button>
    </article>
  `).join("") + `<p class="pill">${escapeHtml(t("total"))}: ${cartTotal().toFixed(2)} PLN</p>`;
  renderWorkbenchState();
  renderActionAvailability();
}

function removeFromCart(index) {
  if (index < 0 || index >= state.cart.length) return;
  state.cart.splice(index, 1);
  renderCart();
}

async function createOrder() {
  if (!state.token) return notify(t("requiresLogin"), "error");
  if (state.role !== "Customer") return notify(t("requiresCustomer"), "error");
  if (!state.cart.length) return notify(t("emptyCart"), "error");

  try {
    state.reports = null;
    state.lastOrder = await api("/api/orders", {
      method: "POST",
      body: JSON.stringify({ items: state.cart.map(({ productId, quantity }) => ({ productId, quantity })) })
    });
    state.lastPayment = null;
    state.cart = [];
    renderCart();
    renderLastOrder();
    await Promise.all([loadProducts(), loadOrderHistory()]);
    notify(`${t("orderCreated")}: ${state.lastOrder.id}`);
  } catch (error) {
    await loadProducts();
    reportError(error);
  }
}

async function simulatePayment() {
  if (!appCore.canSimulatePayment(state.role, state.lastOrder)) return notify(t("paymentNotAvailable"), "error");
  try {
    state.reports = null;
    const payment = await api(`/api/orders/${state.lastOrder.id}/payments`, {
      method: "POST",
      body: JSON.stringify({ providerReference: createProviderReference() })
    });
    state.lastPayment = await api(`/api/payments/${payment.id}/succeed`, { method: "POST" });
    state.lastOrder = await api(`/api/orders/${state.lastOrder.id}`);
    renderLastOrder();
    await loadOrderHistory();
    notify(t("paymentSucceeded"));
  } catch (error) {
    reportError(error);
  }
}

function createProviderReference() {
  const id = globalThis.crypto?.randomUUID?.() || `${Date.now()}-${Math.random().toString(16).slice(2)}`;
  return `ui-${id.slice(0, 24)}`;
}

function renderLastOrder() {
  const container = $("lastOrder");
  if (!state.lastOrder) {
    container.innerHTML = "";
    renderWorkbenchState();
    renderActionAvailability();
    return;
  }
  container.innerHTML = `
    <article class="item">
      <strong>${escapeHtml(t("orderCreated"))}: ${escapeHtml(state.lastOrder.id)}</strong>
      <span>${escapeHtml(t("status"))}: ${escapeHtml(statusLabel(state.lastOrder.status))}</span>
      <span>${escapeHtml(t("total"))}: ${Number(state.lastOrder.totalAmount).toFixed(2)} PLN</span>
    </article>`;
  renderWorkbenchState();
  renderActionAvailability();
}

async function loadWarehouseQueue() {
  if (!state.token || !appCore.hasAnyRole(state.role, ["WarehouseEmployee", "Administrator"])) return;
  try {
    const status = $("warehouseStatus").value;
    const orders = await api(`/api/orders?status=${encodeURIComponent(status)}`);
    state.warehouseOrders = Array.isArray(orders) ? orders : [];
    renderWarehouseOrders();
  } catch (error) {
    reportError(error);
  }
}

function renderWarehouseOrders() {
  const container = $("warehouseOrders");
  if (!state.warehouseOrders.length) {
    container.classList.add("muted");
    container.textContent = t("queueEmpty");
    return;
  }
  container.classList.remove("muted");
  container.innerHTML = state.warehouseOrders.map((order) => `
    <article class="item">
      <div class="item-row">
        <div><strong>${escapeHtml(order.id)}</strong><small>${escapeHtml(t("status"))}: ${escapeHtml(statusLabel(order.status))}</small></div>
        <span class="pill">${Number(order.totalAmount).toFixed(2)} PLN</span>
      </div>
      <div class="actions">${warehouseActionButton(order)}</div>
    </article>`).join("");
}

function warehouseActionButton(order) {
  if (order.status === "Paid") return `<button type="button" data-order-id="${order.id}" data-order-action="processing">${escapeHtml(t("process"))}</button>`;
  if (order.status === "Processing") return `<button type="button" data-order-id="${order.id}" data-order-action="ship">${escapeHtml(t("ship"))}</button>`;
  if (order.status === "Shipped") return `<button type="button" data-order-id="${order.id}" data-order-action="complete">${escapeHtml(t("complete"))}</button>`;
  return "";
}

async function transitionOrder(orderId, action) {
  try {
    await api(`/api/orders/${orderId}/${action}`, { method: "POST" });
    if (state.lastOrder?.id === orderId) state.lastOrder = await api(`/api/orders/${orderId}`);
    await Promise.all([loadWarehouseQueue(), loadOrderHistory()]);
    renderLastOrder();
    notify(t("success"));
  } catch (error) {
    reportError(error);
  }
}

async function loadOrderHistory() {
  if (!state.token) {
    state.orderHistory = [];
    state.orderHistoryLoaded = false;
    state.selectedOrder = null;
    renderOrderHistory();
    return;
  }

  try {
    const orders = await api("/api/orders");
    state.orderHistory = Array.isArray(orders) ? orders : [];
    state.orderHistoryLoaded = true;

    const reconciliation = appCore.reconcileOrderReferences({
      role: state.role,
      lastOrder: state.lastOrder,
      selectedOrder: state.selectedOrder,
      orders: state.orderHistory
    });
    state.lastOrder = reconciliation.lastOrder;
    state.selectedOrder = reconciliation.selectedOrder;

    if (reconciliation.selectedOrderExists) {
      try {
        state.selectedOrder = await api(`/api/orders/${reconciliation.selectedOrder.id}`);
      } catch (error) {
        state.selectedOrder = null;
        if (!error.handled) reportError(error);
      }
    }

    renderOrderHistory();
    renderLastOrder();
  } catch (error) {
    reportError(error);
  }
}

async function openOrderTimeline(orderId) {
  if (!state.token) return notify(t("requiresLogin"), "error");
  try {
    state.selectedOrder = await api(`/api/orders/${orderId}`);
    renderOrderHistory();
  } catch (error) {
    reportError(error);
  }
}

function renderOrderHistory() {
  const container = $("orderHistory");
  if (!state.token) {
    container.classList.add("muted");
    container.textContent = t("historyLoginRequired");
    return;
  }
  if (!state.orderHistoryLoaded) {
    container.classList.add("muted");
    container.textContent = t("historyEmpty");
    return;
  }
  if (!state.orderHistory.length) {
    container.classList.add("muted");
    container.textContent = t("historyNoOrders");
    return;
  }

  container.classList.remove("muted");
  const orders = state.orderHistory.map((order) => `
    <article class="item">
      <div class="item-row">
        <div><strong>${escapeHtml(order.id)}</strong><small>${escapeHtml(formatDate(order.createdAtUtc))}</small></div>
        <span class="pill">${escapeHtml(statusLabel(order.status))}</span>
      </div>
      <div class="item-row">
        <span>${escapeHtml(t("total"))}: ${Number(order.totalAmount).toFixed(2)} PLN</span>
        <button type="button" data-view-order="${order.id}">${escapeHtml(t("viewTimeline"))}</button>
      </div>
    </article>`).join("");

  const timeline = state.selectedOrder ? `
    <article class="timeline-panel">
      <strong>${escapeHtml(t("timeline"))}: ${escapeHtml(state.selectedOrder.id)}</strong>
      <ol class="timeline-list">
        ${(state.selectedOrder.history || []).map((entry) => `
          <li>
            <span>${escapeHtml(statusLabel(entry.newStatus))}</span>
            <small>${escapeHtml(formatDate(entry.changedAtUtc))}${entry.changedByUserId ? ` · ${escapeHtml(t("changedBy"))}: ${escapeHtml(entry.changedByUserId.slice(0, 8))}` : ""}</small>
          </li>`).join("")}
      </ol>
    </article>` : "";
  container.innerHTML = orders + timeline;
}

async function loadReports() {
  if (!state.token || !appCore.hasAnyRole(state.role, ["Manager", "Administrator"])) return;
  try {
    const [sales, statuses, topProducts, fulfilment] = await Promise.all([
      api("/api/reports/sales"),
      api("/api/reports/orders-by-status"),
      api("/api/reports/top-products"),
      api("/api/reports/average-fulfilment-time")
    ]);
    state.reports = { sales, statuses, topProducts, fulfilment };
    renderReports();
    renderWorkbenchState();
  } catch (error) {
    reportError(error);
  }
}

function renderReports() {
  const container = $("reports");
  if (!state.reports) {
    container.classList.add("muted");
    container.textContent = t("reportsEmpty");
    return;
  }
  const { sales, statuses, topProducts, fulfilment } = state.reports;
  container.classList.remove("muted");
  container.innerHTML = `
    <article class="item"><strong>${escapeHtml(t("sales"))}</strong><span>${escapeHtml(t("total"))}: ${Number(sales.totalSales).toFixed(2)} PLN</span><span>${escapeHtml(t("orders"))}: ${sales.orderCount}</span></article>
    <article class="item"><strong>${escapeHtml(t("ordersByStatus"))}</strong>${statuses.map((row) => `<span>${escapeHtml(statusLabel(row.status))}: ${row.count}</span>`).join("")}</article>
    <article class="item"><strong>${escapeHtml(t("topProducts"))}</strong>${topProducts.map((row) => `<span>${escapeHtml(row.name || row.productId)}: ${row.quantity}</span>`).join("")}</article>
    <article class="item"><strong>${escapeHtml(t("fulfilmentTime"))}</strong><span>${escapeHtml(t("orders"))}: ${fulfilment.orderCount}</span><span>${Number(fulfilment.averageMinutes).toFixed(2)} min</span></article>`;
}

async function loadWarehouses() {
  if (!state.token || !appCore.hasAnyRole(state.role, ["WarehouseEmployee", "Administrator"])) return;
  try {
    state.warehouses = await api("/api/warehouses");
    renderWarehouseOptions();
  } catch (error) {
    reportError(error);
  }
}

function renderWarehouseOptions() {
  const options = state.warehouses.map((warehouse) => `<option value="${warehouse.id}">${escapeHtml(warehouse.name)}</option>`).join("");
  $("productWarehouse").innerHTML = options;
  $("stockWarehouse").innerHTML = options;
}

function startProductEdit(productId) {
  const product = state.products.find((item) => item.id === productId);
  if (!product) return;
  $("productId").value = product.id;
  $("productSku").value = product.sku;
  $("productSku").disabled = true;
  $("productName").value = product.name;
  $("productCategory").value = product.category;
  $("productPrice").value = product.price;
  $("productDescription").value = product.description || "";
  $("productForm").classList.add("editing");
  $("saveProductButton").textContent = t("saveChanges");
  $("cancelProductEditButton").hidden = false;
  $("adminPanel").scrollIntoView({ behavior: "smooth", block: "start" });
}

function resetProductForm() {
  $("productForm")?.reset();
  if (!$("productForm")) return;
  $("productId").value = "";
  $("productSku").disabled = false;
  $("productInitialStock").value = "0";
  $("productForm").classList.remove("editing");
  $("saveProductButton").textContent = t("createProduct");
  $("cancelProductEditButton").hidden = true;
}

async function saveProduct() {
  const productId = $("productId").value;
  const body = {
    name: $("productName").value,
    description: $("productDescription").value || null,
    category: $("productCategory").value,
    price: Number($("productPrice").value)
  };

  try {
    if (productId) {
      await api(`/api/products/${productId}`, { method: "PUT", body: JSON.stringify(body) });
      notify(t("productUpdated"));
    } else {
      await api("/api/products", {
        method: "POST",
        body: JSON.stringify({
          sku: $("productSku").value,
          ...body,
          warehouseId: $("productWarehouse").value,
          initialQuantity: Number($("productInitialStock").value),
          lowStockThreshold: 5
        })
      });
      notify(t("productCreated"));
    }
    resetProductForm();
    await loadProducts();
  } catch (error) {
    reportError(error);
  }
}

async function deactivateProduct(productId) {
  if (!window.confirm(t("confirmDeactivate"))) return;
  try {
    await api(`/api/products/${productId}`, { method: "DELETE" });
    if ($("productId").value === productId) resetProductForm();
    await loadProducts();
    notify(t("productDeactivated"));
  } catch (error) {
    reportError(error);
  }
}

async function loadWarehouseStock() {
  if (!state.token || state.role !== "Administrator") return;
  try {
    const warehouseId = $("stockWarehouse").value;
    state.warehouseStock = warehouseId ? await api(`/api/warehouses/${warehouseId}/stock`) : [];
    renderWarehouseStock();
  } catch (error) {
    reportError(error);
  }
}

function renderWarehouseStock() {
  const container = $("adminStock");
  if (!state.warehouseStock.length) {
    container.classList.add("muted");
    container.textContent = t("stockEmpty");
    return;
  }
  container.classList.remove("muted");
  container.innerHTML = state.warehouseStock.map((stock) => `
    <article class="item">
      <div class="item-row"><div><strong>${escapeHtml(stock.productName)}</strong><small>${escapeHtml(stock.sku)} · ${escapeHtml(t("available"))}: ${stock.availableQuantity}</small></div><span class="pill">${stock.reservedQuantity} ${escapeHtml(t("reserved"))}</span></div>
      <div class="actions"><input id="stock-delta-${stock.id}" type="number" value="1" aria-label="${escapeHtml(t("stockDelta"))}" /><button type="button" data-adjust-stock="${stock.id}">${escapeHtml(t("apply"))}</button></div>
    </article>`).join("");
}

async function adjustStock(stockItemId) {
  const delta = Number($(`stock-delta-${stockItemId}`)?.value);
  if (!Number.isInteger(delta) || delta === 0) return;
  try {
    await api(`/api/stock-items/${stockItemId}`, { method: "PATCH", body: JSON.stringify({ availableDelta: delta }) });
    await Promise.all([loadWarehouseStock(), loadProducts()]);
    notify(t("success"));
  } catch (error) {
    reportError(error);
  }
}

async function loadAuditLog() {
  if (!state.token || state.role !== "Administrator") return;
  try {
    const payload = await api("/api/audit-logs?pageSize=20");
    state.auditEntries = payload.items || [];
    renderAuditLog();
  } catch (error) {
    reportError(error);
  }
}

function renderAuditLog() {
  const container = $("auditLog");
  if (!state.auditEntries.length) {
    container.classList.add("muted");
    container.textContent = t("auditEmpty");
    return;
  }
  container.classList.remove("muted");
  container.innerHTML = state.auditEntries.map((entry) => `
    <article class="audit-row"><strong>${escapeHtml(entry.action)}</strong><span>${escapeHtml(entry.entityType)} · ${escapeHtml(entry.entityId.slice(0, 8))}</span><small>${escapeHtml(entry.userEmail || "system")} · ${escapeHtml(formatDate(entry.timestampUtc))}</small></article>`).join("");
}

function escapeHtml(value) {
  return String(value)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}

$("languageToggle").addEventListener("click", () => {
  state.language = state.language === "en" ? "pl" : "en";
  localStorage.setItem("orderflow.language", state.language);
  applyLanguage();
});
$("logoutButton").addEventListener("click", () => clearSession());

document.querySelectorAll("[data-demo]").forEach((button) => {
  button.addEventListener("click", () => {
    $("email").value = button.dataset.demo;
    $("password").value = "Pass123!";
    runWithDisabledElement(button, () => login(button.dataset.demo));
  });
});

$("products").addEventListener("click", (event) => {
  const addButton = event.target.closest("[data-add-product]");
  const editButton = event.target.closest("[data-edit-product]");
  const deactivateButton = event.target.closest("[data-deactivate-product]");
  if (addButton) addToCart(addButton.dataset.addProduct);
  else if (editButton) startProductEdit(editButton.dataset.editProduct);
  else if (deactivateButton) runWithDisabledElement(deactivateButton, () => deactivateProduct(deactivateButton.dataset.deactivateProduct));
});

$("cart").addEventListener("click", (event) => {
  const button = event.target.closest("[data-remove-cart-index]");
  if (button) removeFromCart(Number(button.dataset.removeCartIndex));
});

$("warehouseOrders").addEventListener("click", (event) => {
  const button = event.target.closest("[data-order-id][data-order-action]");
  if (button) runWithDisabledElement(button, () => transitionOrder(button.dataset.orderId, button.dataset.orderAction));
});

$("orderHistory").addEventListener("click", (event) => {
  const button = event.target.closest("[data-view-order]");
  if (button) runWithDisabledElement(button, () => openOrderTimeline(button.dataset.viewOrder));
});

$("adminStock").addEventListener("click", (event) => {
  const button = event.target.closest("[data-adjust-stock]");
  if (button) runWithDisabledElement(button, () => adjustStock(button.dataset.adjustStock));
});

$("productForm").addEventListener("submit", (event) => {
  event.preventDefault();
  runWithDisabledButton("saveProductButton", saveProduct);
});

$("loginButton").addEventListener("click", () => runWithDisabledButton("loginButton", () => login()));
$("registerButton").addEventListener("click", () => runWithDisabledButton("registerButton", registerCustomer));
$("loadProductsButton").addEventListener("click", () => runWithDisabledButton("loadProductsButton", loadProducts));
$("createOrderButton").addEventListener("click", () => runWithDisabledButton("createOrderButton", createOrder));
$("payButton").addEventListener("click", () => runWithDisabledButton("payButton", simulatePayment));
$("loadWarehouseButton").addEventListener("click", () => runWithDisabledButton("loadWarehouseButton", loadWarehouseQueue));
$("loadHistoryButton").addEventListener("click", () => runWithDisabledButton("loadHistoryButton", loadOrderHistory));
$("loadReportsButton").addEventListener("click", () => runWithDisabledButton("loadReportsButton", loadReports));
$("cancelProductEditButton").addEventListener("click", resetProductForm);
$("loadStockButton").addEventListener("click", () => runWithDisabledButton("loadStockButton", loadWarehouseStock));
$("loadAuditButton").addEventListener("click", () => runWithDisabledButton("loadAuditButton", loadAuditLog));
$("search").addEventListener("keydown", (event) => {
  if (event.key === "Enter") runWithDisabledButton("loadProductsButton", loadProducts);
});
$("password").addEventListener("keydown", (event) => {
  if (event.key === "Enter") runWithDisabledButton("loginButton", () => login());
});

async function initialize() {
  applyLanguage();
  await checkApi();
  if (!state.apiOnline) return;
  await restoreSession();
  renderAll();
  await loadProducts();
  await loadRoleData();
}

initialize();
