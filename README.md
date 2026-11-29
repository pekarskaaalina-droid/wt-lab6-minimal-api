## Таблица API

| Метод | URL | Назначение |
| :--- | :--- | :--- |
| GET | `/` | Проверка работы |
| GET | `/api/info` | Информация о приложении |
| GET | `/api/students` | Список всех студентов |
| GET | `/api/students/{id}` | Студент по ID |
| GET | `/api/students/search?query=...` | Поиск по ФИО |
| POST | `/api/students` | Создать студента |
| PUT | `/api/students/{id}` | Изменить студента |
| DELETE | `/api/students/{id}` | Удалить студента |