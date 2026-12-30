# KitobX — история изменений

## После 85359f0 · бронирование, подписки и обмен

- Добавлены подтверждение брони продавцом на 24 часа, отклонение, история, уведомления, переговоры о цене, встречные предложения и история цен. Исправлено закрытие активной брони при снятии объявления администратором.
- В интерфейсе появились раздел сделок, подписки на продавца и поисковые условия, лента подписок, очистка просмотров, подсказки, голосование за обмен 2–4 участников, статистика и CSV. Обработка обложки выполняется в браузере. ISBN остаётся необязательным.
- В чате добавлены поиск, цитирование, изменение и удаление своих сообщений. Проверка участника теперь обязательна также для администратора. Добавлены SignalR-события, удаление уведомлений, восстановление объявлений и журнал отдельных административных действий. Исправлены дубли ключей переводов.
- Добавлены PriceOffer, PriceChange, SavedSearch, ExchangeVote и Reservation.ApprovedAt. Новые миграции 20261229121722_MarketplaceTools, 20261229124500_ActivityEvents, 20261229130000_MarketAudit. Существующие миграции не менялись.
- Добавлены tesseract.js, языковые данные rus и eng, @playwright/test, eslint и eslint-plugin-react. Настроены локальная выдача OCR-ресурсов, проверки и CI. Нет новых обязательных переменных окружения.
- Release собран без ошибок и предупреждений. Прошли 203 модульных, 33 интеграционных теста (PostgreSQL Testcontainers), 4 проверки ISBN, ESLint, Vite и 2 сценария Playwright в Chrome. Конкурентный тест показал 1 успешную бронь и 99 конфликтов. Проверены обе конфигурации Compose. Стандартная сборка Docker остановлена после сетевых ошибок Microsoft Registry и NuGet. Отдельный стек с локальными результатами publish и Vite на прежних образах запущен, readiness 200, оба сценария браузера повторно прошли через Nginx.
- Ограничения и частичные реализации перечислены в [IMPLEMENTATION_PROGRESS.md](IMPLEMENTATION_PROGRESS.md). Маршруты описаны в [docs/API.md](docs/API.md). Рабочая база не мигрировалась.

<details>
<summary>Файлы обновления</summary>

- .github/workflows/ci.yml
- CHANGE_REPORT.md
- IMPLEMENTATION_PROGRESS.md
- README.md
- backend/Application/DTOs/Books/BookListingDtos.cs
- backend/Application/DTOs/MarketInputs.cs
- backend/Application/Tests/Integration/ApiTests.cs
- backend/Application/Tests/Unit/CycleTests.cs
- backend/Domain/Entities/Sales/Marketplace.cs
- backend/Domain/Entities/Sales/Reservation.cs
- backend/Infrastructure/Data/KitobXDbContext.cs
- backend/Infrastructure/Data/Migrations/20261229121722_MarketplaceTools.Designer.cs
- backend/Infrastructure/Data/Migrations/20261229121722_MarketplaceTools.cs
- backend/Infrastructure/Data/Migrations/20261229124500_ActivityEvents.cs
- backend/Infrastructure/Data/Migrations/20261229130000_MarketAudit.cs
- backend/Infrastructure/Data/Migrations/KitobXDbContextModelSnapshot.cs
- backend/Infrastructure/DependencyInjection.cs
- backend/Infrastructure/Repositories/BookListingRepository.cs
- backend/Infrastructure/Repositories/CommunityRepository.cs
- backend/Infrastructure/Repositories/HandoverRepository.cs
- backend/Infrastructure/Repositories/MessageRepository.cs
- backend/Infrastructure/Services/DiscoveryService.cs
- backend/Infrastructure/Services/MarketService.cs
- backend/Infrastructure/Services/ReservationService.cs
- backend/WebApi/Controllers/MarketController.cs
- backend/WebApi/Controllers/MessagesController.cs
- backend/WebApi/Controllers/ReservationsController.cs
- backend/WebApi/Messaging/EventWorker.cs
- backend/WebApi/Program.cs
- docs/API.md
- docs/ARCHITECTURE.md
- docs/BUSINESS_RULES.md
- docs/CHANGELOG.md
- docs/DATABASE.md
- docs/DEPLOYMENT.md
- docs/TESTING.md
- frontend/eslint.config.js
- frontend/package-lock.json
- frontend/package.json
- frontend/src/AdView.jsx
- frontend/src/Admin.jsx
- frontend/src/App.jsx
- frontend/src/BookFields.jsx
- frontend/src/Chat.jsx
- frontend/src/Market.jsx
- frontend/src/Notifications.jsx
- frontend/src/chat.css
- frontend/src/isbn.js
- frontend/src/languages.js
- frontend/src/market.css
- frontend/tests/isbn.test.js
- frontend/tests/market.spec.js
- frontend/vite.config.js

</details>

## KitobX 2.0 · feature/kitobx-2.0 · после e96da96

- В backend/Domain и Infrastructure добавлены бронь на 30 минут, защита от одновременного бронирования, закрытие просроченных броней и продвижений через Quartz. Миграция 20261222175915_Reservations добавляет историю, индексы pg_trgm и таблицу событий. API останавливается при незавершённых миграциях.
- В репозиториях изменены переходы заявок на покупку, подтверждение обмена двумя книгами, поиск по ISBN и с опечатками, история просмотров и рекомендации. В админке отображается число действующих броней.
- В WebApi добавлены ротация и отзыв refresh cookie, подтверждение почты, SignalR для сообщений и набора текста, Redis для справочников, RabbitMQ и Outbox для событий и уведомлений избранного, проверки готовности и идентификатор запроса.
- В frontend/src обновлены чат, вход, фильтры каталога, бронирование и передача книг. В App.jsx, Admin.jsx и AdView.jsx текстовые крестики заменены иконками. В style.css каретка скрыта вне полей ввода и редактируемых областей.
- Тесты перенесены в backend/Application/Tests/Unit и Integration. В Unit/Services добавлены 187 тестов xUnit и Moq для 34 сервисов. Обновлены Application.csproj, KitobX.slnx, .dockerignore и .github/workflows/ci.yml.
- Обновлены docker-compose.yml, .env.example, README.md и docs/. Для запуска нужен RABBIT_PASSWORD. Добавлены PROGRESS.md и правило ведения отчёта в AGENTS.md.

### Проверки

После переноса прошёл 201 модульный тест. 30 интеграционных тестов прошли до переноса, после него проверена компиляция. В изолированном Docker проверены публикация, бронь, доставка сообщений SignalR и обработка событий. Локальная PostgreSQL обновлена после проверки на копии. Количество пользователей, сообщений и объявлений сохранилось. API вернул 200 на /health/ready. После правок курсора Vite собрал клиент, визуальная проверка в Chrome не завершилась.

---


## Предыдущие изменения от a8f821a

## Что изменилось

- Контроллеры сообщества, передач, категорий и загрузки фотографий используют сервисы. Для сообщества и передач выделены репозитории. Координация файлов и транзакции остаётся в Infrastructure.
- Валидация DTO, обработка исключений, журнал запросов и HTTP-статусы приведены к общей схеме. Добавлены ограничения частоты запросов, проверка блокировки и отзыва сеансов. Новый браузерный вход использует HttpOnly cookie, для прежних клиентов сохранён Bearer.
- Добавлены маршруты v1, фильтры каталога, страницы с количеством результатов, кэширование справочников и загрузка новых сообщений по afterId. В чате можно подгружать историю.
- При публикации проверяется декодирование изображений. Ошибка второй фотографии отменяет публикацию. Исправлен разбор дробной цены. Добавлен звонок через tel и возможность не указывать контакт. При скрытии контакта форма отправляет пустое значение, отдельного приватного номера в БД нет.
- Добавлены ежедневные напоминания Quartz по времени Душанбе и проверка повторного запуска. Настроены health checks, отдельная production-конфигурация Compose и шаблон nginx.
- Новая миграция 20261221143232_MarketplaceIndexes добавляет шесть уникальных индексов и индекс сообщений. Проверка на дубликаты по шести условиям не выявила конфликтов на момент чтения. Повторите её непосредственно перед обновлением. На пользовательские БД миграция не применялась.

## Зависимости NuGet

Добавлены Asp.Versioning.Mvc.ApiExplorer 10.2.1, Quartz.Extensions.Hosting 3.22.14, SkiaSharp и SkiaSharp.NativeAssets.Linux.NoDependencies 3.119.4, Microsoft.Bcl.Cryptography 10.0.16.

В тестах используются Microsoft.AspNetCore.Mvc.Testing 10.0.16, xunit 2.9.3, xunit.runner.visualstudio 3.1.4, Microsoft.NET.Test.Sdk 17.14.1, coverlet.collector 6.0.4.

Обновлены Microsoft.Extensions.Identity.Stores, Microsoft.AspNetCore.Identity.EntityFrameworkCore, Microsoft.AspNetCore.Authentication.JwtBearer и Microsoft.EntityFrameworkCore.Design до 10.0.16, Npgsql.EntityFrameworkCore.PostgreSQL до 10.0.4 и Swashbuckle.AspNetCore до 10.3.1.

## Проверки и границы

- dotnet restore и Release-сборка прошли. Прошли 11 модульных и 11 интеграционных тестов. Для интеграционных тестов использовалась отдельная PostgreSQL 17 на порту 15439. Проверены миграции, права, сессии, публикация, фильтры, лайки, избранное, чат, одновременное подтверждение передачи, отзывы и напоминания.
- npm ci и npm run build прошли. npm предупредил о политике запуска postinstall для esbuild. В Chrome на тестовой базе проверены вход, админка, публикация с дробной ценой и список чатов. Проверена ширина 375 px для русского, таджикского и английского. Последняя правка заголовка сеанса и keepalive проверена сборкой, отдельный браузерный прогон после неё не выполнялся.
- Обе конфигурации Compose прошли config --quiet. Образы kitobx-api и kitobx-client собраны через docker compose build. Рабочие контейнеры не пересоздавались. Реальные письма, внешний TLS, промышленная нагрузка, все языковые варианты ошибок и работа нескольких экземпляров API не проверялись. Кэш и ограничение повторных просмотров локальны для экземпляра. За прокси проверьте распределение лимитов по IP.
- Старые маршруты без пагинации сохранены. Часть вспомогательных списков, включая передачи в кабинете, клиент пока собирает из всех страниц. Обновление чата остаётся периодическим. Полное покрытие всех пользовательских сценариев тестами не достигнуто.

[Запуск, миграции и настройка окружения](README.md)

## Изменённые файлы (124)

- .gitignore
- README.md
- backend/.dockerignore
- backend/Application/DTOs/Advertising/PromotionDtos.cs
- backend/Application/DTOs/Advertising/PromotionPaymentDtos.cs
- backend/Application/DTOs/Advertising/PromotionPlanDtos.cs
- backend/Application/DTOs/Books/AuthorDtos.cs
- backend/Application/DTOs/Books/BookAuthorDtos.cs
- backend/Application/DTOs/Books/BookDtos.cs
- backend/Application/DTOs/Books/BookImageDtos.cs
- backend/Application/DTOs/Books/BookListingDtos.cs
- backend/Application/DTOs/Books/BookViewDtos.cs
- backend/Application/DTOs/Books/CategoryDtos.cs
- backend/Application/DTOs/Books/GenreDtos.cs
- backend/Application/DTOs/Chat/ConversationDtos.cs
- backend/Application/DTOs/Chat/ConversationParticipantDtos.cs
- backend/Application/DTOs/Chat/MessageAttachmentDtos.cs
- backend/Application/DTOs/Chat/MessageDtos.cs
- backend/Application/DTOs/Exchange/ExchangeHistoryDtos.cs
- backend/Application/DTOs/Exchange/ExchangeOfferDtos.cs
- backend/Application/DTOs/Exchange/ExchangeRequestDtos.cs
- backend/Application/DTOs/Moderation/ModerationActionDtos.cs
- backend/Application/DTOs/Moderation/ReportDtos.cs
- backend/Application/DTOs/Moderation/UserBanDtos.cs
- backend/Application/DTOs/Notifications/NotificationDtos.cs
- backend/Application/DTOs/Notifications/NotificationPreferenceDtos.cs
- backend/Application/DTOs/Sales/PaymentDtos.cs
- backend/Application/DTOs/Sales/PurchaseRequestDtos.cs
- backend/Application/DTOs/Sales/SaleTransactionDtos.cs
- backend/Application/DTOs/Social/BookLikeDtos.cs
- backend/Application/DTOs/Social/FavoriteDtos.cs
- backend/Application/DTOs/Social/ReviewDtos.cs
- backend/Application/DTOs/Users/AuthDtos.cs
- backend/Application/DTOs/Users/UserAddressDtos.cs
- backend/Application/DTOs/Users/UserProfileDtos.cs
- backend/Application/DTOs/Users/UserRatingDtos.cs
- backend/Application/Interfaces/Repositories/IBookListingRepository.cs
- backend/Application/Interfaces/Repositories/IBookRepository.cs
- backend/Application/Interfaces/Repositories/ICategoryRepository.cs
- backend/Application/Interfaces/Repositories/IMessageRepository.cs
- backend/Application/Interfaces/Repositories/INotificationRepository.cs
- backend/Application/Interfaces/Repositories/IReportRepository.cs
- backend/Application/Interfaces/Repositories/IReviewRepository.cs
- backend/Application/Interfaces/Services/IBookListingService.cs
- backend/Application/Interfaces/Services/IBookService.cs
- backend/Application/Interfaces/Services/IMessageService.cs
- backend/Application/Interfaces/Services/INotificationService.cs
- backend/Application/Interfaces/Services/IReportService.cs
- backend/Application/Interfaces/Services/IReviewService.cs
- backend/Application/Responses/ApiResponse.cs
- backend/Application/Services/BookListingService.cs
- backend/Application/Services/BookService.cs
- backend/Application/Services/CategoryService.cs
- backend/Application/Services/MessageService.cs
- backend/Application/Services/NotificationService.cs
- backend/Application/Services/ReportService.cs
- backend/Application/Services/ReviewService.cs
- backend/Dockerfile
- backend/Domain/Domain.csproj
- backend/Infrastructure/Data/KitobXDbContext.cs
- backend/Infrastructure/Data/Migrations/KitobXDbContextModelSnapshot.cs
- backend/Infrastructure/DependencyInjection.cs
- backend/Infrastructure/Infrastructure.csproj
- backend/Infrastructure/Repositories/BookImageRepository.cs
- backend/Infrastructure/Repositories/BookLikeRepository.cs
- backend/Infrastructure/Repositories/BookListingRepository.cs
- backend/Infrastructure/Repositories/BookRepository.cs
- backend/Infrastructure/Repositories/CategoryRepository.cs
- backend/Infrastructure/Repositories/ConversationParticipantRepository.cs
- backend/Infrastructure/Repositories/FavoriteRepository.cs
- backend/Infrastructure/Repositories/MessageRepository.cs
- backend/Infrastructure/Repositories/NotificationRepository.cs
- backend/Infrastructure/Repositories/ReportRepository.cs
- backend/Infrastructure/Repositories/ReviewRepository.cs
- backend/Infrastructure/Services/AuthService.cs
- backend/KitobX.slnx
- backend/WebApi/Controllers/AuthController.cs
- backend/WebApi/Controllers/AuthorsController.cs
- backend/WebApi/Controllers/BookAuthorsController.cs
- backend/WebApi/Controllers/BookImagesController.cs
- backend/WebApi/Controllers/BookLikesController.cs
- backend/WebApi/Controllers/BookListingsController.cs
- backend/WebApi/Controllers/BookViewsController.cs
- backend/WebApi/Controllers/BooksController.cs
- backend/WebApi/Controllers/CategoriesController.cs
- backend/WebApi/Controllers/CommunityController.cs
- backend/WebApi/Controllers/ConversationParticipantsController.cs
- backend/WebApi/Controllers/ConversationsController.cs
- backend/WebApi/Controllers/ExchangeHistoriesController.cs
- backend/WebApi/Controllers/ExchangeOffersController.cs
- backend/WebApi/Controllers/ExchangeRequestsController.cs
- backend/WebApi/Controllers/FavoritesController.cs
- backend/WebApi/Controllers/GenresController.cs
- backend/WebApi/Controllers/HandoversController.cs
- backend/WebApi/Controllers/MessageAttachmentsController.cs
- backend/WebApi/Controllers/MessagesController.cs
- backend/WebApi/Controllers/ModerationActionsController.cs
- backend/WebApi/Controllers/NotificationPreferencesController.cs
- backend/WebApi/Controllers/NotificationsController.cs
- backend/WebApi/Controllers/PaymentsController.cs
- backend/WebApi/Controllers/PromotionPaymentsController.cs
- backend/WebApi/Controllers/PromotionPlansController.cs
- backend/WebApi/Controllers/PromotionsController.cs
- backend/WebApi/Controllers/PurchaseRequestsController.cs
- backend/WebApi/Controllers/ReportsController.cs
- backend/WebApi/Controllers/ReviewsController.cs
- backend/WebApi/Controllers/SaleTransactionsController.cs
- backend/WebApi/Controllers/UserAddresssController.cs
- backend/WebApi/Controllers/UserBansController.cs
- backend/WebApi/Controllers/UserProfilesController.cs
- backend/WebApi/Controllers/UserRatingsController.cs
- backend/WebApi/Program.cs
- backend/WebApi/WebApi.csproj
- docker-compose.yml
- frontend/.dockerignore
- frontend/Dockerfile
- frontend/nginx.conf
- frontend/src/AdView.jsx
- frontend/src/Admin.jsx
- frontend/src/App.jsx
- frontend/src/Chat.jsx
- frontend/src/api.js
- frontend/src/languages.js
- frontend/vite.config.js

## Новые файлы (31)

- CHANGE_REPORT.md
- backend/Application/DTOs/CommunityDtos.cs
- backend/Application/DTOs/HandoverDtos.cs
- backend/Application/DTOs/ImageLink.cs
- backend/Application/DTOs/PaginationFilter.cs
- backend/Application/Interfaces/Repositories/ICommunityRepository.cs
- backend/Application/Interfaces/Repositories/IHandoverRepository.cs
- backend/Application/Interfaces/Services/ICommunityService.cs
- backend/Application/Interfaces/Services/IHandoverService.cs
- backend/Application/Interfaces/Services/IMediaService.cs
- backend/Application/Responses/PagedResponse.cs
- backend/Application/Services/CommunityService.cs
- backend/Application/Services/HandoverService.cs
- backend/Infrastructure/Configurations/UniqueIndexes.cs
- backend/Infrastructure/Data/CheckDuplicates.sql
- backend/Infrastructure/Data/Migrations/20261221143232_MarketplaceIndexes.Designer.cs
- backend/Infrastructure/Data/Migrations/20261221143232_MarketplaceIndexes.cs
- backend/Infrastructure/Data/Pagination.cs
- backend/Infrastructure/Jobs/ReminderJob.cs
- backend/Infrastructure/Repositories/CommunityRepository.cs
- backend/Infrastructure/Repositories/HandoverRepository.cs
- backend/Infrastructure/Services/MediaService.cs
- backend/KitobX.IntegrationTests/ApiTests.cs
- backend/KitobX.IntegrationTests/KitobX.IntegrationTests.csproj
- backend/KitobX.UnitTests/ContractTests.cs
- backend/KitobX.UnitTests/KitobX.UnitTests.csproj
- backend/WebApi/Middlewares/ExceptionHandlingMiddleware.cs
- backend/WebApi/Middlewares/RequestLoggingMiddleware.cs
- backend/WebApi/Middlewares/ResponseFilter.cs
- backend/WebApi/Properties/launchSettings.json
- docker-compose.production.yml

## Подготовка Render и Supabase

- Dockerfile, .dockerignore, .github/workflows/ci.yml — единый образ, запуск от app, проверка сборки в CI.
- WebApi/Program.cs, Services/PostgresKeyRing.cs — PORT, HTTPS, единый домен, защищённые ключи, проверка адреса PostgreSQL.
- Infrastructure/DependencyInjection.cs, Services/FileStorage.cs, Services/MediaService.cs, WebApi/Controllers/BookImagesController.cs — закрытый Storage, локальные файлы, напоминания при запуске.
- README.md, DEPLOYMENT.md, .env.example — инструкция и шаблон настроек.
- Проверены сборки WebApi Release и Vite, 203 unit-теста, 33 интеграционных теста. Docker и облачный запуск ещё проверяются.

## TLS пула Supabase

- Dockerfile, backend/WebApi/Program.cs, backend/WebApi/supabase-ca.crt — добавлен официальный открытый CA только для подключения Npgsql с VerifyFull. Проверены издатель и срок до 26 апреля 2031 года. Первый образ Render собрался, но первоначальный TLS handshake завершился ошибкой.

## Проверка публичного сайта

- Infrastructure/Services/FileStorage.cs — исправлен путь чтения закрытого объекта, оптимизация крупных JPEG без поворота. Автоматическое удаление старых файлов не включено.
- До исправления проверены HTTP 200 на /health/ready, категории, регистрация, Secure HttpOnly cookies, профиль, создание и правка объявления, отказ другому пользователю, поиск, фильтры, пагинация, избранное, заявка, уведомление и обмен сообщениями. Чтение фото вернуло 404, нужна повторная проверка.

## Итоги публикации и почтовый HTTP-клиент

- После повторного деплоя обе ранее загруженные фотографии вернули HTTP 200 и image/png. После согласованной очистки тестовых аккаунтов, книг, сообщений и двух PNG поиск вернул ноль объявлений, обе ссылки на файлы вернули 404. Проверка готовности вернула 200. Выход без активного сеанса вернул 204 с истечением обеих cookie, профиль без авторизации вернул 401.
- Проверены мобильное меню и ширина страницы при 375 px, обновление /listings. В публичной схеме PostgreSQL проверены 9 миграций EF, 51 таблица, 114 индексов, 50 внешних ключей. Запросы не нашли невалидных ограничений и индексов.
- GitHub About содержит ссылку на сайт. Создан PR #1. Render настроен на After CI Checks Pass в feature/production-deployment до слияния с main.
- backend/WebApi/Program.cs, backend/WebApi/Services/PasswordMail.cs, .env.example, DEPLOYMENT.md — добавлен опциональный HTTP-клиент Brevo. Без ключа и подтверждённого отправителя в облаке восстановление отключено. Реальная доставка не проверена.
- После добавления Brevo прошли 203 unit-теста. Интеграционные тесты сначала не стартовали из-за выключенного Docker, после запуска Docker Desktop прошли все 33. Публичный /health/ready вернул 200.
