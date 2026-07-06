let isNotificationsOpen = false;
let unreadCount = 0;
let refreshInterval = null;

async function loadUnreadCount() {
    if (!localStorage.getItem('token')) return;
    
    try {
        const data = await notificationsApi.getUnreadCount();
        unreadCount = data.count;
        updateNotificationBadge();
    } catch (error) {
        console.error('Ошибка загрузки уведомлений:', error);
    }
}

function updateNotificationBadge() {
    const badge = document.getElementById('notification-badge');
    if (badge) {
        if (unreadCount > 0) {
            badge.textContent = unreadCount > 99 ? '99+' : unreadCount;
            badge.classList.remove('hidden');
        } else {
            badge.classList.add('hidden');
        }
    }
}

function getNotificationText(notification) {
    switch (notification.type) {
        case 'new_post':
            return `создал новый пост: <span class="notification-title">${escapeHtml(notification.title)}</span>`;
        case 'new_comment':
            return `прокомментировал ваш пост: <span class="notification-title">${escapeHtml(notification.title)}</span>`;
        case 'new_follower':
            return `подписался на вас`;
        case 'post_liked':
            return `лайкнул ваш пост: <span class="notification-title">${escapeHtml(notification.title)}</span>`;
        default:
            return 'новое уведомление';
    }
}

async function toggleNotifications(e) {
    e.stopPropagation();
    const dropdown = document.getElementById('notifications-dropdown');
    const bell = document.getElementById('notification-bell');
    
    if (isNotificationsOpen) {
        dropdown.classList.add('hidden');
        isNotificationsOpen = false;
        return;
    }
    
    try {
        const notifications = await notificationsApi.get(20);
        renderNotifications(notifications);
        dropdown.classList.remove('hidden');
        isNotificationsOpen = true;
        
        if (unreadCount > 0) {
            await notificationsApi.markAllAsRead();
            unreadCount = 0;
            updateNotificationBadge();
        }
    } catch (error) {
        console.error('Ошибка загрузки уведомлений:', error);
    }
}

function renderNotifications(notifications) {
    const container = document.getElementById('notifications-list');
    
    if (!notifications || !notifications.length) {
        container.innerHTML = '<div class="notification-empty">Нет уведомлений</div>';
        return;
    }
    
    container.innerHTML = notifications.map(n => `
        <div class="notification-item" data-url="${n.url || `post.html?id=${n.targetId}`}">
            <div class="notification-content">
                <span class="notification-actor">${escapeHtml(n.actorName)}</span>
                ${getNotificationText(n)}
            </div>
            <div class="notification-time">${formatDate(n.createdAt)}</div>
        </div>
    `).join('');
    
    container.querySelectorAll('.notification-item').forEach(item => {
        item.addEventListener('click', () => {
            const url = item.dataset.url;
            if (url && url !== '#') {
                window.location.href = url;
            }
            const dropdown = document.getElementById('notifications-dropdown');
            dropdown.classList.add('hidden');
            isNotificationsOpen = false;
        });
    });
}

function initNotifications() {
    const bell = document.getElementById('notification-bell');
    if (!bell) return;
    
    bell.addEventListener('click', toggleNotifications);
    
    document.addEventListener('click', (e) => {
        const dropdown = document.getElementById('notifications-dropdown');
        const bellContainer = document.getElementById('notification-bell-container');
        if (dropdown && !dropdown.classList.contains('hidden')) {
            if (!dropdown.contains(e.target) && !bellContainer.contains(e.target)) {
                dropdown.classList.add('hidden');
                isNotificationsOpen = false;
            }
        }
    });
    
    loadUnreadCount();
    
    if (refreshInterval) clearInterval(refreshInterval);
    refreshInterval = setInterval(loadUnreadCount, 30000);
}