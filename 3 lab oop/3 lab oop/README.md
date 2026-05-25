# Lab 3 OOP API

Готовый ASP.NET Core Web API проект на C#.

## Что внутри
- 3+ таблицы в БД:
  - Departments
  - Courses
  - Students
  - Enrollments
- Связи:
  - Department -> Courses: one-to-many
  - Student <-> Course: many-to-many через Enrollment
- CRUD для всех таблиц

## Как открыть в Visual Studio
1. Открой файл `Lab3Api.sln` из папки проекта.
2. Дождись восстановления NuGet-пакетов.
3. Запусти проект через `IIS Express` или `https`.
4. База SQLite создастся автоматически как `laboop.db` в папке проекта.

## Основные маршруты
- `GET /api/departments`
- `GET /api/departments/{id}`
- `POST /api/departments`
- `PUT /api/departments/{id}`
- `DELETE /api/departments/{id}`

- `GET /api/courses`
- `GET /api/courses/{id}`
- `POST /api/courses`
- `PUT /api/courses/{id}`
- `DELETE /api/courses/{id}`

- `GET /api/students`
- `GET /api/students/{id}`
- `POST /api/students`
- `PUT /api/students/{id}`
- `DELETE /api/students/{id}`

- `GET /api/enrollments`
- `GET /api/enrollments/{id}`
- `POST /api/enrollments`
- `PUT /api/enrollments/{id}`
- `DELETE /api/enrollments/{id}`

## Примеры JSON
### Department
```json
{ "name": "History" }
```

### Course
```json
{ "title": "Databases", "description": "SQL basics", "departmentId": 1 }
```

### Student
```json
{ "firstName": "Ivan", "lastName": "Petrov", "email": "ivan@example.com" }
```

### Enrollment
```json
{ "studentId": 1, "courseId": 2, "grade": 5 }
```
