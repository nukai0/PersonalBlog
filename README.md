# 📝 Personal Blog

> Полнофункциональный блог-платформа на ASP.NET Core с авторизацией, подписками и поиском

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![Elasticsearch](https://img.shields.io/badge/Elasticsearch-8.x-005571?logo=elasticsearch)](https://www.elastic.co/)

## 🚀 О проекте

Этот проект — полноценный блог, который я разработал для портфолио. Он включает:

- ✅ Регистрация и авторизация (JWT)
- ✅ CRUD постов с лайками и комментариями
- ✅ Подписка на авторов
- ✅ Уведомления через API
- ✅ Полнотекстовый поиск (Elasticsearch)
- ✅ Аватарки пользователей
- ✅ Бесконечная прокрутка

## 🛠 Технологии

**Бэкенд:** ASP.NET Core 10, Entity Framework Core, PostgreSQL, Elasticsearch, JWT  
**Фронтенд:** Vanilla JS, CSS3, HTML5  
**Тесты:** xUnit, Moq, Npgsql

## 📸 Скриншоты

### Главная страница
![Главная](screenshots/main-page.png)

### Страница поста
![Пост](screenshots/post-page.png)

### Профиль пользователя
![Профиль](screenshots/profile-page.png)

### Уведомления
![Уведомления](screenshots/notifications.png)

## 📬 Контакты

- Telegram: [@skkmty](https://t.me/skkmty)
- Почта: m.sarichev1@gmail.com

## 📦 Запуск

```bash
# Клонировать репозиторий
git clone https://github.com/nukai0/PersonalBlog.git
cd PersonalBlog

# Настроить БД и запустить
cd backend
dotnet ef database update
dotnet run
