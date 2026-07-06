let profileUserId = null;
let currentTab = 'posts';
let profileCurrentPage = 1;

async function loadProfile() {
    const urlParams = new URLSearchParams(window.location.search);
    const userId = urlParams.get('userId');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    
    profileUserId = userId && userId !== 'me' ? parseInt(userId) : currentUser.id;
    
    if (!profileUserId) {
        window.location.href = 'login.html';
        return;
    }
    
    try {
        const profile = await userApi.getProfile(profileUserId);
        renderProfile(profile);

        const isOwnProfile = profileUserId === currentUser.id;
        const avatarControls = document.getElementById('avatar-controls');
        if (avatarControls) {
            avatarControls.classList.toggle('hidden', !isOwnProfile);
        }

        loadTabContent('posts');
    } catch (error) {
        showError(error.message);
    }
}

function renderProfile(profile) {
    document.getElementById('profile-username').textContent = profile.username;
    document.getElementById('profile-avatar').src = profile.avatarPath 
        ? `http://localhost:5077${profile.avatarPath}` 
        : '/frontend/images/default-avatar.png';
    document.getElementById('followers-count').textContent = profile.followersCount;
    document.getElementById('following-count').textContent = profile.followingCount;
    
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    const isOwnProfile = profileUserId === currentUser.id;
    
    const followBtn = document.getElementById('follow-profile-btn');
    if (!isOwnProfile && followBtn) {
        followBtn.classList.remove('hidden');
        followBtn.textContent = profile.isFollowing ? 'Отписаться' : 'Подписаться';
        followBtn.dataset.following = profile.isFollowing;
        
        followBtn.onclick = async () => {
            const isFollowing = followBtn.dataset.following === 'true';
            try {
                if (isFollowing) {
                    await subscriptionApi.unfollow(profileUserId);
                    followBtn.textContent = 'Подписаться';
                    followBtn.dataset.following = 'false';
                } else {
                    await subscriptionApi.follow(profileUserId);
                    followBtn.textContent = 'Отписаться';
                    followBtn.dataset.following = 'true';
                }
                loadProfile();
            } catch (error) {
                alert('Ошибка: ' + error.message);
            }
        };
    }
}

async function loadTabContent(tab, page = 1) {
    currentTab = tab;
    profileCurrentPage = page;
    
    const postsContainer = document.getElementById('posts-list');
    const usersContainer = document.getElementById('users-list');
    const postsPagination = document.getElementById('posts-pagination');

    const isPostsTab = tab === 'posts';
    
    postsContainer.classList.toggle('hidden', !isPostsTab);
    usersContainer.classList.toggle('hidden', isPostsTab);

    if (postsPagination) {
        postsPagination.classList.toggle('hidden', !isPostsTab);
    }
    
    if (isPostsTab) {
        await loadUserPosts(page);
    } else if (tab === 'followers') {
        await loadUsersList('followers', page);
    } else if (tab === 'following') {
        await loadUsersList('following', page);
    }
}

async function loadUserPosts(page = 1) {
    const container = document.getElementById('posts-list');
    container.innerHTML = '<div class="loading">Загрузка постов...</div>';
    
    try {
        const data = await postsApi.getByUser(profileUserId, page, 10);
        renderPosts(data.items);
        renderPostsPagination(data.page, Math.ceil(data.totalCount / 10));
    } catch (error) {
        container.innerHTML = '<p>Ошибка загрузки постов</p>';
    }
}

function renderPostsPagination(profileCurrentPage, totalPages) {
    const container = document.getElementById('posts-pagination');
    if (!container) return;
    
    if (totalPages <= 1) {
        container.innerHTML = '';
        return;
    }
    
    let buttons = '';
    for (let i = 1; i <= totalPages; i++) {
        buttons += `<button class="${i === profileCurrentPage ? 'active' : ''}" data-page="${i}">${i}</button>`;
    }
    
    container.innerHTML = buttons;
    container.querySelectorAll('button').forEach(btn => {
        btn.addEventListener('click', () => {
            loadUserPosts(parseInt(btn.dataset.page));
        });
    });
}

async function loadUsersList(type, page = 1) {
    const container = document.getElementById('users-list');
    container.innerHTML = '<div class="loading">Загрузка...</div>';
    
    try {
        let data;
        if (type === 'followers') {
            data = await subscriptionApi.getFollowersList(profileUserId, page, 20);
        } else {
            data = await subscriptionApi.getFollowingList(profileUserId, page, 20);
        }
        renderUsersList(data);
    } catch (error) {
        console.error('Ошибка загрузки списка', error);
        container.innerHTML = '<p>Ошибка загрузки</p>';
    }
}

function renderUsersList(users) {
    const container = document.getElementById('users-list');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');
    
    if (!users.length) {
        container.innerHTML = '<p>Нет пользователей</p>';
        return;
    }
    
    container.innerHTML = users.map(user => `
        <div class="user-card">
            <img class="user-avatar-small" src="${user.avatarPath ? `http://localhost:5077${user.avatarPath}` : '/frontend/images/default-avatar.png'}">
            <a href="profile.html?userId=${user.id}" class="user-name">${user.username}</a>
            ${currentUser.id !== user.id ? `
                <button class="follow-btn-small" data-author-id="${user.id}" data-following="${user.isFollowing}">
                    ${user.isFollowing ? 'Отписаться' : 'Подписаться'}
                </button>
            ` : ''}
        </div>
    `).join('');
    
    document.querySelectorAll('.follow-btn-small').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.stopPropagation();
            const authorId = parseInt(btn.dataset.authorId);
            const isFollowing = btn.dataset.following === 'true';
            
            try {
                if (isFollowing) {
                    await subscriptionApi.unfollow(authorId);
                    btn.textContent = 'Подписаться';
                    btn.dataset.following = 'false';
                } else {
                    await subscriptionApi.follow(authorId);
                    btn.textContent = 'Отписаться';
                    btn.dataset.following = 'true';
                }
                if (profileUserId === authorId) {
                    loadProfile();
                }
            } catch (error) {
                alert('Ошибка: ' + error.message);
            }
        });
    });
}

function initProfileAvatar() {
    const avatarInput = document.getElementById('avatar-input');
    const uploadBtn = document.getElementById('upload-avatar-btn');
    const deleteBtn = document.getElementById('delete-avatar-btn');
    
    if (uploadBtn && avatarInput) {
        uploadBtn.onclick = () => avatarInput.click();
        avatarInput.onchange = async (e) => {
            const file = e.target.files[0];
            if (!file) return;
            try {
                const avatarPath = await uploadAvatar(file);
                updateAvatarUI(avatarPath);
                document.getElementById('profile-avatar').src = `http://localhost:5077${avatarPath}`;
                alert('Аватар обновлён!');
            } catch (error) {
                alert(error.message);
            }
        };
    }
    
    if (deleteBtn) {
        deleteBtn.onclick = async () => {
            if (confirm('Удалить аватар?')) {
                try {
                    await deleteAvatar();
                    updateAvatarUI(null);
                    document.getElementById('profile-avatar').src = '/frontend/images/default-avatar.png';
                    alert('Аватар удалён');
                } catch (error) {
                    alert(error.message);
                }
            }
        };
    }
}

if (document.getElementById('profile-username')) {
    loadProfile();
    initProfileAvatar();
    
    document.getElementById('posts-tab')?.addEventListener('click', () => {
        document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
        document.getElementById('posts-tab').classList.add('active');
        loadTabContent('posts');
    });

    document.getElementById('followers-tab')?.addEventListener('click', () => {
        document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
        document.getElementById('followers-tab').classList.add('active');
        loadTabContent('followers');
    });

    document.getElementById('following-tab')?.addEventListener('click', () => {
        document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
        document.getElementById('following-tab').classList.add('active');
        loadTabContent('following');
    });
}