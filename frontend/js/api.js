const API_BASE = "http://localhost:5077/api";

// Универсальная функция запроса (для JSON)
async function request(endpoint, method = 'GET', body = null, needAuth = true) {
    const headers = {
        'Content-Type': 'application/json',
    };
    
    if (needAuth) {
        const token = localStorage.getItem('token');
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
    }
    
    const options = {
        method,
        headers,
    };
    
    if (body) {
        options.body = JSON.stringify(body);
    }
    
    const response = await fetch(`${API_BASE}${endpoint}`, options);
    
    if (!response.ok) {
        let errorMessage;
        try {
            const error = await response.json();
            errorMessage = error.message || error.title || 'Ошибка запроса';
        } catch {
            errorMessage = `Ошибка ${response.status}: ${response.statusText}`;
        }
        throw new Error(errorMessage);
    }

    if (response.status === 204) {
        return null;
    }

    const contentType = response.headers.get('content-type');
    if (contentType && contentType.includes('application/json')) {
        return response.json();
    }
    
    return null;
}

// API методы для постов
const postsApi = {
    // Получить список постов с пагинацией
    getAll: (page = 1, pageSize = 10) => 
        request(`/posts?page=${page}&pageSize=${pageSize}`),

    // Получить список постов пользователя
    getByUser: (userId, page = 1, pageSize = 10) =>
        request(`/posts/user/${userId}?page=${page}&pageSize=${pageSize}`),
    
    // Получить один пост по ID
    getById: (id) => 
        request(`/posts/${id}`),

    // Создать пост
    create: (title, content) => 
        request('/posts', 'POST', { title, content }, true),
    
    // Удалить пост
    delete: (postId) => 
        request(`/posts/${postId}`, 'DELETE', null, true),
    
    // Обновить пост
    update: (postId, title, content) => 
        request(`/posts/${postId}`, 'PUT', { title, content }, true),
    
    // Поставить/убрать лайк
    like: (postId) => 
        request(`/posts/${postId}/postLikes/toggle`, 'POST', null, true),

    search: (query, from = 0, size = 10) =>
        request(`/posts/search?query=${encodeURIComponent(query)}&from=${from}&size=${size}`)
};

// API для комментариев
const commentsApi = {
    // Получить комментарии поста
    getByPost: (postId, page = 1, pageSize = 10) => 
        request(`/comments/post/${postId}?page=${page}&pageSize=${pageSize}`),
    
    // Добавить комментарий
    create: (postId, text) => 
        request(`/comments`, 'POST', { postId, text }, true),

    // Удалить комментарий
    delete: (commentId) =>
        request(`/comments/${commentId}`, 'DELETE', null, true)
};

// API для пользователей
const userApi = {
    // Возвращает данные текущего пользователя
    getMe: () => 
        request('/user/me', 'GET', null, true),

    // Профиль
    getProfile: (userId) =>
        request(`/user/profile/${userId}`, 'GET', null, true),
};

// API для подписок
const subscriptionApi = {
    // Подписаться
    follow: (authorId) => 
        request('/subscription/follow', 'POST', { authorId }, true),
    
    // Отписаться
    unfollow: (authorId) => 
        request(`/subscription/unfollow/${authorId}`, 'DELETE', null, true),
    
    // Получить список подписок (на кого подписан)
    getFollowingList: (userId, page = 1, pageSize = 10) => 
        request(`/subscription/following/${userId}?page=${page}&pageSize=${pageSize}`, 'GET', null, true),
    
    // Получить список подписчиков
    getFollowersList: (userId, page = 1, pageSize = 10) => 
        request(`/subscription/followers/${userId}?page=${page}&pageSize=${pageSize}`, 'GET', null, true),
    
    // Проверить статус подписки
    getFollowStatus: (authorId) => 
        request(`/subscription/status/${authorId}`, 'GET', null, true),
};

// API для уведомлений
const notificationsApi = {
    // Получить уведомления
    get: (limit = 20) => 
        request('/notifications?limit=' + limit, 'GET', null, true),
    
    // Получить количество непрочитанных сообщений
    getUnreadCount: () => 
        request('/notifications/unread-count', 'GET', null, true),
    
    // Пометить как прочитанное уведомление
    markAsRead: (notificationId) => 
        request(`/notifications/${notificationId}/read`, 'POST', null, true),
    
    // Пометить все уведомления как прочитанные
    markAllAsRead: () => 
        request('/notifications/read-all', 'POST', null, true),
};

// API для авторизации
const authApi = {
    // Авторизация
    login: (email, password) => 
        request('/auth/login', 'POST', { email, password }, false),
    
    // Регистрация
    register: (username, email, password) => 
        request('/auth/register', 'POST', { username, email, password }, false),
};