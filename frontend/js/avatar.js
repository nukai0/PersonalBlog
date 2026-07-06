async function uploadAvatar(file) {
    const formData = new FormData();
    formData.append('file', file);
    
    const token = localStorage.getItem('token');
    const response = await fetch('http://localhost:5077/api/user/uploadAvatar', {
        method: 'POST',
        headers: {
            'Authorization': `Bearer ${token}`
        },
        body: formData
    });
    
    if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Ошибка загрузки');
    }
    
    const data = await response.json();
    return data.avatarPath;
}

async function deleteAvatar() {
    const token = localStorage.getItem('token');
    const response = await fetch('http://localhost:5077/api/user/deleteAvatar', {
        method: 'DELETE',
        headers: {
            'Authorization': `Bearer ${token}`
        }
    });
    
    if (!response.ok) {
        throw new Error('Ошибка удаления');
    }
}

function updateAvatarUI(avatarPath) {
    const avatarImg = document.getElementById('user-avatar');
    if (avatarImg) {
        if (avatarPath) {
            avatarImg.src = `http://localhost:5077${avatarPath}`;
        } else {
            avatarImg.src = '/frontend/images/default-avatar.png';
        }
    }
    
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    user.avatarPath = avatarPath;
    localStorage.setItem('user', JSON.stringify(user));
}

async function handleAvatarUpload(e) {
    const file = e.target.files[0];
    if (!file) return;
    
    try {
        const avatarPath = await uploadAvatar(file);
        updateAvatarUI(avatarPath);
        document.getElementById('avatar-menu').classList.add('hidden');
        alert('Аватар обновлён!');
    } catch (error) {
        alert(error.message);
    }
}

async function handleAvatarDelete() {
    if (!confirm('Удалить аватар?')) return;
    
    try {
        await deleteAvatar();
        updateAvatarUI(null);
        document.getElementById('avatar-menu').classList.add('hidden');
        alert('Аватар удалён');
    } catch (error) {
        alert(error.message);
    }
}