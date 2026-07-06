if (document.getElementById('login-form')) {
    const form = document.getElementById('login-form');
    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        
        const email = document.getElementById('email').value;
        const password = document.getElementById('password').value;
        
        try {
            const data = await authApi.login(email, password);
            // Сохраняем токен и получаем полные данные пользователя
            localStorage.setItem('token', data.token);
            const fullUser = await userApi.getMe();
            localStorage.setItem('user', JSON.stringify(fullUser));

            // Переходим на главную
            window.location.href = 'index.html';
        } catch (error) {
            document.getElementById('error-message').textContent = error.message;
        }
    });
}

if (document.getElementById('register-form')) {
    const form = document.getElementById('register-form');
    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        const username = document.getElementById('username').value;
        const email = document.getElementById('email').value;
        const password = document.getElementById('password').value;
        
        try {
            const data = await authApi.register(username, email, password);
            // Сохраняем токен и получаем полные данные пользователя
            localStorage.setItem('token', data.token);
            const fullUser = await userApi.getMe();
            localStorage.setItem('user', JSON.stringify(fullUser));
            // Переходим на главную
            window.location.href = 'index.html';
        } catch (error) {
            document.getElementById('error-message').textContent = error.message;
        }
    });
}

function updateAuthNav() {
    const token = localStorage.getItem('token');
    const authNav = document.getElementById('auth-nav');
    
    if (!authNav) return;
    
    if (token) {
        const user = JSON.parse(localStorage.getItem('user') || '{}');
        authNav.innerHTML = `
            <div style="display: flex; align-items: center; gap: 15px;">
                <div id="notification-bell-container" style="position: relative; cursor: pointer;">
                    <div id="notification-bell" style="font-size: 1.5rem; line-height: 1;">
                        🔔
                        <span id="notification-badge" class="notification-badge hidden">0</span>
                    </div>
                    <div id="notifications-dropdown" class="notifications-dropdown hidden">
                        <div id="notifications-list" class="notifications-list"></div>
                    </div>
                </div>

                <div style="display: flex; flex-direction: column; align-items: center;">
                    <div id="avatar-container" style="cursor: pointer; margin: 0; padding: 0; line-height: 0; height: 40px">
                        <img id="user-avatar" class="user-avatar" src="${user.avatarPath ? `http://localhost:5077${user.avatarPath}` : '/frontend/images/default-avatar.png'}">
                    </div>
                    <span style="font-size: 0.85rem; color: #333; font-weight: 500;">${user.username || user.userName || ''}</span>
                </div>

                <button id="logout-btn" style="background: none; border: none; color: #dc3545; cursor: pointer; font-size: 0.9rem;">Выйти</button>
            </div>
        `;

        document.getElementById('avatar-container').onclick = () => {
            window.location.href = `profile.html?userId=${user.id}`;
        };

        document.getElementById('logout-btn').onclick = () => {
            localStorage.removeItem('token');
            localStorage.removeItem('user');
            window.location.href = 'index.html';
        };

        if (typeof initNotifications === 'function') {
            initNotifications();
        }
        
    } else {
        authNav.innerHTML = `
            <a href="login.html" class="nav-link">Вход</a>
            <a href="register.html" class="nav-link">Регистрация</a>
        `;
    }
}