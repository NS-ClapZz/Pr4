# GmwogShop API

Базовый адрес при локальном запуске: `http://localhost:5214`
Документация Swagger: `http://localhost:5214/swagger`

## Основные маршруты

- `POST /api/auth/register` — регистрация (логин, пароль, повтор пароля)
- `POST /api/auth/login` — вход, возвращает JWT-токен
- `GET /api/goods` — список товаров (search, categoryId, minPrice, maxPrice)
- `GET /api/goods/{id}` — карточка товара и отзывы
- `POST /api/goods`, `PUT /api/goods/{id}` — добавление и изменение товара (Admin)
- `PATCH /api/goods/{id}/stock`, `PATCH /api/goods/{id}/active` — остаток и доступность (Admin)
- `GET /api/categories`, `POST /api/categories`, `PUT /api/categories/{id}` — категории
- `GET /api/cart`, `POST /api/cart`, `PUT /api/cart/{id}`, `DELETE /api/cart/{id}` — корзина
- `GET /api/wish`, `POST /api/wish/{goodId}`, `DELETE /api/wish/{goodId}` — избранное
- `GET /api/pvz`, `POST /api/pvz`, `PUT /api/pvz/{id}` — пункты выдачи
- `POST /api/orders` — оформление заказа (покупка товара или корзины)
- `GET /api/orders/my?sort=desc|asc` — история заказов пользователя
- `GET /api/orders/all`, `PATCH /api/orders/{id}/state` — управление заказами (Admin)
- `POST /api/reviews` — добавление отзыва и оценки (1..5)
- `GET /api/reviews/all`, `DELETE /api/reviews/{id}` — модерация отзывов (Admin)

## Тестовые учетные записи

- Администратор: `admin` / `admin123`
- Покупатель: `user` / `user123`
