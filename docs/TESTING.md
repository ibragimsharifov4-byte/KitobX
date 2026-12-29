# Verification

From the repository root, run the following with .NET 10, Node 22+ and Docker Desktop running Linux containers.

    dotnet restore backend/KitobX.slnx
    dotnet build backend/KitobX.slnx -c Release
    dotnet test backend/KitobX.slnx -c Release --no-build
    cd frontend
    npm ci
    npm run lint
    npm test
    npm run build

The integration fixture creates a PostgreSQL 17 Testcontainer. Do not point it at a real database. The concurrent test creates 100 independent accounts, expects one hold and 99 conflicts, and verifies the approval deadline. Unit tests include cycle normalization and the four-reader limit.

Playwright registers an account and writes a subscription. Use only a disposable test stack. In PowerShell from frontend run

    npx playwright install chromium
    $env:KITOBX_TEST_URL='http://127.0.0.1:3001'
    npm run e2e

The URL must be the isolated frontend origin. CHROME_PATH optionally selects an existing browser executable. Without KITOBX_TEST_URL these scenarios are skipped.
