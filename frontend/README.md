# Frontend - React + TypeScript + Tailwind

## Архитектура (FSD)

## Запуск

```bash
# Установка зависимостей
npm install

# Запуск dev сервера
npm run dev

# Сборка production версии
npm run build

# Проверка типов
npm run type-check
```

## Переменные окружения

Создайте файл `.env` в корне frontend:

```env
VITE_API_URL=http://localhost:5000/api
```

Или используйте прокси (настроено в vite.config.ts):

```env
# VITE_API_URL=/api
```
