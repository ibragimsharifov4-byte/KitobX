# KitobX

KitobX — платформа для поиска, продажи, обмена и передачи книг.

## Запуск через Docker

Нужны Docker Desktop и Docker Compose.

Из каталога KitobX скопируйте .env.example в .env только при первой настройке. Установите POSTGRES_PASSWORD, ADMIN_EMAIL, ADMIN_PASSWORD (разный регистр, цифры и спецсимвол), JWT_KEY (случайный ключ от 32 байт) и CLIENT_URL. Не заменяйте существующие ключи и пароли при обновлении. До запуска на существующей базе прочитайте раздел о миграциях.

```powershell
docker compose config --quiet
docker compose up -d --build
docker compose ps
```

В Development откройте [сайт](http://localhost:3001), [Swagger](http://localhost:5001/swagger) или [проверку API и БД](http://localhost:5001/health). PostgreSQL доступен на localhost:5433. Порты меняются в .env. Для остановки используйте `docker compose stop`. Сохраняйте тома БД, загрузок и ключей.

## Локальная разработка

Нужны .NET SDK 10, PostgreSQL 17, Node.js 22 с npm и для миграций dotnet-ef. В двух терминалах начните в KitobX. В первом задайте переменные среды ConnectionStrings__Default (строка Npgsql с локальным портом 5432 или 5433 для Compose), Jwt__Key, Jwt__Issuer, Jwt__Audience, Admin__Email, Admin__Password и ClientUrl=http://localhost:3000. Файл .env читает Compose. Проверьте также локальные настройки Windows ниже.

```powershell
cd backend
dotnet restore KitobX.slnx
dotnet build KitobX.slnx -c Release
dotnet run --project WebApi
```

Во втором терминале выполните

```powershell
cd frontend
npm ci
npm run build
npm run dev
```

Откройте [Vite](http://localhost:3000). API слушает порт 5000. Клиент и API обновляйте вместе. Сохранены старые маршруты /api и добавлены /api/v1.

## Миграции

Для новой пустой базы API применяет миграции при первом старте. Отсутствие истории EF считается первым запуском. Не подключайте существующую базу без истории до ручной сверки схемы. Для существующей базы с историей оставьте ApplyMigrations выключенным. Сделайте резервную копию, проверьте её восстановление, остановите запись и выполните backend/Infrastructure/Data/CheckDuplicates.sql на целевой БД. Если есть дубликаты, остановитесь для ручной проверки. Миграция MarketplaceIndexes добавляет уникальные индексы и индекс сообщений, данные автоматически не объединяет.

Сначала проверьте обновление на копии. Из backend при явно заданном подключении к выбранной базе выполните

```powershell
dotnet ef migrations list --project Infrastructure --startup-project WebApi -- --environment Development
dotnet ef database update --project Infrastructure --startup-project WebApi -- --environment Development
```

## Тесты

Из backend запустите отдельную временную PostgreSQL для интеграционных тестов. Порт 15439 и база kitobx_tests зарезервированы для них. Пароль в команде предназначен только для одноразового тестового окружения. При остановке содержимое tmpfs исчезнет. Если контейнер уже запущен, пропустите первую команду.

```powershell
docker run -d --name kitobx-tests-53ad --tmpfs /var/lib/postgresql/data -p 127.0.0.1:15439:5432 -e POSTGRES_DB=kitobx_tests -e POSTGRES_PASSWORD=OnlyEphemeralQA53ad postgres:17-alpine
docker exec kitobx-tests-53ad pg_isready -U postgres
dotnet test KitobX.slnx -c Release
```

Дождитесь готовности PostgreSQL перед dotnet test. Отдельно без базы можно выполнить `dotnet test KitobX.UnitTests`.

## Production

Задайте реальный HTTPS-адрес CLIENT_URL и отдельные секреты. Настройте внешний TLS-прокси к локальному порту клиента, резервное копирование томов и SMTP. Используйте современный Docker Compose с поддержкой !reset. Из KitobX после проверки миграций выполните

```powershell
docker compose -f docker-compose.yml -f docker-compose.production.yml config --quiet
docker compose -f docker-compose.yml -f docker-compose.production.yml up -d --build
```

В этом режиме БД и API не публикуют порты на хосте, Swagger выключен. Проверьте вход, загрузку фото и восстановление пароля через свой домен. Планировщик отправляет внутренние напоминания в 09:00 по Душанбе.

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
