# VertaOderWebPage

# Требования

* **.NET 9 SDK** — скачайте с официального сайта Microsoft.
* **SQL Server** (LocalDB или Express) — для хранения данных.

### 1. Клонирование репозитория
```bash
git clone https://github.com
cd https://github.com/brosammi-cloud/VertaOderWebPage.git
```

### 2.Миграция БД
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```
### 3. Запуск 
1. Откройте файл `.sln`.
2. Нажмите **Run** (или F5).
