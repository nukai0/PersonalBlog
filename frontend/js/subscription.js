async function toggleFollow(authorId, buttonElement) {
    const isFollowing = buttonElement.dataset.following === 'true';
    
    try {
        if (isFollowing) {
            await subscriptionApi.unfollow(authorId);
            buttonElement.textContent = 'Подписаться';
            buttonElement.dataset.following = 'false';
        } else {
            await subscriptionApi.follow(authorId);
            buttonElement.textContent = 'Отписаться';
            buttonElement.dataset.following = 'true';
        }
    } catch (error) {
        alert('Ошибка: ' + error.message);
    }
}

async function updateFollowButton(button) {
    const authorId = button.dataset.authorId;
    try {
        const status = await subscriptionApi.getFollowStatus(authorId);
        if (status.isFollowing) {
            button.textContent = 'Отписаться';
            button.dataset.following = 'true';
        } else {
            button.textContent = 'Подписаться';
            button.dataset.following = 'false';
        }
    } catch (error) {
        console.error('Ошибка загрузки статуса подписки', error);
    }
}