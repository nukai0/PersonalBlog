document.addEventListener('DOMContentLoaded', () => {
    updateAuthNav(); 

    if (document.getElementById('notification-bell')) {
        initNotifications();
    }
});