function downloadFile(filename, content) {
    const blob = new Blob([content], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
}

function getTextareaValue(id) {
    const el = document.getElementById(id);
    return el ? el.value : '';
}

function setTextareaValue(id, value) {
    const el = document.getElementById(id);
    if (el) el.value = value;
}
