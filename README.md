# Инструмент визуализации графа зависимостей для менеджера пакетов Alpine Linux

## Возможности

- Получение информации о пакетах
- Построение графа зависимостей пакетов и его визуализация

## Пример INI файла конфигурации
```
[Repository]
Source=https://dl-cdn.alpinelinux.org/alpine/v3.22/main/x86_64/
TestMode=false

[Package]
Name=7zip
Version=24.09-r0

[Output]
GraphPath=graph.svg
```

## Требования

Для запуска программы требуется установленная среда выполнения [.NET 10 Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Для сборки решения необходимы установленные инструменты разработчика [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

## Сборка решения

### Сборка основного проекта

Необходимо воспользоваться командой `dotnet build -c Release` из корня основного проекта (`../src/MIREAConfigMPW2`) для сборки.

### Выполнение тестов

Для выполнения тестов необходимо воспользоваться командой `dotnet test` из корня проекта тестирования (`../tests/MIREAConfigMPW2.Tests`).
