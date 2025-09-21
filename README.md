# Employee Management System

Система управления сотрудниками с использованием SQL Server базы данных и хранимых процедур для управления сотрудниками, статусами, отделами, должностями и статистикой.
## Установка и настройка

### 1. Настройка базы данных

1. **Запустите SQL Server**
   - Убедитесь, что ваш SQL Server запущен и работает
   - Подключитесь к экземпляру SQL Server через SSMS

2. **Выполните SQL скрипт**
   - Откройте файл `AllSQLScriptCommands.sql` в SQL Server Management Studio (SSMS)
   - Выполните весь скрипт нажатием F5 или кнопки "Execute"
   - Скрипт автоматически создаст:
     - База данных `EmployeeDB`
     - Таблицы: `status`, `deps`, `posts`, `persons`
     - Хранимые процедуры: `sp_GetStatuses`, `sp_GetDepartments`, `sp_GetPositions`, `sp_GetEmployees`, `sp_GetEmployeeStatistics`
     - Тестовые данные (10 сотрудников с различными статусами, отделами и должностями)

### 2. Настройка приложения

1. **Строка подключения**
   - В вашем приложении настройте строку подключения к базе `EmployeeDB`
   - Пример строки подключения:
     ```
     Server=localhost\SQLEXPRESS;Database=EmployeeDB;Integrated Security=true;
     ```

2. **Запуск приложения**
   - Скомпилируйте и запустите ваше приложение
   - Приложение должно подключиться к базе и отобразить данные о сотрудниках

---

## Структура базы данных

После выполнения скрипта будут созданы следующие таблицы:

- **status** - статусы сотрудников (Active, Inactive, On Leave)
- **deps** - отделы (IT Department, Finance Department, HR Department)  
- **posts** - должности (Developer, Accountant, HR Manager)
- **persons** - сотрудники с их персональными данными и привязками к статусам, отделам и должностям

---

## Доступные хранимые процедуры

- `sp_GetStatuses` - получить все статусы
- `sp_GetDepartments` - получить все отделы
- `sp_GetPositions` - получить все должности
- `sp_GetEmployees` - получить сотрудников с фильтрацией
- `sp_GetEmployeeStatistics` - получить статистику по сотрудникам за период

---
