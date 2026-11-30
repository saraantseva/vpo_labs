# Результаты выполнения тест-кейсов (Test Execution Report)

| ID | Название | Статус | Фактический результат | Скриншот |
|---|---|---|---|---|
| TC-01 | Успешное добавление | **PASSED** | Блогер ivan_top появился в списке | ![TC-01](screenshots/tc-01.png) |
| TC-02 | Пустой никнейм | **PASSED** | Выдано предупреждение "Введите никнейм" | ![TC-02](screenshots/tc-02.png) |
| TC-03 | Отрицательные подписчики | **FAILED** | Приложение вылетело с ArgumentOutOfRangeException | ![TC-03](screenshots/tc-03.png) |
| TC-04 | Нулевые подписчики | **PASSED** | Блогер создан с 0 подписчиков | ![TC-04](screenshots/tc-04.png) |
| TC-05 | Дубликат ника | **FAILED** | Приложение вылетело с DbUpdateException | ![TC-05](screenshots/tc-05.png) |
| TC-06 | Редактирование блогера | **PASSED** | Данные изменились | ![TC-06](screenshots/tc-06.png) |
| TC-07 | Удаление блогера | **PASSED** | Блогер исчез из списка | ![TC-07](screenshots/tc-07.png) |
| TC-08 | Пустой список | **PASSED** | Отображается пустой экран | ![TC-08](screenshots/tc-08.png) |
| TC-09 | Добавление истории | **PASSED** | История появилась в списке | ![TC-09](screenshots/tc-09.png) |
| TC-10 | Пустое описание | **PASSED** | Выдано предупреждение | ![TC-10](screenshots/tc-10.png) |
| TC-11 | Отрицательные лайки | **FAILED** | Приложение вылетело (Exception) | ![TC-11](screenshots/tc-11.png) |
| TC-12 | Отрицательные просмотры | **FAILED** | Приложение вылетело (Exception) | ![TC-12](screenshots/tc-12.png) |
| TC-13 | Истории конкретного блогера| **PASSED** | Списки не смешиваются | ![TC-13](screenshots/tc-13.png) |
| TC-14 | Редактирование истории | **PASSED** | Текст обновлен | ![TC-14](screenshots/tc-14.png) |
| TC-15 | Удаление истории | **PASSED** | История исчезла | ![TC-15](screenshots/tc-15.png) ![TC-15-1](screenshots/tc-15-1.png)|
| TC-16 | Привязка фото | **PASSED** | Фото отображается | ![TC-16](screenshots/tc-16.png) |
| TC-17 | Сохранение фото на диск | **PASSED** | Файл создан в AppData | ![TC-17](screenshots/tc-17.png) |
| TC-18 | Удаление фото | **PASSED** | Файл удален | ![TC-18](screenshots/tc-18.png) |
| TC-19 | Красная рамка (<10 лайков)| **PASSED** | История имеет красную рамку | ![TC-19](screenshots/tc-19.png) |
| TC-20 | Нет подсветки (>=10) | **PASSED** | Рамка белая | ![TC-20](screenshots/tc-20.png) |
| TC-21 | Placeholder | **PASSED** | Отображается заглушка | ![TC-21](screenshots/tc-21.png) |
| TC-22 | Длинное описание | **PASSED** | Текст переносится корректно | ![TC-22](screenshots/tc-22.png) |
| TC-23 | Короткое описание | **PASSED** | История создана | ![TC-23](screenshots/tc-23.png) |
| TC-24 | Пустые списки | **PASSED** | Приложение не упало | ![TC-24](screenshots/tc-24.png) |
| TC-25 | Опечатка в тулбаре | **FAILED** | Написано "Добавить иторию" | ![TC-25](screenshots/tc-25.png) |