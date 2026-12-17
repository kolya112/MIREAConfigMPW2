# Инструмент визуализации графа зависимостей для менеджера пакетов Alpine Linux

## Возможности

- Получение информации о пакетах
- Построение графа прямых и транзитивных зависимостей выбранного пакета
- Сохранение графа в форматах DOT и SVG

## Пример INI файла конфигурации
```
[Repository]
; Ссылка на репозиторий с APKINDEX или путь к локальному файлу APKINDEX
Source=https://dl-cdn.alpinelinux.org/alpine/v3.22/main/x86_64/
; Режим работы программы - тестовый или основной
TestMode=false

[Package]
; Наименование рассматриваемого пакета
Name=7zip
; Версия рассматриваемого пакета
Version=24.09-r0

[Output]
; Путь и название изображения графа зависимостей рассматриваемого пакета в формате SVG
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


## Визуализация графа

Для запуска на Windows x64 требуется [Microsoft Visual C++ Redistributable 2015–2022][vc-runtime].
Graphviz поставляется вместе с пакетом `Rubjerg.Graphviz`.

После сборки необходимо выбрать пакет в `config.ini` рядом с исполняемым файлом
и выполнить `run.bat` из корня репозитория. При `GraphPath=graph.svg` программа
сохранит `graph.svg` и `graph.dot` рядом с исполняемым файлом. Если указан путь
с каталогом, этот каталог должен существовать.

Стрелка направлена от пакета к его зависимости. Программа находит пакеты по
APKINDEX, а Graphviz размещает узлы, рисует стрелки и сохраняет изображение.

### Примеры и сравнение

Сравнение выполнено с `apk dot` из apk-tools 2.14.14 на одном и том же индексе
Alpine Linux v3.22, репозиторий main, архитектура x86_64. Сравнивались пары
«исходный пакет → зависимость» с учётом версий.

| Пакет | Версия | Результат | Программа / `apk dot` |
| --- | --- | --- | --- |
| 7zip | 24.09-r0 | [DOT](tests/step5/7zip.dot), [SVG](tests/step5/7zip.svg) | 6 / [6](tests/step5/7zip-apk.dot) стрелок |
| busybox | 1.37.0-r24 | [DOT](tests/step5/busybox.dot), [SVG](tests/step5/busybox.svg) | 1 / [1](tests/step5/busybox-apk.dot) стрелка |
| curl | 8.14.1-r4 | [DOT](tests/step5/curl.dot), [SVG](tests/step5/curl.svg) | 28 / [30](tests/step5/curl-apk.dot) стрелок |

Для всех трёх примеров набор связанных пар совпал. У `curl` команда `apk dot`
рисует по две стрелки для пар `curl → libcurl` и `libssl3 → libcrypto3`:
отдельно для зависимости по имени с точной версией и для зависимости `so:`.
Программа не разбирает ограничения версии в строке зависимости. В этом примере
обе пары всё равно находятся по `so:` и появляются на графе по одному разу.
У `apk dot` также есть подписи на стрелках с исходными именами зависимостей.

Команды для сравнения на Alpine Linux x86_64:

```sh
repo=https://dl-cdn.alpinelinux.org/alpine/v3.22/main
apk --no-cache --repositories-file /dev/null --repository "$repo" dot 7zip > 7zip-apk.dot
apk --no-cache --repositories-file /dev/null --repository "$repo" dot busybox > busybox-apk.dot
apk --no-cache --repositories-file /dev/null --repository "$repo" dot curl > curl-apk.dot
```

Версии пакетов в репозитории могут обновиться. Для повторного сравнения
необходимо использовать один и тот же APKINDEX для обоих инструментов.

[vc-runtime]: https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist
