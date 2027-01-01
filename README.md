<div align="center">

<img src="assets/app.png" width="88" alt="">

# BattDockLogi

Заряд мыши, клавиатуры и гарнитуры прямо на панели задач Windows 11.

[Установить](https://github.com/DanielFadeeev/BattDockLogi/releases/latest/download/BattDockLogi-Setup-2.0.1.exe) · [Скачать EXE](https://github.com/DanielFadeeev/BattDockLogi/releases/latest/download/BattDockLogi.exe) · [English](#english) · [Все версии](https://github.com/DanielFadeeev/BattDockLogi/releases)

</div>

## Установка

1. Закройте предыдущую версию через **Выход**. При переходе с 1.x установите 2.0 вручную один раз, поскольку имя EXE и адрес репозитория изменились.
2. Запустите установщик или поместите `BattDockLogi.exe` в постоянную папку с правом записи, например `%LOCALAPPDATA%\Programs\BattDockLogi`. Используйте один вариант.
3. Нажмите на проценты рядом с часами, чтобы открыть карточки устройств. Правая кнопка открывает меню. Перетащите виджет, чтобы изменить его положение.

## Возможности

- **Подключения.** HID++ 2.0 по USB, LIGHTSPEED, Bolt и Unifying. Для совместимых старых устройств Unifying предусмотрен опрос регистров HID++ 1.0. Для некоторых гарнитур поддерживается Centurion.
- **Bluetooth LE.** Включите **Заряд Bluetooth LE** в меню. Программа читает стандартный сервис батареи у уже сопряжённых и подключённых устройств, если Windows разрешает доступ. По умолчанию опция выключена.
- **Заряд.** Молния показывает зарядку. Знак `~` в карточке означает оценку по напряжению или укрупнённой шкале. Небольшие колебания напряжения сглаживаются. Точность зависит от аккумулятора.
- **Уведомления.** Откройте **Устройства → нужное устройство → Порог предупреждения**. Выберите **Общий**, чтобы вернуться к общему порогу.
- **Язык.** Выберите **Язык → Авто (Windows)**, русский, английский или турецкий.
- **Обновления.** Только **Обновления → Проверить обновления** обращается за последним стабильным выпуском DanielFadeeev/BattDockLogi. Загрузка и перезапуск требуют подтверждения. Проверяются размер, SHA-256 из GitHub, имя и версия сборки. Предыдущая версия остаётся рядом с EXE в файле `.bak`.

## Если что-то не работает

- Два индикатора одного устройства — отключите **Панель задач → Также показывать значок в трее**.
- Нет заряда — разбудите устройство и выберите **Обновить сейчас**. Не все Bluetooth-устройства предоставляют сервис батареи.
- Для диагностики закройте программу и выполните в PowerShell из папки EXE одну из команд ниже. Опрос занимает около 8 секунд. Режим `--diag` также проверяет Bluetooth LE. Перед публикацией отчёта проверьте имена устройств. Режим `--raw` добавляет необработанные отчёты.

```powershell
.\BattDockLogi.exe --probe | Out-Host
.\BattDockLogi.exe --diag | Out-Host
```

Настройки и псевдонимы сохраняются в прежнем ключе `HKCU\Software\TaskbarLogiBattery`. Существующая запись автозапуска переносится под именем BattDockLogi. Диагностический журнал при включении записывается в `%LOCALAPPDATA%\BattDockLogi\log.txt`.

## Сборка

На 64-разрядной Windows запустите `build.bat`. Используется C# 5 из .NET Framework 4.x без SDK и NuGet. Для Bluetooth нужны системные файлы WinMetadata. Для установщика нужен Inno Setup 6 и команда `build-installer.bat`. Тесты без сети — `tests\run.bat`. Дополнительная проверка загрузки в отдельной временной папке — `tests\run.bat --online`.

## English

**BattDockLogi** shows battery levels on the Windows 11 taskbar. It supports HID++ 2.0 over LIGHTSPEED, Bolt, Unifying and USB, legacy HID++ 1.0 battery registers, selected Centurion headsets and optional Bluetooth LE GATT Battery Service.

1. Exit any previous copy. Upgrade from 1.x manually once. Choose the [installer or portable EXE](https://github.com/DanielFadeeev/BattDockLogi/releases/latest). Keep the portable file in a writable folder.
2. Click the widget for battery levels, connection type and last seen time. Drag to reposition. Right-click for settings. Under **Devices**, select a device and **Low battery alert** to override its threshold.
3. Enable **Bluetooth LE battery** for paired, connected peripherals. A bolt indicates charging. The `~` mark denotes estimated charge.
4. **Updates → Check for updates** queries this repository only. The app asks before downloading, verifying and restarting. No scheduled checks.

For missing readings, wake the device and refresh. Exit the app and run `BattDockLogi.exe --probe` for a device summary or `BattDockLogi.exe --diag` for connection diagnostics including BLE. Review reports before sharing.

Build with `build.bat` on 64-bit Windows using the .NET Framework 4.x compiler. No SDK or NuGet required. Run `tests\run.bat` for offline tests. The optional installer build requires Inno Setup 6.

## Авторство и лицензия · Credits

**DanielFadeeev** — автор и сопровождающий этой версии · Author and maintainer of BattDockLogi.

Based on TaskbarLogiBattery (MIT License) by batuhanbecel

[Исходный проект / Upstream](https://github.com/batuhanbecel/TaskbarLogiBattery/tree/f3883064aa8e4254efc3c8605b20ee9e66420940) · [MIT License](LICENSE) · [Changelog](CHANGELOG.md)

Not affiliated with Logitech. Logitech, G HUB, Logi Options+, LIGHTSPEED, Unifying, and Bolt are trademarks of Logitech.
