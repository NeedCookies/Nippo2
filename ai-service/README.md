# Nippo2 AI Service

> Python-сервис для генерации вопросов проверки знаний с использованием LLM и RAG.

## Обзор

AI Service — автономный REST API, который:
- Генерирует вопросы для устной проверки знаний ученика
- Использует RAG (Retrieval-Augmented Generation) для качественных вопросов
- Интегрируется с Ollama (локальные LLM модели)

## Архитектура

```
┌──────────────┐     ┌─────────────────┐     ┌─────────────┐
│  .NET API    │──────▶│   AI Service    │──────▶│   Ollama   │
│  (ASP.NET)   │       │   (FastAPI)     │       │  (Qwen3)   │
└──────────────┘       └────────┬────────┘       └─────────────┘
                               │
                               ▼
                        ┌─────────────┐
                        │  ChromaDB   │
                        │  (RAG)      │
                        └─────────────┘
```

## Быстрый старт

### 1. Запуск через Docker

```bash
docker compose -f docker-compose.dev.yml up -d ai-service
```

### 2. Проверка здоровья

```bash
curl http://localhost:8001/api/v1/health
```

Ответ:
```json
{
  "status": "healthy",
  "ollama_connected": true,
  "chromadb_connected": true
}
```

### 3. Генерация вопросов

```bash
curl -X POST http://localhost:8001/api/v1/generate-questions \
  -H "Content-Type: application/json" \
  -d '{
    "question_text": "Что такое полиморфизм в ООП?",
    "student_answer": "Полиморфизм позволяет объектам разных классов иметь одинаковый интерфейс. Это значит, что можно вызывать одни и те же методы у разных объектов.",
    "count": 3,
    "difficulty": "medium"
  }'
```

Ответ:
```json
{
  "session_id": "abc123",
  "questions": [
    {
      "text": "Объясни разницу между полиморфизмом подтипов и параметрическим полиморфизмом",
      "expected_keywords": ["наследование", "обобщения", "шаблоны"],
      "difficulty": "medium",
      "focus_area": "теоретический"
    }
  ]
}
```

## API Endpoints

| Метод | Endpoint | Описание |
|-------|----------|----------|
| `GET` | `/api/v1/health` | Проверка статуса сервиса |
| `POST` | `/api/v1/generate-questions` | Генерация вопросов |
| `POST` | `/api/v1/index-lessons` | Индексация уроков в ChromaDB |
| `DELETE` | `/api/v1/index-lessons/{course_id}` | Удаление индекса курса |

## Конфигурация

| Переменная | По умолчанию | Описание |
|------------|--------------|----------|
| `OLLAMA_HOST` | `http://localhost:11434` | URL Ollama API |
| `MODEL_NAME` | `qwen3:8b` | Модель для генерации |
| `EMBEDDING_MODEL` | `mxbai-embed-large` | Модель для эмбеддингов |
| `CHROMADB_HOST` | `localhost` | Хост ChromaDB |
| `CHROMADB_PORT` | `8000` | Порт ChromaDB |
| `LOG_LEVEL` | `INFO` | Уровень логирования |

## Структура проекта

```
ai-service/
├── Dockerfile
├── requirements.txt
├── src/
│   ├── main.py              # FastAPI приложение
│   ├── config.py            # Настройки
│   ├── models/
│   │   ├── requests.py      # Pydantic модели запросов
│   │   └── responses.py     # Pydantic модели ответов
│   ├── services/
│   │   ├── ollama_service.py      # Интеграция с Ollama
│   │   ├── chromadb_service.py    # ChromaDB операции
│   │   └── question_generator.py  # Логика генерации
│   └── prompts/
│       └── question_prompts.py   # Промпты для LLM
└── tests/
```

## Промпты

Системный промпт настроен на генерацию вопросов, которые:
- Проверяют понимание, а не заучивание
- Связаны с ответом ученика (углубление темы)
- Включают "подводные камни" и типичные ошибки
- Требуют развёрнутого ответа (не "да/нет")

> Подробнее: [Сессия проверки знаний](../../docs/features/verification-session.md)

## RAG Pipeline

1. **Индексация**: Тексты уроков чанкуются и сохраняются в ChromaDB
2. **Retrieval**: При генерации находится релевантный контекст
3. **Generation**: LLM генерирует вопросы с учётом контекста

## Разработка

### Локальный запуск (без Docker)

```bash
cd ai-service
pip install -r requirements.txt
uvicorn src.main:app --reload --port 8000
```

### Тестирование

```bash
curl -X POST http://localhost:8000/api/v1/generate-questions \
  -H "Content-Type: application/json" \
  -d '{"question_text": "...", "student_answer": "...", "count": 3}'
```

## Требования

- Python 3.12+
- Ollama с моделью qwen3:8b
- ChromaDB (через Docker или отдельно)
