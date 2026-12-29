# KitobX на Render Free

Сервис kitobx-api собирается из корневого Dockerfile. React и API используют один HTTPS-домен. Локальный Docker Compose остаётся отдельным. Для проверки ветки используйте feature/production-deployment, после проверки и слияния PR переключите Branch на main и Auto Deploy на After CI Checks Pass. Health Check Path — /health/ready.

В Render Environment задайте ASPNETCORE_ENVIRONMENT=Production, Jwt__Issuer, Jwt__Audience, Jwt__Key, Admin__Email, Admin__Password, KeyRingSecret, ConnectionStrings__Default, Supabase__Url, Supabase__Bucket, Supabase__ServiceRoleKey. Для ключей и пароля используйте независимые случайные значения. Render предоставляет PORT, RENDER и RENDER_EXTERNAL_HOSTNAME. Сохраните KeyRingSecret при переносе. Потеря секрета делает ключи Data Protection нечитаемыми.

Создайте отдельный пустой Supabase Free с выключенным Data API. Используйте Session pooler, порт 5432, PostgreSQL database postgres, пользователя postgres.<project-ref>, SSL Mode=VerifyFull и Maximum Pool Size=8. Сверьте project-ref с URL. Первую миграцию приложение запускает при отсутствии истории. Перед последующими миграциями сделайте резервную копию и проверьте изменения, затем временно задайте ApplyMigrations=true. Управляйте БД через SQL Editor. Приватный bucket kitobx допускает JPEG, PNG и WebP до 6 МБ, без публичных политик. Серверный ключ нельзя передавать в Vite.

Перед публикацией проверьте /health/ready, регистрацию, вход, доступ к чужим данным, загрузку и чтение фото после перезапуска. Для почты требуется подтверждённый отправитель. При отсутствии провайдера восстановление отключено.

Сервис может засыпать. Для остановки используйте Suspend в Render и Pause project в Supabase. Перед удалением выгрузите данные и объекты отдельно. Удаление сервиса Render не удаляет Supabase.
