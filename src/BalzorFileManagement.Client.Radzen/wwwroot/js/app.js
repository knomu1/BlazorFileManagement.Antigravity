/**
 * URLを指定してブラウザダウンロードをトリガーする関数
 * @param {string} url ダウンロード対象のURL
 * @param {string} fileName 保存時のファイル名
 */
window.triggerFileDownload = (url, fileName) => {
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = fileName || '';
    anchor.target = '_blank';
    document.body.appendChild(anchor);
    anchor.click();
    document.body.removeChild(anchor);
};

/**
 * バイト配列から Blob を作成し、ブラウザでダウンロードを実行する関数
 * @param {string} fileName 保存時のファイル名
 * @param {string} contentType MIMEタイプ
 * @param {Uint8Array} byteArray バイナリデータ配列
 */
window.downloadFileFromByteArray = (fileName, contentType, byteArray) => {
    const blob = new Blob([byteArray], { type: contentType });
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = fileName || 'download';
    document.body.appendChild(anchor);
    anchor.click();
    document.body.removeChild(anchor);
    URL.revokeObjectURL(url);
};

