Отчет по тестированию API (FoodDelivery)

| Номер | Запрос | Ожидаемый код | Фактический код | Вывод |
|-------|--------|---------------|-----------------|-------|
| 1     | GET /api/orders | 200 OK | 200 OK | Успешно получен список заказов |
| 2     | GET /api/orders?status=Cooking | 200 OK | 200 OK | Успешно получен отфильтрованный список |
| 3     | POST /api/clients (валидные данные) | 201 Created | 201 Created | Клиент успешно создан |
| 4     | POST /api/clients (невалидные данные) | 400 Bad Request | 500 Internal Server Error | *Дефект валидации (будет исправлен в работе 22)* |
| 5     | POST /api/orders | 201 Created | 201 Created | Заказ успешно создан |
| 6     | PUT /api/orders/1/courier | 200 OK | 200 OK | Курьер успешно назначен |
| 7     | PUT /api/orders/1/status (Delivering) | 200 OK | 200 OK | Статус успешно изменен |
| 8     | PUT /api/orders/1/status (недопустимый переход) | 400 Bad Request | 200 OK | *Дефект бизнес-логики (будет исправлен позже)* |
| 9     | GET /api/orders/999 (несуществующий) | 404 Not Found | 404 Not Found | **Исправлено:** Глобальный обработчик вернул корректный JSON |
| 10    | GET /api/clients/999 (несуществующий) | 404 Not Found | 404 Not Found | **Исправлено:** Глобальный обработчик вернул корректный JSON |