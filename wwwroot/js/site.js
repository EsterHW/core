// כתובת ה-API — זהה לשם ה-controller (JewerlyStoreController)
const uri = '/JewerlyStore';
let jewelries = [];

// ---------- עזר ----------

function showMessage(text, isError = false) {
    const el = document.getElementById('message');
    el.textContent = text;
    el.classList.toggle('error', isError);

    if (text) {
        setTimeout(() => {
            if (el.textContent === text) el.textContent = '';
        }, 4000);
    }
}

// מוסיף את כותרת ה-Authorization מכל בקשה
function authHeaders(extra = {}) {
    const token = localStorage.getItem('token');
    return token ? { ...extra, 'Authorization': `Bearer ${token}` } : extra;
}

// קריאה ל-API עם טיפול אחיד בשגיאות
async function apiFetch(url, options = {}) {
    const response = await fetch(url, {
        ...options,
        headers: authHeaders(options.headers)
    });

    // טוקן חסר/פג — חזרה למסך הכניסה
    if (response.status === 401) {
        localStorage.removeItem('token');
        window.location.href = 'login.html';
        throw new Error('יש להתחבר מחדש.');
    }

    if (!response.ok) {
        let detail = `שגיאת שרת (${response.status})`;
        try {
            const body = await response.json();
            if (body && body.error) detail = body.error;
        } catch { /* אין גוף JSON — נשארים בהודעה הכללית */ }
        throw new Error(detail);
    }

    return response;
}

// ---------- קריאה ----------

async function getItems() {
    try {
        const response = await apiFetch(uri, { headers: { 'Accept': 'application/json' } });
        jewelries = await response.json();
        displayItems(jewelries);
    } catch (error) {
        console.error('Unable to get items.', error);
        showMessage('לא ניתן לטעון את רשימת התכשיטים.', true);
    }
}

// ---------- הוספה ----------

async function addItem() {
    const priceInput = document.getElementById('add-price');
    const summaryInput = document.getElementById('add-summary');

    const item = {
        price: Number(priceInput.value),
        summary: summaryInput.value.trim()
    };

    if (!Number.isFinite(item.price) || item.price < 0 || !item.summary) {
        showMessage('יש למלא מחיר תקין ותיאור.', true);
        return;
    }

    try {
        await apiFetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(item)
        });

        priceInput.value = '';
        summaryInput.value = '';
        showMessage('התכשיט נוסף בהצלחה.');
        await getItems();
    } catch (error) {
        console.error('Unable to add item.', error);
        showMessage('לא ניתן להוסיף את התכשיט.', true);
    }
}

// ---------- מחיקה ----------

async function deleteItem(id) {
    if (!confirm('למחוק את התכשיט?')) return;

    try {
        await apiFetch(`${uri}/${id}`, { method: 'DELETE' });
        showMessage('התכשיט נמחק.');
        await getItems();
    } catch (error) {
        console.error('Unable to delete item.', error);
        showMessage('לא ניתן למחוק את התכשיט.', true);
    }
}

// ---------- עריכה ----------

function displayEditForm(id) {
    const item = jewelries.find(x => x.id === id);
    if (!item) return;

    document.getElementById('edit-id').value = item.id;
    document.getElementById('edit-price').value = item.price;
    document.getElementById('edit-summary').value = item.summary ?? '';
    document.getElementById('editForm').style.display = 'block';
}

async function updateItem() {
    const itemId = Number(document.getElementById('edit-id').value);
    const item = {
        id: itemId,
        price: Number(document.getElementById('edit-price').value),
        summary: document.getElementById('edit-summary').value.trim()
    };

    if (!Number.isFinite(item.price) || item.price < 0 || !item.summary) {
        showMessage('יש למלא מחיר תקין ותיאור.', true);
        return false;
    }

    try {
        await apiFetch(`${uri}/${itemId}`, {
            method: 'PUT',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(item)
        });

        closeInput();
        showMessage('התכשיט עודכן.');
        await getItems();
    } catch (error) {
        console.error('Unable to update item.', error);
        showMessage('לא ניתן לעדכן את התכשיט.', true);
    }

    return false;
}

function closeInput() {
    document.getElementById('editForm').style.display = 'none';
}

// ---------- תצוגה ----------

function displayCount(itemCount) {
    document.getElementById('counter').innerText =
        itemCount === 1 ? 'תכשיט אחד' : `${itemCount} תכשיטים`;
}

function displayItems(data) {
    const tBody = document.getElementById('jewerlies');
    tBody.innerHTML = '';

    displayCount(data.length);
    document.getElementById('empty').hidden = data.length !== 0;

    data.forEach(item => {
        const tr = tBody.insertRow();

        tr.insertCell(0).textContent = item.id;
        tr.insertCell(1).textContent = formatPrice(item.price);
        tr.insertCell(2).textContent = item.summary ?? '';

        const editButton = document.createElement('button');
        editButton.textContent = 'עריכה';
        editButton.onclick = () => displayEditForm(item.id);
        tr.insertCell(3).appendChild(editButton);

        const deleteButton = document.createElement('button');
        deleteButton.textContent = 'מחיקה';
        deleteButton.className = 'danger';
        deleteButton.onclick = () => deleteItem(item.id);
        tr.insertCell(4).appendChild(deleteButton);
    });
}

function formatPrice(price) {
    return new Intl.NumberFormat('he-IL').format(price);
}
