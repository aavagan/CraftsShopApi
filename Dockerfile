# СТАДИЯ 1: СБОРКА 
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файл проекта и восстанавливаем зависимости
COPY CraftsShopApi.csproj .
RUN dotnet restore

# Копируем весь код и собираем приложение в Release
COPY . .
RUN dotnet publish -c Release -o /app/publish

# СТАДИЯ 2: ЗАПУСК 
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Копируем собранные файлы из стадии build
COPY --from=build /app/publish .

# Открываем порт, который слушает приложение
EXPOSE 8027

# Настройка переменных окружения
ENV ASPNETCORE_URLS=http://+:8027

# Точка входа
ENTRYPOINT ["dotnet", "CraftsShopApi.dll"]