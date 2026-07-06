let currentPage = 1;
let totalPages = 1;
let isLoading = false;
let hasMore = true;
let currentSearchQuery = '';
let isSearchMode = false;
let observer = null;
let sentinel = null;

async function loadPosts(page = 1) {
    if (isLoading) return;
    if (page > 1 && !hasMore) return;

    const container = document.getElementById('posts-list');
    const loading = document.getElementById('loading');
    const scrollLoader = document.getElementById('scroll-loader');
    
    if (!container || !loading) return;

    isLoading = true;
    isSearchMode = false;
    currentSearchQuery = '';

    const searchInfo = document.getElementById('search-results-info');
    if (searchInfo) searchInfo.classList.add('hidden');
    const clearBtn = document.getElementById('clear-search-btn');
    if (clearBtn) clearBtn.classList.add('hidden');

    if (page === 1) {
        loading.classList.remove('hidden');
        container.innerHTML = '';
    } else {
        if (scrollLoader) scrollLoader.classList.remove('hidden');
    }
    
    try {
        const data = await postsApi.getAll(page, 10);
        totalPages = Math.ceil(data.totalCount / 10);
        currentPage = data.page;
        hasMore = page < totalPages;
        
        if (page === 1) {
            renderPosts(data.items);
            initInfiniteScroll();
        } else {
            appendPosts(data.items);
        }
    } catch (error) {
        showError(error.message);
    } finally {
        isLoading = false;
        loading.classList.add('hidden');
        if (scrollLoader) scrollLoader.classList.add('hidden');
    }
}

async function searchPosts(query, page = 1) {
    if (isLoading) return;
    if (page > 1 && !hasMore) return;

    const container = document.getElementById('posts-list');
    const loading = document.getElementById('loading');
    const scrollLoader = document.getElementById('scroll-loader');
    const searchInfo = document.getElementById('search-results-info');
    const clearBtn = document.getElementById('clear-search-btn');
    
    if (!container || !loading) return;

    isLoading = true;
    isSearchMode = true;
    currentSearchQuery = query;
    currentPage = page;

    if (page === 1) {
        loading.classList.remove('hidden');
        container.innerHTML = '';
    } else {
        if (scrollLoader) scrollLoader.classList.remove('hidden');
    }
    
    try {
        const size = 10;
        const from = (page - 1) * size;
        const data = await postsApi.search(query, from, size);
        
        totalPages = Math.ceil(data.totalCount / size);
        hasMore = page < totalPages;
        
        if (page === 1) {
            renderPosts(data.items);
            initInfiniteScroll();
        } else {
            appendPosts(data.items);
        }
        
        if (searchInfo && query.trim()) {
            searchInfo.textContent = `Найдено ${data.totalCount} постов по запросу "${query}"`;
            searchInfo.classList.remove('hidden');
        }
        
        if (clearBtn) {
            clearBtn.classList.remove('hidden');
        }
    } catch (error) {
        showError(error.message);
    } finally {
        isLoading = false;
        loading.classList.add('hidden');
        if (scrollLoader) scrollLoader.classList.add('hidden');
    }
}

function renderPosts(posts) {
    const container = document.getElementById('posts-list');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    
    if (!posts.length) {
        container.innerHTML = '<p class="no-posts">Нет постов. Будьте первым!</p>';
        return;
    }
    
    container.innerHTML = posts.map(post => {
        const isAuthor = currentUser.id && post.authorId === currentUser.id;
        
        return `
        <div class="post-card" data-post-id="${post.id}">
            <h2 class="post-title">
                <a href="post.html?id=${post.id}">${escapeHtml(post.title)}</a>
            </h2>
            <div class="post-meta">
                <img class="post-avatar" src="${post.authorAvatar ? `http://localhost:5077${post.authorAvatar}` : '/frontend/images/default-avatar.png'}" style="width: 24px; height: 24px; border-radius: 50%; object-fit: cover; border: 1px solid #007bff; margin-right: 8px; vertical-align: middle;">
                Автор: ${post.authorName || 'Unknown'} 
                ${currentUser.id && !isAuthor ? `<button class="follow-btn" data-author-id="${post.authorId}" data-following="false">Подписаться</button>` : ''}
                | ${formatDate(post.createdAt)}
                ${isAuthor ? `
                    <div class="post-actions">
                        <button class="edit-post-btn" data-id="${post.id}">✏️ Редактировать</button>
                        <button class="delete-post-btn" data-id="${post.id}">🗑️ Удалить</button>
                    </div>
                ` : ''}
            </div>
            <div class="post-content">
                ${escapeHtml(post.content.substring(0, 200))}${post.content.length > 200 ? '...' : ''}
            </div>
            <div class="post-stats">
                <span>❤️ ${post.likesCount || 0}</span>
                <span>💬 ${post.commentsCount || 0}</span>
            </div>
        </div>
    `}).join('');
    
    attachPostHandlers();
}

function appendPosts(posts) {
    const container = document.getElementById('posts-list');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    
    if (!posts.length) return;
    
    const html = posts.map(post => {
        const isAuthor = currentUser.id && post.authorId === currentUser.id;
        
        return `
        <div class="post-card" data-post-id="${post.id}">
            <h2 class="post-title">
                <a href="post.html?id=${post.id}">${escapeHtml(post.title)}</a>
            </h2>
            <div class="post-meta">
                <img class="post-avatar" src="${post.authorAvatar ? `http://localhost:5077${post.authorAvatar}` : '/frontend/images/default-avatar.png'}" style="width: 24px; height: 24px; border-radius: 50%; object-fit: cover; border: 1px solid #007bff; margin-right: 8px; vertical-align: middle;">
                Автор: ${post.authorName || 'Unknown'} 
                ${currentUser.id && !isAuthor ? `<button class="follow-btn" data-author-id="${post.authorId}" data-following="false">Подписаться</button>` : ''}
                | ${formatDate(post.createdAt)}
                ${isAuthor ? `
                    <div class="post-actions">
                        <button class="edit-post-btn" data-id="${post.id}">✏️ Редактировать</button>
                        <button class="delete-post-btn" data-id="${post.id}">🗑️ Удалить</button>
                    </div>
                ` : ''}
            </div>
            <div class="post-content">
                ${escapeHtml(post.content.substring(0, 200))}${post.content.length > 200 ? '...' : ''}
            </div>
            <div class="post-stats">
                <span>❤️ ${post.likesCount || 0}</span>
                <span>💬 ${post.commentsCount || 0}</span>
            </div>
        </div>
    `}).join('');
    
    container.insertAdjacentHTML('beforeend', html);
    attachPostHandlers();
}

function attachPostHandlers() {
    document.querySelectorAll('.delete-post-btn').forEach(btn => {
        btn.removeEventListener('click', handleDeletePost);
        btn.addEventListener('click', handleDeletePost);
    });
    
    document.querySelectorAll('.edit-post-btn').forEach(btn => {
        btn.removeEventListener('click', handleEditPost);
        btn.addEventListener('click', handleEditPost);
    });
    
    document.querySelectorAll('.follow-btn').forEach(btn => {
        if (localStorage.getItem('token')) {
            btn.removeEventListener('click', handleFollow);
            btn.addEventListener('click', handleFollow);
        }
    });
}

async function handleDeletePost(e) {
    e.stopPropagation();
    const postId = parseInt(e.currentTarget.dataset.id);
    if (confirm('Удалить пост безвозвратно?')) {
        try {
            await postsApi.delete(postId);
            loadPosts(1);
        } catch (error) {
            showError('Не удалось удалить пост');
        }
    }
}

function handleEditPost(e) {
    e.stopPropagation();
    const postId = parseInt(e.currentTarget.dataset.id);
    const postCard = e.currentTarget.closest('.post-card');
    const title = postCard.querySelector('.post-title a').textContent;
    const content = postCard.querySelector('.post-content').textContent;
    showEditForm(postId, title, content);
}

async function handleFollow(e) {
    e.stopPropagation();
    const btn = e.currentTarget;
    const authorId = parseInt(btn.dataset.authorId);
    await toggleFollow(authorId, btn);
}

function initInfiniteScroll() {
    if (observer) {
        observer.disconnect();
    }
    
    if (sentinel) {
        sentinel.remove();
    }

    sentinel = document.createElement('div');
    sentinel.id = 'scroll-sentinel';
    sentinel.style.height = '1px';
    
    const container = document.getElementById('posts-list');
    container.after(sentinel);
    
    observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting && !isLoading && hasMore) {
                const nextPage = currentPage + 1;
                if (isSearchMode && currentSearchQuery) {
                    searchPosts(currentSearchQuery, nextPage);
                } else {
                    loadPosts(nextPage);
                }
            }
        });
    }, {
        rootMargin: '100px'
    });
    
    observer.observe(sentinel);
}

function showEditForm(postId, oldTitle, oldContent) {
    const existingForm = document.querySelector('.edit-form');
    if (existingForm) existingForm.remove();
    
    const formHtml = `
        <div class="edit-form form-card">
            <h3>✏️ Редактировать пост</h3>
            <input type="text" id="edit-title" value="${escapeHtml(oldTitle)}" class="post-input">
            <textarea id="edit-content" rows="5" class="post-textarea">${escapeHtml(oldContent)}</textarea>
            <div class="form-actions">
                <button id="save-edit" class="btn btn-primary">Сохранить</button>
                <button id="cancel-edit" class="btn btn-secondary">Отмена</button>
            </div>
        </div>
    `;
    
    const postsList = document.getElementById('posts-list');
    postsList.insertAdjacentHTML('beforebegin', formHtml);
    
    document.getElementById('save-edit').addEventListener('click', async () => {
        const newTitle = document.getElementById('edit-title').value.trim();
        const newContent = document.getElementById('edit-content').value.trim();
        
        if (!newTitle || !newContent) {
            alert('Заполните все поля');
            return;
        }
        
        try {
            await postsApi.update(postId, newTitle, newContent);
            document.querySelector('.edit-form').remove();
            loadPosts(1);
        } catch (error) {
            showError('Не удалось обновить пост');
        }
    });
    
    document.getElementById('cancel-edit').addEventListener('click', () => {
        document.querySelector('.edit-form').remove();
    });
}

function initCreatePost() {
    const token = localStorage.getItem('token');
    const createSection = document.getElementById('create-post-section');
    
    if (token && createSection) {
        createSection.classList.remove('hidden');
    }
    
    const submitBtn = document.getElementById('submit-post');
    if (!submitBtn) return;
    
    submitBtn.addEventListener('click', async () => {
        const title = document.getElementById('post-title').value.trim();
        const content = document.getElementById('post-content').value.trim();
        
        if (!title || !content) {
            alert('Заполните заголовок и содержание');
            return;
        }
        
        try {
            await postsApi.create(title, content);
            document.getElementById('post-title').value = '';
            document.getElementById('post-content').value = '';
            loadPosts(1);
            alert('Пост опубликован!');
        } catch (error) {
            showError('Не удалось создать пост');
        }
    });
    
    const cancelBtn = document.getElementById('cancel-post');
    if (cancelBtn) {
        cancelBtn.addEventListener('click', () => {
            document.getElementById('post-title').value = '';
            document.getElementById('post-content').value = '';
        });
    }
}

function initSearch() {
    const searchInput = document.getElementById('search-input');
    const searchBtn = document.getElementById('search-btn');
    const clearBtn = document.getElementById('clear-search-btn');
    
    if (!searchInput || !searchBtn) return;
    
    searchBtn.addEventListener('click', () => {
        const query = searchInput.value.trim();
        if (query) {
            searchPosts(query, 1);
        } else {
            loadPosts(1);
        }
    });
    
    searchInput.addEventListener('keydown', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            searchBtn.click();
        }
    });
    
    if (clearBtn) {
        clearBtn.addEventListener('click', () => {
            searchInput.value = '';
            currentSearchQuery = '';
            isSearchMode = false;
            loadPosts(1);
            clearBtn.classList.add('hidden');
            const searchInfo = document.getElementById('search-results-info');
            if (searchInfo) searchInfo.classList.add('hidden');
        });
    }
}

function escapeHtml(str) {
    if (!str) return '';
    return str
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

if (document.getElementById('posts-list')) {
    loadPosts(1);
    initCreatePost();
    initSearch();
}