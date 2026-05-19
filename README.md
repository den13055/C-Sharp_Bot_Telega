# 🤖 Telegram Echo Bot with Sticker

Простой Telegram-бот на C# (.NET 5.0), который отвечает пользователю тем же текстом и отправляет стикер в ответ на любое сообщение.

## 🚀 Функционал

- 🔁 Отвечает пользователю его же текстовым сообщением (эхо).
- 🖼️ Отправляет предустановленный стикер в чат в ответ на каждое сообщение.
- 💬 Поддерживает ответы в треды (reply).

## ⚙️ Требования

- 🧩 [.NET 5.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/5.0)
- 📱 Аккаунт в Telegram и токен бота (получить у [@BotFather](https://t.me/BotFather))

## 🛠 Установка и запуск

1. **Клонируйте репозиторий**
   ```bash
   git clone https://github.com/your-username/your-repo-name.git
   cd your-repo-name
   ```

2. **🔐 Настройте токен бота**  
   Токен в коде захардкожен – **это небезопасно** ⚠️. Рекомендуется вынести его в переменные окружения или конфигурационный файл.  

   **Пример через переменную окружения:**  
   ```csharp
   private static string token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
   ```
   Затем установите переменную перед запуском:
   - Windows (cmd): `set TELEGRAM_BOT_TOKEN=ваш_токен`
   - Linux/macOS: `export TELEGRAM_BOT_TOKEN=ваш_токен`

   Если вы всё же хотите использовать токен из кода – замените значение в строке:
   ```csharp
   private static string token = "ВАШ_ТОКЕН";
   ```

3. **📦 Восстановите зависимости и соберите проект**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **▶️ Запустите бота**
   ```bash
   dotnet run
   ```

## 📁 Структура проекта

- `Program.cs` – основной код бота (инициализация, обработка сообщений).
- `Bot.csproj` – файл проекта с зависимостью `Telegram.Bot` (v16.0.1).

## 📚 Используемые библиотеки

- [Telegram.Bot](https://www.nuget.org/packages/Telegram.Bot/) – клиент для Telegram Bot API.

## 📄 Лицензия

Проект распространяется под лицензией MIT.
