# AlertLab

Навчальний API: приймає повідомлення про помилки та зберігає їх у PostgreSQL.

## Запуск

```bash
cp .env.example .env   # задайте пароль
docker compose up -d --build
curl http://localhost:8085/health
```

## API

- `GET /health` — перевірка, що сервіс працює
- `GET /alerts` — останні 50 повідомлень
- `POST /alerts` — `{"level": "error", "message": "текст"}` (level: info, warning, error)

## Тести

```bash
dotnet test
```
