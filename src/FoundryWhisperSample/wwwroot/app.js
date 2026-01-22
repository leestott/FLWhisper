const state = {
  file: null,
  fileName: null,
  samples: [],
  selectedSample: null,
};

async function fetchSamples() {
  const res = await fetch('/api/samples');
  if (!res.ok) return [];
  return res.json();
}

function renderSamples(samples) {
  const select = document.getElementById('sampleSelect');
  select.innerHTML = '<option value="">-- Select a sample --</option>';
  samples.forEach((s) => {
    const option = document.createElement('option');
    option.value = s.name;
    option.textContent = `${s.name} (${(s.size / 1024).toFixed(1)} KB)`;
    select.appendChild(option);
  });
  
  // Add change event listener
  select.addEventListener('change', (e) => {
    const selectedName = e.target.value;
    if (selectedName) {
      selectSample(selectedName);
    }
  });
}

async function selectSample(name) {
  state.selectedSample = name;
  state.file = null;
  state.fileName = name;
  const audioPlayer = document.getElementById('audioPlayer');
  audioPlayer.src = `/api/samples/${encodeURIComponent(name)}`;
  audioPlayer.load();
  document.getElementById('transcribeBtn').disabled = false;
}

function bindUpload() {
  const fileInput = document.getElementById('fileInput');
  const chooseBtn = document.getElementById('chooseFileBtn');
  chooseBtn.addEventListener('click', () => fileInput.click());
  fileInput.addEventListener('change', (e) => {
    const file = e.target.files[0];
    if (!file) return;
    state.file = file;
    state.fileName = file.name;
    state.selectedSample = null;
    // Reset dropdown selection
    const select = document.getElementById('sampleSelect');
    if (select) select.value = '';
    const audioPlayer = document.getElementById('audioPlayer');
    audioPlayer.src = URL.createObjectURL(file);
    audioPlayer.load();
    document.getElementById('transcribeBtn').disabled = false;
  });
}

async function transcribe() {
  const statusEl = document.getElementById('transcribeStatus');
  statusEl.textContent = 'Transcribing…';
  statusEl.classList.remove('error');
  const form = new FormData();
  let blob;
  if (state.file) {
    form.append('file', state.file, state.fileName);
  } else if (state.selectedSample) {
    // fetch sample blob
    const res = await fetch(`/api/samples/${encodeURIComponent(state.selectedSample)}`);
    blob = await res.blob();
    form.append('file', blob, state.selectedSample);
  } else {
    statusEl.textContent = 'Please select or upload a file.';
    statusEl.classList.add('error');
    return;
  }
  
  // Add format option
  const format = document.getElementById('formatSelect').value;
  form.append('format', format);
  
  try {
    const res = await fetch('/v1/audio/transcriptions', { method: 'POST', body: form });
    if (!res.ok) {
      const txt = await res.text();
      throw new Error(txt || `HTTP ${res.status}`);
    }
    
    // Handle different response types
    if (format === 'json') {
      const data = await res.json();
      renderResult(data, format);
    } else {
      const text = await res.text();
      renderResult({ text, format }, format);
    }
    statusEl.textContent = `Done - Transcription complete`;
  } catch (err) {
    statusEl.textContent = `Error: ${err.message}`;
    statusEl.classList.add('error');
  }
}

function renderResult(data, format) {
  const resultText = document.getElementById('resultText');
  const segmentsEl = document.getElementById('segments');
  const copyBtn = document.getElementById('copyBtn');
  
  if (format === 'json') {
    resultText.textContent = JSON.stringify(data, null, 2);
    segmentsEl.innerHTML = '';
    if (data.segments && Array.isArray(data.segments)) {
      data.segments.forEach((seg) => {
        const div = document.createElement('div');
        div.className = 'segment';
        const time = document.createElement('div');
        time.className = 'segment-time';
        time.textContent = `${formatTime(seg.start)} → ${formatTime(seg.end)} (${(seg.confidence ?? 0).toFixed?.(2) ?? ''})`;
        const txt = document.createElement('div');
        txt.textContent = seg.text;
        div.appendChild(time);
        div.appendChild(txt);
        segmentsEl.appendChild(div);
      });
    }
  } else {
    resultText.textContent = data.text || '';
    segmentsEl.innerHTML = '';
  }
  
  // Show copy button
  copyBtn.style.display = 'inline-block';
}

function getFormatName(format) {
  const names = {
    'json': 'JSON',
    'text': 'Plain Text',
    'text-timestamped': 'Timestamped Text',
    'srt': 'SRT Subtitles',
    'vtt': 'WebVTT Subtitles',
    'csv': 'CSV'
  };
  return names[format] || format;
}

function formatTime(sec) {
  if (typeof sec !== 'number') return '';
  const m = Math.floor(sec / 60);
  const s = Math.floor(sec % 60);
  return `${m}:${s.toString().padStart(2, '0')}`;
}

function setupCopyButton() {
  const copyBtn = document.getElementById('copyBtn');
  const resultText = document.getElementById('resultText');
  
  copyBtn.addEventListener('click', async () => {
    const text = resultText.textContent;
    try {
      await navigator.clipboard.writeText(text);
      const originalText = copyBtn.textContent;
      copyBtn.textContent = 'Copied!';
      copyBtn.classList.add('success');
      setTimeout(() => {
        copyBtn.textContent = originalText;
        copyBtn.classList.remove('success');
      }, 2000);
    } catch (err) {
      alert('Failed to copy to clipboard');
    }
  });
}

function setupFormatSelector() {
  const formatSelect = document.getElementById('formatSelect');
  const descriptionEl = document.getElementById('formatDescription');
  
  const descriptions = {
    'json': 'Rich metadata including timestamps, confidence scores, and word-level segments',
    'text': 'Plain text without timestamps - ideal for reading and NLP tasks',
    'text-timestamped': 'Text with time markers [00:00:00.000 → 00:00:05.000] for each segment',
    'srt': 'SubRip subtitle format - most widely supported for videos (numbered blocks)',
    'vtt': 'WebVTT subtitle format - modern web standard with styling support',
    'csv': 'Comma-separated values - tabular format with start, end, and text columns'
  };
  
  formatSelect.addEventListener('change', (e) => {
    const format = e.target.value;
    descriptionEl.innerHTML = `<small>${descriptions[format] || ''}</small>`;
  });
}

async function init() {
  bindUpload();
  setupCopyButton();
  setupFormatSelector();
  document.getElementById('transcribeBtn').addEventListener('click', transcribe);
  try {
    const samples = await fetchSamples();
    state.samples = samples;
    renderSamples(samples);
    document.getElementById('stat-samples').textContent = samples.length;
  } catch {
    // ignore
  }
  // health check - use faster endpoint
  try {
    const res = await fetch('/api/health/status');
    if (res.ok) {
      const data = await res.json();
      if (data.status === 'Healthy') {
        document.getElementById('stat-status').textContent = 'Healthy';
      } else {
        document.getElementById('stat-status').textContent = data.status || 'Degraded';
      }
      document.getElementById('stat-model').textContent = data.model ?? 'whisper-medium';
    } else {
      document.getElementById('stat-status').textContent = 'Degraded';
    }
  } catch {
    document.getElementById('stat-status').textContent = 'Offline';
  }
}

document.addEventListener('DOMContentLoaded', init);
