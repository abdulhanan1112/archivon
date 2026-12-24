const connection = new signalR.HubConnectionBuilder()
    .withUrl('/notificationHub')
    .withAutomaticReconnect()
    .build();

connection.on('ReceiveNotification', data => {
    updateCartCount(data.cartCount);
    showToast(data.message);
});

connection.start().catch(error => console.error('SignalR connection error:', error));
