const API_BASE = "http://localhost:5077/api";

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

const postsApi = {
    getAll: (page = 1, pageSize = 10) => 
        request(`/posts?page=${page}&pageSize=${pageSize}`),

    getByUser: (userId, page = 1, pageSize = 10) =>
        request(`/posts/user/${userId}?page=${page}&pageSize=${pageSize}`),

    getById: (id) => 
        request(`/posts/${id}`),

    create: (title, content) => 
        request('/posts', 'POST', { title, content }, true),

    delete: (postId) => 
        request(`/posts/${postId}`, 'DELETE', null, true),

    update: (postId, title, content) => 
        request(`/posts/${postId}`, 'PUT', { title, content }, true),

    like: (postId) => 
        request(`/posts/${postId}/postLikes/toggle`, 'POST', null, true),

    search: (query, from = 0, size = 10) =>
        request(`/posts/search?query=${encodeURIComponent(query)}&from=${from}&size=${size}`)
};

const commentsApi = {
    getByPost: (postId, page = 1, pageSize = 10) => 
        request(`/comments/post/${postId}?page=${page}&pageSize=${pageSize}`),

    create: (postId, text) => 
        request(`/comments`, 'POST', { postId, text }, true),

    delete: (commentId) =>
        request(`/comments/${commentId}`, 'DELETE', null, true)
};

const userApi = {
    getMe: () => 
        request('/user/me', 'GET', null, true),

    getProfile: (userId) =>
        request(`/user/profile/${userId}`, 'GET', null, true),
};

const subscriptionApi = {
    follow: (authorId) => 
        request('/subscription/follow', 'POST', { authorId }, true),

    unfollow: (authorId) => 
        request(`/subscription/unfollow/${authorId}`, 'DELETE', null, true),

    getFollowingList: (userId, page = 1, pageSize = 10) => 
        request(`/subscription/following/${userId}?page=${page}&pageSize=${pageSize}`, 'GET', null, true),

    getFollowersList: (userId, page = 1, pageSize = 10) => 
        request(`/subscription/followers/${userId}?page=${page}&pageSize=${pageSize}`, 'GET', null, true),

    getFollowStatus: (authorId) => 
        request(`/subscription/status/${authorId}`, 'GET', null, true),
};

const notificationsApi = {
    get: (limit = 20) => 
        request('/notifications?limit=' + limit, 'GET', null, true),

    getUnreadCount: () => 
        request('/notifications/unread-count', 'GET', null, true),

    markAsRead: (notificationId) => 
        request(`/notifications/${notificationId}/read`, 'POST', null, true),

    markAllAsRead: () => 
        request('/notifications/read-all', 'POST', null, true),
};

const authApi = {
    login: (email, password) => 
        request('/auth/login', 'POST', { email, password }, false),

    register: (username, email, password) => 
        request('/auth/register', 'POST', { username, email, password }, false),
};