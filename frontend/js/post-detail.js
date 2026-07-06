let currentPostId = null;
let commentsPage = 1;
let commentsTotalPages = 1;

async function loadPost() {
    const postId = getPostIdFromUrl();
    if (!postId) {
        window.location.href = 'index.html';
        return;
    }
    
    currentPostId = parseInt(postId);
    
    try {
        const post = await postsApi.getById(currentPostId);
        window.currentPostAuthorId = post.authorId;

        renderPost(post);
        loadComments(); 
    } catch (error) {
        showError(error.message);
    }
}

function renderPost(post) {
    const container = document.getElementById('post-detail');
    const token = localStorage.getItem('token');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    const isAuthor = post.authorId === currentUser.id;
    
    container.innerHTML = `
        <div class="post-header">
            <h1>${escapeHtml(post.title)}</h1>
            <div class="post-meta">
                Автор: ${post.authorName || 'Unknown'} | ${formatDate(post.createdAt)}
                ${isAuthor ? `
                    <div class="post-actions" style="margin-top: 10px;">
                        <button id="edit-post-btn" style="background: #ffc107; color: #333; border: none; padding: 5px 10px; border-radius: 4px; cursor: pointer; margin-right: 5px;">✏️ Редактировать</button>
                        <button id="delete-post-btn" style="background: #dc3545; color: white; border: none; padding: 5px 10px; border-radius: 4px; cursor: pointer;">🗑️ Удалить</button>
                    </div>
                ` : ''}
            </div>
        </div>
        <div class="post-content">
            ${escapeHtml(post.content)}
        </div>
        <div class="post-stats">
            <button class="like-btn" data-post-id="${post.id}">
                ❤️ ${post.likesCount || 0}
            </button>
        </div>
    `;
    
    const likeBtn = container.querySelector('.like-btn');
    if (likeBtn && token) {
        likeBtn.replaceWith(likeBtn.cloneNode(true));
        const newLikeBtn = container.querySelector('.like-btn');
        
        newLikeBtn.addEventListener('click', async () => {
            try {
                const updated = await postsApi.like(post.id);
                newLikeBtn.innerHTML = `❤️ ${updated.likesCount || 0}`;
            } catch (error) {
                console.error('Ошибка лайка:', error);
            }
        });
    }
    
    const deleteBtn = document.getElementById('delete-post-btn');
    if (deleteBtn) {
        deleteBtn.addEventListener('click', async () => {
            if (confirm('Удалить пост безвозвратно?')) {
                try {
                    await postsApi.delete(post.id);
                    window.location.href = 'index.html';
                } catch (error) {
                    showError('Не удалось удалить пост');
                }
            }
        });
    }
    
    const editBtn = document.getElementById('edit-post-btn');
    if (editBtn) {
        editBtn.addEventListener('click', () => {
            showEditForm(post);
        });
    }

    const commentForm = document.getElementById('comment-form');
    if (commentForm && token) {
        commentForm.classList.remove('hidden');
    }
}

function showEditForm(post) {
    const container = document.getElementById('post-detail');
    
    container.innerHTML = `
        <div class="edit-form" style="background: white; padding: 2rem; border-radius: 8px;">
            <h3>✏️ Редактировать пост</h3>
            <input type="text" id="edit-title" value="${escapeHtml(post.title)}" style="width: 100%; padding: 0.5rem; margin-bottom: 1rem; border: 1px solid #ddd; border-radius: 4px;">
            <textarea id="edit-content" rows="8" style="width: 100%; padding: 0.5rem; margin-bottom: 1rem; border: 1px solid #ddd; border-radius: 4px; font-family: inherit;">${escapeHtml(post.content)}</textarea>
            <div style="display: flex; gap: 1rem;">
                <button id="save-edit" style="background: #007bff; color: white; border: none; padding: 0.5rem 1rem; border-radius: 4px; cursor: pointer;">Сохранить</button>
                <button id="cancel-edit" style="background: #6c757d; color: white; border: none; padding: 0.5rem 1rem; border-radius: 4px; cursor: pointer;">Отмена</button>
            </div>
        </div>
    `;
    
    document.getElementById('save-edit').addEventListener('click', async () => {
        const newTitle = document.getElementById('edit-title').value.trim();
        const newContent = document.getElementById('edit-content').value.trim();
        
        if (!newTitle || !newContent) {
            alert('Заполните все поля');
            return;
        }
        
        try {
            await postsApi.update(post.id, newTitle, newContent);
            loadPost();
        } catch (error) {
            showError('Не удалось обновить пост');
        }
    });
    
    document.getElementById('cancel-edit').addEventListener('click', () => {
        loadPost(); 
    });
}

async function loadComments(page = 1) {
    commentsPage = page;
    const container = document.getElementById('comments-list');
    
    if (!container) return;
    
    container.innerHTML = '<div class="loading">Загрузка комментариев...</div>';
    
    try {
        const data = await commentsApi.getByPost(currentPostId, page, 10);
        commentsTotalPages = Math.ceil(data.totalCount / 10);
        
        renderComments(data.items);
        renderCommentsPagination();
    } catch (error) {
        container.innerHTML = '<p>Нет комментариев</p>';
    }
}

function renderComments(comments) {
    const container = document.getElementById('comments-list');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    
    if (!container) return;
    
    if (!comments.length) {
        container.innerHTML = '<p>Нет комментариев. Будьте первым!</p>';
        return;
    }

    const postAuthorId = window.currentPostAuthorId; 
    
    container.innerHTML = comments.map(comment => {
        const canDelete = currentUser.id === comment.userId || currentUser.id === postAuthorId;
        
        return `
        <div class="comment" data-comment-id="${comment.id}">
            <div class="comment-author">
                <img class="comment-avatar" src="${comment.authorAvatar ? `http://localhost:5077${comment.authorAvatar}` : '/frontend/images/default-avatar.png'}" style="width: 24px; height: 24px; border-radius: 50%; object-fit: cover; border: 1px solid #007bff; margin-right: 8px; vertical-align: middle;">
                ${comment.authorName || comment.author?.userName || 'Unknown'}
                ${canDelete ? `
                    <button class="delete-comment-btn" data-id="${comment.id}" style="background: none; border: none; color: #dc3545; cursor: pointer; font-size: 0.8rem; margin-left: 10px;">🗑️ Удалить</button>
                ` : ''}
            </div>
            <div class="comment-date">${formatDate(comment.createdAt)}</div>
            <div class="comment-content">${escapeHtml(comment.text)}</div>
        </div>
    `}).join('');

    document.querySelectorAll('.delete-comment-btn').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.stopPropagation();
            const commentId = parseInt(btn.dataset.id);
            if (confirm('Удалить комментарий?')) {
                try {
                    await commentsApi.delete(commentId);
                    loadComments(commentsPage);
                } catch (error) {
                    alert('Ошибка: ' + error.message);
                }
            }
        });
    });    
}

function renderCommentsPagination() {
    const container = document.getElementById('comments-pagination');
    if (!container) return;
    
    if (commentsTotalPages <= 1) {
        container.innerHTML = '';
        return;
    }
    
    let buttons = '';
    for (let i = 1; i <= commentsTotalPages; i++) {
        buttons += `<button class="${i === commentsPage ? 'active' : ''}" data-page="${i}" style="padding: 0.5rem 1rem; margin: 0 0.25rem; border: 1px solid #ddd; background: ${i === commentsPage ? '#007bff' : 'white'}; color: ${i === commentsPage ? 'white' : '#333'}; cursor: pointer; border-radius: 4px;">${i}</button>`;
    }
    
    container.innerHTML = buttons;
    
    container.querySelectorAll('button').forEach(btn => {
        btn.addEventListener('click', () => {
            loadComments(parseInt(btn.dataset.page));
        });
    });
}

const submitBtn = document.getElementById('submit-comment');
if (submitBtn) {
    submitBtn.addEventListener('click', async () => {
        const textarea = document.getElementById('comment-text');
        const text = textarea?.value.trim();
        
        if (!text) {
            alert('Напишите комментарий');
            return;
        }
        
        try {
            await commentsApi.create(currentPostId, text);
            if (textarea) textarea.value = '';
            loadComments(1);
        } catch (error) {
            showError(error.message);
        }
    });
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

if (document.getElementById('post-detail')) {
    loadPost();
}