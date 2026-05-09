# CraftsShop API

ASP.NET Core Minimal API для управления товарами для творчества.

## Технологии
- .NET 8.0
- Entity Framework Core + SQLite
- Docker

## API Endpoints
- `GET /api/products` - получить список товаров
- `GET /api/config` - получить конфигурацию
- `POST /api/products` - добавить товар

## Запуск через Docker
```bash
docker-compose up -d