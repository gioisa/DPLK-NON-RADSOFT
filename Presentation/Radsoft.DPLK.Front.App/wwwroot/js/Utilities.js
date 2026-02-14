function InitializeLogOffTimer(dotnetHelper, minute) {
    let ms = minute * (60 * 1000);
    let timer;

    document.onmousemove = document.mousedown = document.mouseup = document.onkeydown = document.onkeyup = document.focus = () => {
        clearTimeout(timer);
        timer = setTimeout(Logout, ms);
    };

    function Logout() {
        dotnetHelper.invokeMethodAsync("IdleLogout");
    }
}

function Base64ToFile(filename, mimeTypeValue, base64String) {
    let downloadLink = document.createElement('a');

    downloadLink.href = `data:${mimeTypeValue};base64,${base64String}`;;
    downloadLink.download = filename;
    downloadLink.click();
}

function Base64ToBlob(type, base64) {
    const binStr = atob(base64);
    const len = binStr.length;
    const arr = new Uint8Array(len);
    for (let i = 0; i < len; i++) {
        arr[i] = binStr.charCodeAt(i);
    }
    return new Blob([arr], { type: type });
}

function GetObjectUrl(mimeTypeValue, base64String) {
    const blob = Base64ToBlob(mimeTypeValue, base64String);
    const url = URL.createObjectURL(blob);
    return url;
}

function PreviewFile(filename, mimeTypeValue, base64String) {
    const url = GetObjectUrl(mimeTypeValue, base64String);
    const pdfWindow = window.open('about:blank', '_blank');
    pdfWindow.document.write(`<html><head><title>${filename}</title><style>*{margin: 0;padding: 0;overflow: hidden;background: #2b2b2b;}</style></head><body>`);
    pdfWindow.document.write(`<iframe width="100%" height="100%" src="${url}"></iframe>`);
    pdfWindow.document.write("</body></html>");
}

async function GetImageDimensions(mimeTypeValue, base64String) {
    const url = GetObjectUrl(mimeTypeValue, base64String);
    const dimensions = await new Promise(resolve => {
        const img = new Image();
        img.onload = function () {
            const data = { Width: img.naturalWidth, Height: img.naturalHeight };
            resolve(data);
        };
        img.src = url;
    });
    return JSON.stringify(dimensions);
}

