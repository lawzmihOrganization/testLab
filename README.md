# AlertLab

Учебный API: принимает сообщения об ошибках и хранит их в PostgreSQL.

## Запуск

```bash
cp .env.example .env   # задайте пароль
docker compose up -d --build
curl http://localhost:8085/health
```

## API

- `GET /health` — проверка, что сервис работает
- `GET /alerts` — последние 50 сообщений
- `POST /alerts` — `{"level": "error", "message": "текст"}` (level: info, warning, error)

## Тесты

```bash
dotnet test
```
