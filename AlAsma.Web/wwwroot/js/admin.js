// ══════════════════════════════════════════════════════
//  ADMIN DASHBOARD JS  —  /Admin/Dashboard/...
// ══════════════════════════════════════════════════════

const token =
  document.querySelector('input[name="__RequestVerificationToken"]')?.value ??
  "";

// ─── Pagination state ──────────────────────────────────
const PAGE_SIZE = 15;
let currentPage = 1;
let allSalesData = [];

// ─── حساب المجموع في الـ UI (للعرض فقط) ───────────────
["priceTag", "basic", "count"].forEach((id) =>
  document.getElementById(id)?.addEventListener("input", updateTotal),
);

function updateTotal() {
  const p = parseFloat(document.getElementById("priceTag").value) || 0;
  const b = parseFloat(document.getElementById("basic").value) || 0;
  const c = parseInt(document.getElementById("count").value) || 1;
  const el = document.getElementById("total");
  if (el) el.textContent = `${((p + b) * c).toFixed(2)} ج.م`;
}

// ─── حفظ بيع جديد ─────────────────────────────────────
document.getElementById("addSaleBtn")?.addEventListener("click", async () => {
  const dto = {
    bookTitle: document.getElementById("booktitle").value.trim(),
    authorCode: document.getElementById("authorCode").value.trim(),
    salePrice: parseFloat(document.getElementById("priceTag").value) || 0,
    basicExpenses: parseFloat(document.getElementById("basic").value) || 0,
    quantity: parseInt(document.getElementById("count").value) || 1,
    storeLocation: document.getElementById("storeLocation").value.trim(),
  };

  if (!dto.bookTitle || !dto.authorCode) {
    showAlert("يرجى تعبئة اسم الكتاب وكود الكاتب", "error");
    return;
  }

  const res = await post("/Admin/Dashboard/CreateSale", dto);
  if (res.ok) {
    showAlert("تم حفظ عملية البيع ✅", "success");
    clearForm();
    await refreshTable();
  } else {
    const err = await res.json();
    showAlert(err.message || "حدث خطأ", "error");
  }
});

// ─── البحث ────────────────────────────────────────────
let searchMode = "title";

document.getElementById("searchByTitle")?.addEventListener("click", () => {
  searchMode = "title";
  toggleSearchBtn("searchByTitle");
  doSearch();
});
document.getElementById("searchByCode")?.addEventListener("click", () => {
  searchMode = "code";
  toggleSearchBtn("searchByCode");
  doSearch();
});
document
  .getElementById("search")
  ?.addEventListener("input", debounce(doSearch, 400));

async function doSearch() {
  const term = document.getElementById("search").value.trim();
  const res = await fetch(
    `/Admin/Dashboard/Search?term=${encodeURIComponent(term)}&by=${searchMode}`,
  );
  if (res.ok) {
    allSalesData = await res.json();
    currentPage = 1;
    renderPage(currentPage);
    updateStats(allSalesData);
  }
}

function toggleSearchBtn(activeId) {
  ["searchByTitle", "searchByCode"].forEach((id) =>
    document
      .getElementById(id)
      ?.classList.toggle("active-search", id === activeId),
  );
}

// ─── تصدير Word ───────────────────────────────────────
document.getElementById("exportWord")?.addEventListener("click", () => {
  window.location.href = "/Admin/Dashboard/ExportWord";
});

// ─── Edit Modal ───────────────────────────────────────
function openEditModal(id) {
  const row = document.querySelector(`tr[data-id="${id}"]`);
  if (!row) return;
  const cells = row.querySelectorAll("td");

  document.getElementById("editId").value = id;
  document.getElementById("editBookTitle").value = cells[0].textContent.trim();
  document.getElementById("editAuthorCode").value = cells[2].textContent.trim(); // cells[2] = authorCode
  document.getElementById("editPriceTag").value = cells[3].textContent.trim();
  document.getElementById("editBasic").value = cells[4].textContent.trim();
  document.getElementById("editCount").value = cells[6].textContent.trim();
  document.getElementById("editStoreLocation").value =
    cells[7].textContent.trim();

  document.getElementById("editModal").style.display = "flex";
}

function closeEditModal() {
  document.getElementById("editModal").style.display = "none";
}

document.getElementById("saveEditBtn")?.addEventListener("click", async () => {
  const dto = {
    id: parseInt(document.getElementById("editId").value),
    bookTitle: document.getElementById("editBookTitle").value.trim(),
    authorCode: document.getElementById("editAuthorCode").value.trim(),
    salePrice: parseFloat(document.getElementById("editPriceTag").value) || 0,
    basicExpenses: parseFloat(document.getElementById("editBasic").value) || 0,
    quantity: parseInt(document.getElementById("editCount").value) || 1,
    storeLocation: document.getElementById("editStoreLocation").value.trim(),
  };

  if (!dto.authorCode) {
    showAlert("كود الكاتب مطلوب", "error");
    return;
  }

  const res = await post("/Admin/Dashboard/UpdateSale", dto);
  if (res.ok) {
    showAlert("تم التعديل ✅", "success");
    closeEditModal();
    await refreshTable();
  } else {
    const err = await res.json();
    showAlert(err.message || "حدث خطأ", "error");
  }
});

// ─── حذف ──────────────────────────────────────────────
async function deleteSale(id) {
  if (!confirm("هل أنت متأكد من حذف هذه العملية؟")) return;

  const res = await fetch(`/Admin/Dashboard/DeleteSale/${id}`, {
    method: "POST",
    headers: { RequestVerificationToken: token },
  });

  if (res.ok) {
    showAlert("تم الحذف", "success");
    await refreshTable();
  } else {
    showAlert("حدث خطأ أثناء الحذف", "error");
  }
}

// ─── Refresh & Render ──────────────────────────────────
async function refreshTable() {
  const term = document.getElementById("search")?.value.trim() ?? "";
  const res = await fetch(
    `/Admin/Dashboard/Search?term=${encodeURIComponent(term)}&by=${searchMode}`,
  );
  if (res.ok) {
    allSalesData = await res.json();
    renderPage(
      currentPage > Math.ceil(allSalesData.length / PAGE_SIZE)
        ? 1
        : currentPage,
    );
    updateStats(allSalesData);
  }
}

function renderPage(page) {
  currentPage = page;
  const start = (page - 1) * PAGE_SIZE;
  const slice = allSalesData.slice(start, start + PAGE_SIZE);
  renderTable(slice);
  renderPagination("salesPagination", allSalesData.length, page, renderPage);
}

function renderTable(sales) {
  const tbody = document.getElementById("salesTableBody");
  if (!tbody) return;

  const getAvatarColor = (title) => {
      const colors = ['bg-pink', 'bg-blue', 'bg-yellow', 'bg-green', 'bg-purple'];
      return colors[(title.charCodeAt(0) || 0) % colors.length];
  };

  tbody.innerHTML = sales
    .map(
      (s) => `
        <tr data-id="${s.id}">
            <td>
                <div class="book-name-cell">
                    <div class="book-avatar ${getAvatarColor(s.bookTitle)}">${s.bookTitle.charAt(0)}</div>
                    <span class="book-title-text">${s.bookTitle}</span>
                </div>
            </td>
            <td><span class="text-secondary">${s.authorName}</span></td>
            <td><span class="badge-pill filter-badge">${s.authorCode}</span></td>
            <td class="font-semibold">${s.salePrice.toFixed(2)}</td>
            <td class="hidden-mob text-secondary">${s.basicExpenses.toFixed(2)}</td>
            <td class="total-col font-bold text-dark">${s.totalAmount.toFixed(2)}</td>
            <td>${s.quantity}</td>
            <td><span class="text-secondary">${s.storeLocation}</span></td>
            <td class="hidden-mob text-secondary date-cell">${s.saleDate}</td>
            <td>
                <div class="action-cell">
                    <button class="icon-btn btn-edit" title="تعديل" onclick="openEditModal(${s.id})"><i class="fa-solid fa-pen"></i></button>
                    <button class="icon-btn btn-delete" title="حذف" onclick="deleteSale(${s.id})"><i class="fa-solid fa-trash"></i></button>
                </div>
            </td>
        </tr>`,
    )
    .join("");
}

// ─── Stats Cards ───────────────────────────────────────
function updateStats(sales) {
  const count = sales.length;
  const total = sales.reduce((acc, s) => acc + s.totalAmount, 0);
  const books = new Set(sales.map((s) => s.bookTitle)).size;

  const el = (id) => document.getElementById(id);
  if (el("statCount")) el("statCount").textContent = count;
  if (el("statTotal")) el("statTotal").textContent = total.toFixed(2) + " ج.م";
  if (el("statBooks")) el("statBooks").textContent = books;
}

// ─── Pagination Builder ────────────────────────────────
function renderPagination(containerId, total, current, onPage) {
  const container = document.getElementById(containerId);
  if (!container) return;
  const pages = Math.ceil(total / PAGE_SIZE);
  if (pages <= 1) {
    container.innerHTML = "";
    return;
  }

  let html = `<button class="pg-btn" ${current === 1 ? "disabled" : ""} onclick="${onPage.name}(${current - 1})">
                    <i class="fa-solid fa-chevron-right"></i></button>`;

  for (let i = 1; i <= pages; i++) {
    if (i === 1 || i === pages || Math.abs(i - current) <= 1) {
      html += `<button class="pg-btn ${i === current ? "pg-active" : ""}" onclick="${onPage.name}(${i})">${i}</button>`;
    } else if (Math.abs(i - current) === 2) {
      html += `<span class="pg-dots">…</span>`;
    }
  }

  html += `<button class="pg-btn" ${current === pages ? "disabled" : ""} onclick="${onPage.name}(${current + 1})">
                 <i class="fa-solid fa-chevron-left"></i></button>`;
  html += `<span class="pg-info">${(current - 1) * PAGE_SIZE + 1}–${Math.min(current * PAGE_SIZE, total)} من ${total}</span>`;

  container.innerHTML = html;
}

// ─── Helpers ──────────────────────────────────────────
function post(url, body) {
  return fetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      RequestVerificationToken: token,
    },
    body: JSON.stringify(body),
  });
}

function clearForm() {
  [
    "booktitle",
    "authorCode",
    "priceTag",
    "basic",
    "count",
    "storeLocation",
  ].forEach((id) => {
    const el = document.getElementById(id);
    if (el) el.value = "";
  });
  const t = document.getElementById("total");
  if (t) t.textContent = "";
}

function showAlert(msg, type) {
  const d = document.createElement("div");
  d.className = `alert alert-${type}`;
  d.textContent = msg;
  document.body.appendChild(d);
  setTimeout(() => d.remove(), 3000);
}

function debounce(fn, ms) {
  let t;
  return (...a) => {
    clearTimeout(t);
    t = setTimeout(() => fn(...a), ms);
  };
}

window.onclick = (e) => {
  if (e.target.id === "editModal") closeEditModal();
};

// ─── Init ──────────────────────────────────────────────
(async () => {
  const res = await fetch("/Admin/Dashboard/Search?term=");
  if (res.ok) {
    allSalesData = await res.json();
    renderPage(1);
    updateStats(allSalesData);
  }
})();
