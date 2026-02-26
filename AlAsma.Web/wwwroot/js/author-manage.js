// ══════════════════════════════════════════════════════
//  AUTHOR MANAGE JS
//  الـ Routes: /Admin/Authors/...
// ══════════════════════════════════════════════════════

const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';

let editMode = false;
let editId = null;
let searchMode = 'name';
let allAuthors = [];

// ─── Pagination ───────────────────────────────────────
const A_PAGE_SIZE = 15;
let authorPage = 1;

// ─── وضع البحث ────────────────────────────────────────
function setSearchMode(mode) {
    searchMode = mode;
    document.getElementById('btnName')?.classList.toggle('active-search', mode === 'name');
    document.getElementById('btnCode')?.classList.toggle('active-search', mode === 'code');
    instantSearch();
}

function instantSearch() {
    const val = document.getElementById('searchInput').value.toLowerCase();
    const filtered = allAuthors.filter(a =>
        searchMode === 'code'
            ? a.code.toLowerCase().startsWith(val)
            : a.name.toLowerCase().startsWith(val)
    );
    authorPage = 1;
    renderPage(filtered);
}

// ─── حفظ / تعديل مؤلف ────────────────────────────────
async function saveAuthor() {
    const dto = {
        name: document.getElementById('authorName').value.trim(),
        code: document.getElementById('contractId').value.trim(),
        password: document.getElementById('contractPass').value,
        contractStart: document.getElementById('startDate').value || null,
        contractEnd: document.getElementById('endDate').value || null,
        basicFees: parseFloat(document.getElementById('basicFees').value) || 0
    };

    if (!dto.name || !dto.code) { showAlert('الاسم والكود مطلوبان', 'error'); return; }

    let url, body;
    if (editMode) {
        url = '/Admin/Authors/Update';
        body = { id: editId, name: dto.name, code: dto.code, newPassword: dto.password || null, contractStart: dto.contractStart, contractEnd: dto.contractEnd, basicFees: dto.basicFees };
    } else {
        if (!dto.password) { showAlert('كلمة المرور مطلوبة', 'error'); return; }
        url = '/Admin/Authors/Create';
        body = dto;
    }

    const res = await post(url, body);
    if (res.ok) {
        showAlert(editMode ? 'تم التعديل ✅' : 'تم الإضافة ✅', 'success');
        clearInputs();
        resetMode();
        await loadAuthors();
    } else {
        const err = await res.json();
        showAlert(err.message || 'حدث خطأ', 'error');
    }
}

// ─── تفاصيل المؤلف ────────────────────────────────────
function showAuthorDetails(id) {
    const a = allAuthors.find(x => x.id === id);
    if (!a) return;

    const cls = a.contractStatus === 'نشط' ? 'active' : 'expired';
    document.getElementById('modalDetails').innerHTML = `
        <div style="text-align:right;line-height:2.2;">
            <p><b>اسم المؤلف:</b> ${a.name}</p>
            <p><b>كود العقد:</b> ${a.code}</p>
            <p><b>تاريخ الإضافة:</b> <span style="color:var(--primary)">${a.addedDate}</span></p>
            <hr>
            <p><b>مصروفات أساسية:</b> ${a.basicFees.toFixed(2)} ج.م</p>
            <p><b>بداية العقد:</b> ${a.contractStart ? new Date(a.contractStart).toLocaleDateString('ar-EG') : '---'}</p>
            <p><b>نهاية العقد:</b> ${a.contractEnd ? new Date(a.contractEnd).toLocaleDateString('ar-EG') : '---'}</p>
            <p><b>حالة العقد:</b> <span class="status-badge ${cls}">${a.contractStatus}</span></p>
            <p><b>عدد المبيعات:</b> ${a.salesCount}</p>
            <hr>
            <div style="display:flex;gap:8px;margin-top:10px;">
                <button onclick="prepareEdit(${a.id})" style="flex:1;background:var(--accent);border:none;padding:10px;border-radius:8px;cursor:pointer;">
                    <i class="fa-solid fa-pen"></i> تعديل
                </button>
                <button onclick="deleteAuthor(${a.id})" style="flex:1;background:var(--danger);color:white;border:none;padding:10px;border-radius:8px;cursor:pointer;">
                    <i class="fa-solid fa-trash"></i> حذف
                </button>
            </div>
        </div>`;
    document.getElementById('infoModal').style.display = 'block';
}

function prepareEdit(id) {
    const a = allAuthors.find(x => x.id === id);
    if (!a) return;

    document.getElementById('authorName').value = a.name;
    document.getElementById('contractId').value = a.code;
    document.getElementById('contractPass').value = '';
    document.getElementById('startDate').value = a.contractStart?.split('T')[0] ?? '';
    document.getElementById('endDate').value = a.contractEnd?.split('T')[0] ?? '';
    document.getElementById('basicFees').value = a.basicFees;

    editMode = true; editId = id;
    document.getElementById('saveBtn').innerHTML = '<i class="fa-solid fa-pen"></i> تحديث الآن';
    closeModal();
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

async function deleteAuthor(id) {
    if (!confirm('هل أنت متأكد من الحذف؟')) return;

    const res = await fetch(`/Admin/Authors/Delete/${id}`, {
        method: 'POST',
        headers: { 'RequestVerificationToken': token }
    });

    if (res.ok) {
        showAlert('تم الحذف', 'success');
        closeModal();
        await loadAuthors();
    } else {
        const err = await res.json();
        showAlert(err.message || 'لا يمكن الحذف', 'error');
    }
}

// ─── تحميل البيانات ───────────────────────────────────
async function loadAuthors() {
    const res = await fetch('/Admin/Authors/Search?term=');
    if (res.ok) {
        allAuthors = await res.json();
        authorPage = 1;
        renderPage(allAuthors);
    }
}

function renderPage(list) {
    const start = (authorPage - 1) * A_PAGE_SIZE;
    const slice = list.slice(start, start + A_PAGE_SIZE);
    renderTable(slice);
    renderPagination('authorsPagination', list.length, authorPage, (p) => {
        authorPage = p;
        renderPage(list);
    });
}

function renderPagination(containerId, total, current, onPage) {
    const container = document.getElementById(containerId);
    if (!container) return;
    const pages = Math.ceil(total / A_PAGE_SIZE);
    if (pages <= 1) { container.innerHTML = ''; return; }

    let html = `<button class="pg-btn" ${current === 1 ? 'disabled' : ''} onclick="pgAuthors(${current - 1})">
                    <i class="fa-solid fa-chevron-right"></i></button>`;
    for (let i = 1; i <= pages; i++) {
        if (i === 1 || i === pages || Math.abs(i - current) <= 1) {
            html += `<button class="pg-btn ${i === current ? 'pg-active' : ''}" onclick="pgAuthors(${i})">${i}</button>`;
        } else if (Math.abs(i - current) === 2) {
            html += `<span class="pg-dots">…</span>`;
        }
    }
    html += `<button class="pg-btn" ${current === pages ? 'disabled' : ''} onclick="pgAuthors(${current + 1})">
                 <i class="fa-solid fa-chevron-left"></i></button>`;
    html += `<span class="pg-info">${(current - 1) * A_PAGE_SIZE + 1}–${Math.min(current * A_PAGE_SIZE, total)} من ${total}</span>`;
    container.innerHTML = html;
}

function pgAuthors(p) {
    authorPage = p;
    const val = document.getElementById('searchInput')?.value.toLowerCase() ?? '';
    const filtered = val
        ? allAuthors.filter(a => searchMode === 'code'
            ? a.code.toLowerCase().startsWith(val)
            : a.name.toLowerCase().startsWith(val))
        : allAuthors;
    renderPage(filtered);
}

function renderTable(list) {
    const tbody = document.getElementById('authorsTableBody');
    if (!tbody) return;

    tbody.innerHTML = list.map(a => {
        const cls = a.contractStatus === 'نشط' ? 'active' : 'expired';
        const txt = a.daysRemaining !== null ? `${a.daysRemaining} يوم` : a.contractStatus;
        return `
        <tr data-id="${a.id}">
            <td>
                <div class="book-name-cell">
                    <div class="book-avatar bg-blue">${a.name.charAt(0)}</div>
                    <span class="book-title-text">${a.name}</span>
                </div>
            </td>
            <td><span class="badge-pill filter-badge">${a.code}</span></td>
            <td class="font-semibold">${a.basicFees.toFixed(2)}</td>
            <td><span class="status-badge ${cls}">${txt}</span></td>
            <td>${a.salesCount}</td>
            <td>
                <div class="action-cell">
                    <button class="icon-btn btn-edit" title="إدارة العقد" onclick="showAuthorDetails(${a.id})"><i class="fa-solid fa-ellipsis-vertical"></i></button>
                </div>
            </td>
        </tr>`;
    }).join('');
}

// ─── Helpers ──────────────────────────────────────────
function closeModal() { document.getElementById('infoModal').style.display = 'none'; }
function clearInputs() {
    ['authorName', 'contractId', 'contractPass', 'startDate', 'endDate', 'basicFees']
        .forEach(id => { const el = document.getElementById(id); if (el) el.value = ''; });
}
function resetMode() {
    editMode = false; editId = null;
    document.getElementById('saveBtn').innerHTML = '<i class="fa-solid fa-floppy-disk"></i> حفظ البيانات';
}
function post(url, body) {
    return fetch(url, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
        body: JSON.stringify(body)
    });
}
function showAlert(msg, type) {
    const d = document.createElement('div');
    d.className = `alert alert-${type}`;
    d.textContent = msg;
    document.body.appendChild(d);
    setTimeout(() => d.remove(), 3000);
}

window.onclick = e => { if (e.target.id === 'infoModal') closeModal(); };

document.addEventListener('DOMContentLoaded', () => {
    // مسح الحقول فوراً
    clearInputs();
    // ثم مرة تانية بعد 200ms عشان Chrome بيعبّي بعد الحدث
    setTimeout(clearInputs, 200);
    loadAuthors();
});
