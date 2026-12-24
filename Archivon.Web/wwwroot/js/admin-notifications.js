(function () {
    if (window.__archivonAdminNotif) return;
    if (typeof signalR === 'undefined') return;
    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/notificationHub')
        .withAutomaticReconnect()
        .build();
    window.__archivonAdminNotif = connection;

    connection.on('ReceiveAdminNotification', (data) => {
        const toastEl = document.getElementById('adminToast');
        const body = toastEl?.querySelector('.toast-body');
        if (body) body.textContent = data?.message || 'Admin notification';
        if (toastEl && typeof bootstrap !== 'undefined') new bootstrap.Toast(toastEl).show();
    });

    connection.start().catch(err => console.error('SignalR admin connection error:', err));
})();
