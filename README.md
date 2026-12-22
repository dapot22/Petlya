# Petlya GIF Studio · Петля

[Windows x64 ZIP](dist/Petlya-1.0.0-win-x64.zip) · [SHA-256](dist/SHA256SUMS.txt) · [Русский](#русский)

## English

Petlya is a Windows desktop app with a Russian interface. Search GIPHY, preview a looping playlist, or turn a local video clip into a GIF.

### Install and run

1. Download the Windows ZIP above using **Download raw file** on GitHub. Extract the entire archive into a writable folder.
2. Run **Petlya.exe**. Keep the three DLLs beside it. The executable is unsigned.
3. Use 64-bit Windows 10 or 11 with .NET Framework 4.8 and the [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

### Find and share GIFs

1. Sign in to the [GIPHY developer dashboard](https://developers.giphy.com/dashboard/). Create an **API** key for **Other** (Windows) using your own app name and description. Review the terms before accepting.
2. In **Поиск GIF** (Search), expand **Подключение GIPHY и возрастные фильтры**. Paste your key into **Ключ GIPHY API** and click **Подключить и найти** (Connect and search). Repeat after reopening the app. Never post your key in issues or screenshots.
3. Enter a phrase and click **Найти**, choose a topic, or select **Топ-10 GIF** for trending results. **Атака гифок** cycles through the current results locally every four seconds. **Остановить** stops playback.
4. **Telegram** opens a recipient picker. **Копировать** copies a link for Discord or another chat. You send each message yourself.

### Make a GIF offline

Select **Из видео** (From video), open a video, pause at the first frame and click **Начать отсюда**. Set **Длина** to 0.2–6 seconds, click **Создать GIF**, then **Скачать GIF**. Output is 10 fps with a maximum long edge of 360 pixels. Try MP4 with H.264 if the file will not open.

### Privacy and troubleshooting

Video conversion stays on your device. Online searches send the key and query to GIPHY. **Искать при вводе** sends unfinished queries and can use your quota faster. The 15+ and 18+ presets cap results at PG-13 and R respectively. They do not verify age. If search fails, check your key and connection. For HTTP 429 wait for your quota to reset. Without a key, **Открыть поиск на GIPHY** opens the website with its own filters.

### Build

From the repository root, run **.\build.ps1** in PowerShell on x64 Windows with .NET Framework 4.8. The script downloads the pinned Microsoft.Web.WebView2 NuGet package and writes the application to **build/app**. To test, run **Petlya.exe --test** from a writable directory. Expected result in **result.txt** is [12,true,"function"].

## Русский

«Петля» помогает искать GIF в GIPHY, смотреть подборки и делать гифки из видео на компьютере.

### Установка

1. Откройте ссылку Windows x64 ZIP в начале страницы и нажмите **Download raw file** на GitHub. Распакуйте весь архив в папку, доступную для записи.
2. Запустите **Petlya.exe**. Оставьте рядом все три DLL. У программы нет цифровой подписи.
3. Требуются 64-разрядная Windows 10 или 11, .NET Framework 4.8 и [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

### Поиск и отправка

1. Войдите в [кабинет GIPHY](https://developers.giphy.com/dashboard/). Создайте ключ **API**, выберите **Other** для Windows, укажите название и описание приложения. Перед принятием прочитайте условия.
2. Во вкладке **Поиск GIF** раскройте **Подключение GIPHY и возрастные фильтры**. Вставьте ключ в поле **Ключ GIPHY API** и нажмите **Подключить и найти**. После перезапуска ключ нужно ввести снова. Не публикуйте его в обращениях и на снимках экрана.
3. Введите фразу и нажмите **Найти** или выберите тему. **Топ-10 GIF** показывает популярные GIF на GIPHY. **Атака гифок** меняет картинки в окне каждые четыре секунды до нажатия **Остановить**.
4. **Telegram** открывает выбор получателя. Нажмите **Копировать**, чтобы вставить ссылку в Discord или другой чат. Каждое сообщение вы отправляете сами.

### Создание GIF без интернета

Откройте **Из видео**, выберите файл, поставьте видео на паузу в нужном месте и нажмите **Начать отсюда**. Задайте длину от 0,2 до 6 секунд. Нажмите **Создать GIF**, затем **Скачать GIF**. Результат содержит 10 кадров в секунду, длинная сторона до 360 пикселей. Если видео не открывается, попробуйте MP4 с H.264.

### Конфиденциальность и ошибки

Видео обрабатывается на компьютере. При поиске GIPHY получает ключ и запрос. Режим **Искать при вводе** отправляет незаконченные фразы и быстрее расходует лимит. Настройки 15+ и 18+ ограничивают выдачу рейтингами PG-13 и R соответственно. Возраст они не проверяют. При ошибке проверьте ключ и интернет. При коде 429 дождитесь обновления лимита. Без ключа доступна ссылка **Открыть поиск на GIPHY**, где действуют фильтры сайта.

### Сборка

В корне репозитория запустите **.\build.ps1** через PowerShell на Windows x64 с .NET Framework 4.8. Скрипт загрузит указанную версию Microsoft.Web.WebView2 из NuGet и создаст программу в **build/app**. Для проверки запустите **Petlya.exe --test** из доступной для записи папки. В **result.txt** должно появиться [12,true,"function"].

## Third-party components / Сторонние компоненты

[Microsoft.Web.WebView2 1.0.1901.177](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.1901.177) · [Microsoft license / Лицензия Microsoft](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.1901.177/License) · [GIPHY API terms / Условия GIPHY](https://developers.giphy.com/terms/)
