# KitobX

KitobX — платформа для поиска, продажи, обмена и передачи книг.

## Запуск через Docker

Нужны Docker Desktop и Docker Compose.

1. Открой терминал в папке `KitobX`.
2. Скопируй `.env.example` в `.env`. Заполни `POSTGRES_PASSWORD`, `ADMIN_PASSWORD` (заглавные и строчные буквы, цифры и спецсимвол) и `JWT_KEY` (случайный ключ длиной не менее 32 байт).
3. Запусти:

```bash
docker compose up --build
```

После сборки:
- Frontend: http://localhost:3001
- Swagger API: http://localhost:5001/swagger
- API: http://localhost:5001/api
- PostgreSQL: localhost:5433

Остановить контейнеры:

```bash
docker compose down
```

Остановить и удалить также данные PostgreSQL:

```bash
docker compose down -v
```

Внимание: команда `down -v` удаляет том с базой данных.

## Локальный запуск без Docker

### Backend

Скопируй `backend/WebApi/appsettings.example.json` в `backend/WebApi/appsettings.json` и заполни настройки подключения, пароль администратора и ключ JWT. При запуске без Docker используется локальная база PostgreSQL.

```bash
cd backend
dotnet restore KitobX.slnx
dotnet run --project WebApi
```

Локальный API по умолчанию должен быть доступен на `http://localhost:5000` (проверь launchSettings.json).

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Vite проксирует `/api` на `http://localhost:5000`.

## Демо-контент

Если API ещё не содержит книг или объявлений, интерфейс показывает демонстрационные карточки. Они помечены как примеры и не являются реальными предложениями пользователей. Демонстрационные карточки нельзя опубликовать. Свою книгу можно добавить прямо в форме объявления.

## Восстановление пароля

В Docker Compose добавьте параметры из .env.example в локальный .env рядом с docker-compose.yml. Сохраните существующие параметры базы и JWT. При прямом запуске .NET задайте переменные из правого столбца в окружении процесса API. После изменений перезапустите API.

| Docker Compose | .NET |
| --- | --- |
| CLIENT_URL | ClientUrl |
| SMTP_HOST | Smtp__Host |
| SMTP_PORT | Smtp__Port |
| SMTP_FROM | Smtp__From |
| SMTP_USER | Smtp__User |
| SMTP_PASSWORD | Smtp__Password |

Для писем задайте полную базовую ссылку на фронтенд в ClientUrl, адрес отправителя и параметры SMTP с STARTTLS на порту 587. Вне localhost используйте HTTPS. Ссылка одноразовая, срок действия 30 минут. После смены пароля старые сеансы отзываются. В Docker сохраняйте ключи ASP.NET Data Protection между пересозданиями контейнера, иначе ранее выданные ссылки перестанут работать.

Для проверки без SMTP только в Development можно задать Smtp__Pickup с путём к закрытой папке вне wwwroot. В этом режиме письма сохраняются локально. Не используйте его на рабочем сервере.

### Локальный запуск в Windows

При старте API читает локальные настройки из %LOCALAPPDATA%\KitobX\auth.json, если папка существует. Эти настройки имеют приоритет над appsettings.json. Секреты не добавляйте в проект. Для Gmail с включённой двухэтапной аутентификацией задайте Smtp:Host равным smtp.gmail.com, порт 587, а в Smtp:User и Smtp:From укажите адрес отправителя. В папке backend/WebApi запустите:

```powershell
dotnet run -- --configure-mail
```

Введите только пароль приложения Google. Он сохраняется в файле mail.protected рядом с локальными настройками через ASP.NET Data Protection. Настраивайте и запускайте API под одним пользователем Windows из одной папки. При отзыве пароля в Google удалите локальный mail.protected или замените его повторным запуском команды.
