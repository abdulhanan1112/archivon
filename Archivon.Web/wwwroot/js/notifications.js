(function () {
    if (window.__archivonNotifConnection) return;
    if (typeof signalR === 'undefined') return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/notificationHub')
        .withAutomaticReconnect()
        .build();

    window.__archivonNotifConnection = connection;

    connection.on('ReceiveNotification', (data) => {
        const toastEl = document.getElementById('cartToast');
        const body = toastEl?.querySelector('.toast-body');
        if (body) body.textContent = (data && data.message) ? data.message : 'Notification';
        if (toastEl && typeof bootstrap !== 'undefined') {
            new bootstrap.Toast(toastEl).show();
        }
        if (data && data.cartCount != null) {
            document.querySelectorAll('.cart-count').forEach(el => {
                el.textContent = data.cartCount;
            });
        }
    });

    connection.start().catch(err => console.error('SignalR connection error:', err));
})();
