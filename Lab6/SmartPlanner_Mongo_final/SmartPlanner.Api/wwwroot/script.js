// script.js — підключається до:
// GET  /api/Planner/current/{userId}
// POST /api/Planner/refresh/{userId}
// (опціонально) GET/POST /api/Preferences/{userId}

// ---- helpers ----
const $ = id => document.getElementById(id);
const defaultUser = ""; // <- тут можна вказати userId за замовчуванням

function showError(msg){
  alert(msg);
}

// ---- read UI ----
const btnLoad = $('btnLoad');
const btnRefresh = $('btnRefresh');
const btnSaveHistory = $('btnSaveHistory');
const btnShowHistory = $('btnShowHistory');
const closeHistory = $('closeHistory');

btnLoad.addEventListener('click', () => {
  const userId = $('userId').value.trim() || defaultUser;
  if (!userId) return showError("Введи userId в полі зліва.");
  loadCurrentPlan(userId);
});

btnRefresh.addEventListener('click', async () => {
  const userId = $('userId').value.trim() || defaultUser;
  if (!userId) return showError("Введи userId в полі зліва.");
  const city = $('city').value;
  await refreshPlan(userId, city);
});

btnSaveHistory.addEventListener('click', () => {
  const raw = $('planRaw').textContent;
  if (!raw || raw.trim()==="") return showError("Нема плану для збереження");
  saveHistory(raw);
});

btnShowHistory.addEventListener('click', () => {
  renderHistoryModal();
});

if (closeHistory) closeHistory.addEventListener('click', () => {
  $('historyModal').classList.add('hidden');
});

// ---- main functions ----

async function loadCurrentPlan(userId){
  setLoading(true);
  clearDisplay();
  try{
    const res = await fetch(`/api/Planner/current/${encodeURIComponent(userId)}`, { method: 'GET' });
    if (res.status === 404) {
      displayMessage("План не знайдено (404)");
      setLoading(false);
      return;
    }
    const data = await tryParseJson(res);
    renderPlan(data);
  }catch(err){
    console.error(err);
    showError("Помилка завантаження плану: " + err.message);
  } finally { setLoading(false); }
}

async function refreshPlan(userId, city){
  setLoading(true);
  clearDisplay();
  try{
    // NOTE: backend's refresh method currently ignores location (uses Kyiv),
    // but we still send POST so backend may later accept body.
    const body = { location: city };
    const res = await fetch(`/api/Planner/refresh/${encodeURIComponent(userId)}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });

    if (!res.ok) {
      const txt = await res.text().catch(()=>"");
      throw new Error("Server error: " + res.status + " " + txt);
    }

    const data = await tryParseJson(res);
    renderPlan(data);
  }catch(err){
    console.error(err);
    showError("Помилка генерації плану: " + err.message);
  } finally { setLoading(false); }
}

// ---- helpers to render ----

function renderPlan(plan){
  if (!plan) { displayMessage("План порожній"); return; }

  // show raw JSON
  $('planRaw').textContent = JSON.stringify(plan, null, 2);

  // try different shapes for weather and activities
  let weatherStr = "Weather: —";
  let activities = [];

  // common shapes: plan.weatherRecord, plan.WeatherRecord, plan.activities
  if (plan.weatherRecord) {
    const w = plan.weatherRecord;
    weatherStr = `${capitalize(w.condition||w.Condition||"—")} ${formatTemp(w.temperature||w.temp||w.Temperature)}`;
  } else if (plan.WeatherRecord) {
    const w = plan.WeatherRecord;
    weatherStr = `${capitalize(w.condition||w.Condition||"—")} ${formatTemp(w.temperature||w.temp||w.Temperature)}`;
  } else if (plan.currentWeather) {
    const w = plan.currentWeather;
    weatherStr = `${capitalize(w.condition||"—")} ${formatTemp(w.temperature||w.temp)}`;
  } else if (plan.condition && plan.temperature){
    weatherStr = `${capitalize(plan.condition)} ${formatTemp(plan.temperature)}`;
  }

  // activities: could be array of strings or array of objects {Name,Type,Priority}
  if (Array.isArray(plan.activities)) activities = plan.activities;
  else if (Array.isArray(plan.Activities)) activities = plan.Activities;
  else if (Array.isArray(plan.activitiesList)) activities = plan.activitiesList;

  $('weatherLine').textContent = weatherStr;

  const ul = $('activities');
  ul.innerHTML = '';
  if (!activities || activities.length === 0) {
    const li = document.createElement('li');
    li.textContent = "Нема активностей";
    ul.appendChild(li);
    return;
  }

  activities.forEach(a => {
    const li = document.createElement('li');
    if (typeof a === 'string') {
      li.innerHTML = `<div class="title">${escapeHtml(a)}</div>`;
      ul.appendChild(li);
    } else {
      // object
      const name = a.name || a.Name || a.NameText || JSON.stringify(a);
      const type = a.type || a.Type || 'unknown';
      const pr = a.priority || a.Priority || '';
      li.innerHTML = `<div class="title">${escapeHtml(name)}</div>
                      <div class="meta">${escapeHtml(type)} ${pr ? " • p:" + pr : ""}</div>`;
      ul.appendChild(li);
    }
  });
}

// ---- small utils ----

function setLoading(flag){
  if (flag) {
    btnLoad.disabled = true; btnRefresh.disabled = true;
    btnRefresh.textContent = '...';
  } else {
    btnLoad.disabled = false; btnRefresh.disabled = false;
    btnRefresh.textContent = 'Згенерувати новий план';
  }
}

function clearDisplay(){
  $('weatherLine').textContent = '—';
  $('activities').innerHTML = '';
  $('planRaw').textContent = '';
}

async function tryParseJson(response){
  // return parsed JSON if possible, otherwise text
  const text = await response.text();
  try { return JSON.parse(text); }
  catch { return text; }
}

function formatTemp(t){
  if (t === undefined || t === null) return "—";
  return (Number(t)).toFixed(2) + '°C';
}

function capitalize(s){ if(!s) return ''; s = String(s); return s.charAt(0).toUpperCase()+s.slice(1); }
function escapeHtml(str){ return String(str).replace(/[&<>"]/g, c=>({ '&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;' }[c])); }

// ---- history (localStorage) ----
function saveHistory(item){
  const list = JSON.parse(localStorage.getItem('sp_plans') || '[]');
  list.unshift({ time: new Date().toISOString(), plan: item });
  localStorage.setItem('sp_plans', JSON.stringify(list));
  renderHistoryModal();
}

function renderHistoryModal(){
  const arr = JSON.parse(localStorage.getItem('sp_plans') || '[]');
  const el = $('historyList');
  el.innerHTML = '';
  arr.forEach(it => {
    const li = document.createElement('li');
    li.innerHTML = `<div><small>${new Date(it.time).toLocaleString()}</small></div>
                    <div><pre style="white-space:pre-wrap;margin:6px 0">${escapeHtml(it.plan)}</pre></div>`;
    el.appendChild(li);
  });
  $('historyModal').classList.remove('hidden');
}

// ---- init: try load default user if provided ----
(function init(){
  if (defaultUser && defaultUser.trim() !== "") {
    $('userId').value = defaultUser;
    loadCurrentPlan(defaultUser);
  }
})();
