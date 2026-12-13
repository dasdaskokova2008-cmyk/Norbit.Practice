# HTTP

[Коллекция запросов для Postman](HTTP.postman_collection.json)

## 1. Курсы валют

По GET-запросу к API Банка России получила курсы валют за 14 января 2025 года в формате XML.

![GET — курсы валют за 14 января 2025 года](screenshots/01-currency-rates.png)

## 2. Создание сотрудников и получение списка

При проверке `dummy.restapiexample.com` перенаправлял запросы `POST /api/v1/create` и `GET /api/v1/employees` на страницу хостинга с сообщением «Account Suspended». Статус `200 OK` относится к этой HTML-странице. Создать сотрудников и получить список не удалось.

![POST — запрос на создание сотрудника и ответ хостинга](screenshots/02-create-employee.png)
