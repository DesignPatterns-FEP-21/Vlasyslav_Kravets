async function request(url, method='GET') {
  try {
    const resp = await fetch(url, { method });
    if (!resp.ok) {
      const txt = await resp.text();
      return { error: txt || resp.status };
    }
    const text = await resp.text();
    try { return JSON.parse(text); } catch { return text; }
  } catch (e) { return { error: e.message }; }
}

async function power(device, state) {
  const r = await request(`/api/${device}/power/${state}`, 'POST');
  alert(JSON.stringify(r));
  refreshStatus();
}
async function setVolume() {
  const v = document.getElementById('vol').value;
  const r = await request(`/api/speaker/volume/${v}`, 'POST');
  alert(JSON.stringify(r));
  refreshStatus();
}
async function setBrightness() {
  const v = document.getElementById('bright').value;
  const r = await request(`/api/light/brightness/${v}`, 'POST');
  alert(JSON.stringify(r));
  refreshStatus();
}
async function setPosition() {
  const v = document.getElementById('pos').value;
  const r = await request(`/api/curtains/position/${v}`, 'POST');
  alert(JSON.stringify(r));
  refreshStatus();
}

async function refreshStatus() {
  const speaker = await request('/api/speaker/status');
  const light = await request('/api/light/status');
  const curtains = await request('/api/curtains/status');
  document.getElementById('status').innerText = JSON.stringify({ speaker, light, curtains }, null, 2);
}

window.onload = refreshStatus;
