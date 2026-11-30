# Отчет по тестированию API

Тестирование проводилось с использованием Apache JMeter / Postman (выбери нужное).
Базовый URL: `http://localhost:5000/api`

## Коллекция запросов

| ID | Метод | Endpoint | Описание | Ожидаемый код | Статус |
|---|---|---|---|---|---|
| API-01 | GET | `/blogers` | Получение списка всех блогеров | 200 OK | PASSED |
| API-02 | GET | `/blogers/1` | Получение существующего блогера | 200 OK | PASSED |
| API-03 | GET | `/blogers/999` | Получение несуществующего блогера | 404 Not Found | PASSED |
| API-04 | POST | `/blogers` | Создание блогера (валидные данные) | 200 OK | PASSED |
| API-05 | POST | `/blogers` | Создание с пустым ником (негативный) | 400 Bad Request | PASSED |

## Скриншоты выполнения

### GET запрос (успешный)
![API GET 200](screenshots/api_get_200.png)

№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№
### API-02: GET запрос по ID (успешный, 200 OK)
![API GET ID 200](screenshots/api_get_id_200.png)

### GET запрос (404 Not Found)
![API GET 404](screenshots/api_get_404.png)

### POST запрос (успешный)
![API POST 200](screenshots/api_post_200.png)


№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№№
### API-05: POST запрос (ошибка валидации, 400 Bad Request)
*Тело запроса: пустой nickname `"nickname": ""`*
![API POST 400](screenshots/api_post_400.png)