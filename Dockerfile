FROM node:22-alpine AS ui
WORKDIR /ui
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/Domain/Domain.csproj Domain/
COPY backend/Application/Application.csproj Application/
COPY backend/Infrastructure/Infrastructure.csproj Infrastructure/
COPY backend/WebApi/WebApi.csproj WebApi/
RUN dotnet restore WebApi/WebApi.csproj
COPY backend/ ./
RUN dotnet publish WebApi/WebApi.csproj --no-restore -c Release -o /out -p:UseAppHost=false -p:DebugType=None

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out/ ./
COPY --from=ui /ui/dist/ wwwroot/
COPY backend/WebApi/supabase-ca.crt ./supabase-ca.crt
RUN mkdir -p wwwroot/uploads
USER app
ENTRYPOINT ["dotnet","WebApi.dll"]
