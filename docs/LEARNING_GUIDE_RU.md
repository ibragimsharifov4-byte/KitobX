# Как изучать KitobX 2.0

1. Начни с WebApi/Controllers/ReservationsController.cs. FluentValidation проверяет положительный номер объявления. В Infrastructure/Services/ReservationService.cs проследи путь от начала транзакции до CommitAsync. Блокировка 21 заставляет покупателей одной книги ждать друг друга. Уникальный индекс страхует от второй открытой брони.
2. Открой Infrastructure/DependencyInjection.cs. Quartz раз в минуту закрывает просроченные записи. Проверка времени при самой покупке нужна на случай задержки задачи.
3. В Infrastructure/Repositories/BookListingRepository.cs посмотри, как LINQ превращается в SQL. pg_trgm сравнивает фрагменты текста из трёх символов. История хранится по книгам.
4. Сравни WebApi/Hubs/ChatHub.cs и frontend/src/Chat.jsx. SignalR сообщает о смене данных, а сообщения загружаются с проверкой участника. Redis в WebApi/ReferenceCache.cs хранит справочники 60 секунд. При сбое чтение идёт из базы.
5. В миграции Reservations найди триггеры. Outbox сохраняет событие вместе с изменением данных. WebApi/Messaging/EventWorker.cs передаёт номер события через RabbitMQ. Условие handled IS NULL защищает от повторных уведомлений.
6. В Application/Tests/Integration/ApiTests.cs изучи OnlyOneBuyerCanHoldTheBook. Testcontainers запускает отдельный PostgreSQL. В .github/workflows/ci.yml те же проверки подготовлены для GitHub Actions. Для диагностики смотри X-Trace-Id и журналы Serilog.

7. В AuthService.cs найди RefreshAsync. Однократное удаление старого хеша в базе защищает от повторного использования. В HandoverRepository.cs посмотри, как сортировка идентификаторов двух книг задаёт одинаковый порядок захвата блокировок.
