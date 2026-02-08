using System;
using Microsoft.Data.Sqlite;

namespace ServiceMaterialsAccounting.Data
{
    public static class Database
    {
        public static string connectionString = "Data Source=database.db";
        public static bool isInitialized = false; // Флаг для отслеживания инициализации

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static void Initialize()
        {
            // Проверяем, не инициализировали ли мы уже базу
            if (isInitialized)
            {
                Console.WriteLine("База уже инициализирована, пропускаем...");
                return;
            }

            try
            {
                using var connection = GetConnection();
                connection.Open();

                string sql = @"
                -- Создаем таблицу Users
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT UNIQUE,
                    Password TEXT
                );

                -- Создаем таблицу Suppliers
                CREATE TABLE IF NOT EXISTS Suppliers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT UNIQUE,  -- UNIQUE чтобы избежать дубликатов
                    Phone TEXT,
                    Email TEXT,
                    Address TEXT
                );

                -- Создаем таблицу Materials
                CREATE TABLE IF NOT EXISTS Materials (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT UNIQUE,  -- UNIQUE чтобы избежать дубликатов
                    Category TEXT,
                    Quantity INTEGER,
                    MinQuantity INTEGER,
                    SupplierId INTEGER,
                    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
                );

                -- Создаем таблицу операций
                CREATE TABLE IF NOT EXISTS MaterialOperations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MaterialId INTEGER,
                    SupplierId INTEGER,
                    OperationType TEXT,
                    Quantity INTEGER,
                    Date TEXT,
                    Employee TEXT
                );
                ";

                using var cmd = new SqliteCommand(sql, connection);
                cmd.ExecuteNonQuery();

                // Добавляем тестовые данные ТОЛЬКО если таблицы пустые
                AddTestDataIfNeeded(connection);

                // Удаляем дубликаты на всякий случай
                RemoveAllDuplicates(connection);

                isInitialized = true; // Отмечаем что инициализировали
                Console.WriteLine("База данных успешно инициализирована");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации БД: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void AddTestDataIfNeeded(SqliteConnection connection)
        {
            try
            {
                // Проверяем, есть ли уже пользователи
                string checkUsersSql = "SELECT COUNT(*) FROM Users";
                using var checkUsersCmd = new SqliteCommand(checkUsersSql, connection);
                int userCount = Convert.ToInt32(checkUsersCmd.ExecuteScalar());

                if (userCount == 0)
                {
                    Console.WriteLine("Добавляем тестового пользователя...");
                    AddTestUser(connection);
                }

                // Проверяем, есть ли уже поставщики
                string checkSuppliersSql = "SELECT COUNT(*) FROM Suppliers";
                using var checkSuppliersCmd = new SqliteCommand(checkSuppliersSql, connection);
                int supplierCount = Convert.ToInt32(checkSuppliersCmd.ExecuteScalar());

                if (supplierCount == 0)
                {
                    Console.WriteLine("Добавляем тестовых поставщиков...");
                    AddTestSuppliers(connection);
                }

                // Проверяем, есть ли уже материалы
                string checkMaterialsSql = "SELECT COUNT(*) FROM Materials";
                using var checkMaterialsCmd = new SqliteCommand(checkMaterialsSql, connection);
                int materialCount = Convert.ToInt32(checkMaterialsCmd.ExecuteScalar());

                if (materialCount == 0)
                {
                    Console.WriteLine("Добавляем тестовые материалы...");
                    AddTestMaterials(connection);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении тестовых данных: {ex.Message}");
            }
        }

        public static void AddTestUser(SqliteConnection connection)
        {
            try
            {
                string sql = @"
                    INSERT OR IGNORE INTO Users (Login, Password)
                    VALUES ('admin', 'admin')";

                using var cmd = new SqliteCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении пользователя: {ex.Message}");
            }
        }

        public static void AddTestSuppliers(SqliteConnection connection)
        {
            try
            {
                string sql = @"
                    INSERT OR IGNORE INTO Suppliers (Name, Phone, Email, Address)
                    VALUES
                        ('ООО ""Комплект-Сервис""', '+7 (495) 123-45-67', 'info@komplektservice.ru', 'г. Москва, ул. Примерная, д. 1'),
                        ('ТехноПоставка', '+7 (495) 234-56-78', 'sales@technopostavka.ru', 'г. Москва, ул. Электронная, д. 5'),
                        ('СервисКомплект', '+7 (495) 345-67-89', 'contact@servicekomplekt.ru', 'г. Москва, ул. Сервисная, д. 10'),
                        ('IT-Поставка', '+7 (495) 456-78-90', 'support@itpostavka.ru', 'г. Москва, ул. Техно, д. 15'),
                        ('ОфисСнаб', '+7 (495) 567-89-01', 'office@ofis-snab.ru', 'г. Москва, ул. Офисная, д. 20');
                ";

                using var cmd = new SqliteCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении поставщиков: {ex.Message}");
            }
        }

        public static void AddTestMaterials(SqliteConnection connection)
        {
            try
            {
                string sql = @"
                    INSERT OR IGNORE INTO Materials (Name, Category, Quantity, MinQuantity, SupplierId)
                    VALUES
                        ('SSD 500GB', 'Комплектующие', 30, 5, 1),
                        ('Жесткий диск 1TB', 'Комплектующие', 20, 5, 1),
                        ('Оперативная память 8GB', 'Комплектующие', 50, 10, 2),
                        ('Блок питания 500W', 'Комплектующие', 15, 3, 2),
                        ('Процессор Intel i5', 'Комплектующие', 10, 2, 3),
                        ('Видеокарта GTX 1660', 'Комплектующие', 5, 1, 3),
                        ('Кабель SATA', 'Расходные материалы', 100, 20, 4),
                        ('Винты для ПК', 'Расходные материалы', 500, 100, 4),
                        ('Термопаста', 'Расходные материалы', 50, 10, 5),
                        ('Чистящие салфетки', 'Принадлежности', 200, 50, 5),
                        ('Картридж для принтера HP 1010', 'Расходные материалы', 25, 5, 1),
                        ('Бумага A4 500л', 'Расходные материалы', 30, 5, 2),
                        ('Кабель-органайзер', 'Принадлежности', 40, 10, 3),
                        ('Клавиатура USB', 'Комплектующие', 15, 3, 4),
                        ('Мышь USB', 'Комплектующие', 20, 5, 5),
                        ('Монитор 24""', 'Комплектующие', 10, 2, 1),
                        ('Сетевой фильтр', 'Принадлежности', 25, 5, 2),
                        ('Патч-корд 1м', 'Расходные материалы', 60, 10, 3),
                        ('Винты для ноутбука', 'Расходные материалы', 300, 50, 4),
                        ('Термопрокладка', 'Принадлежности', 40, 10, 5);
                ";

                using var cmd = new SqliteCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении материалов: {ex.Message}");
            }
        }

        public static void RemoveAllDuplicates(SqliteConnection connection)
        {
            try
            {
                Console.WriteLine("Проверка на дубликаты...");

                // Удаляем дубликаты поставщиков
                RemoveDuplicateSuppliers(connection);

                // Удаляем дубликаты материалов
                RemoveDuplicateMaterials(connection);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении дубликатов: {ex.Message}");
            }
        }

        public static void RemoveDuplicateSuppliers(SqliteConnection connection)
        {
            try
            {
                // Проверяем есть ли дубликаты поставщиков
                string checkDuplicatesSql = @"
                    SELECT Name, COUNT(*) as count 
                    FROM Suppliers 
                    GROUP BY Name 
                    HAVING COUNT(*) > 1";

                using var checkCmd = new SqliteCommand(checkDuplicatesSql, connection);
                using var reader = checkCmd.ExecuteReader();

                bool hasDuplicates = false;
                while (reader.Read())
                {
                    hasDuplicates = true;
                    Console.WriteLine($"Найден дубликат поставщика: {reader["Name"]} ({reader["count"]} раз)");
                }

                if (hasDuplicates)
                {
                    Console.WriteLine("Удаляем дубликаты поставщиков...");

                    // Создаем временную таблицу без дубликатов
                    string removeSql = @"
                        CREATE TEMPORARY TABLE SuppliersTemp AS 
                        SELECT MIN(Id) as Id, Name, Phone, Email, Address
                        FROM Suppliers 
                        GROUP BY Name;
                        
                        DELETE FROM Suppliers;
                        
                        INSERT INTO Suppliers (Id, Name, Phone, Email, Address)
                        SELECT Id, Name, Phone, Email, Address FROM SuppliersTemp;
                        
                        DROP TABLE SuppliersTemp;
                    ";

                    using var cmd = new SqliteCommand(removeSql, connection);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Дубликаты поставщиков удалены");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении дубликатов поставщиков: {ex.Message}");
            }
        }

        public static void RemoveDuplicateMaterials(SqliteConnection connection)
        {
            try
            {
                // Проверяем есть ли дубликаты материалов
                string checkDuplicatesSql = @"
                    SELECT Name, COUNT(*) as count 
                    FROM Materials 
                    GROUP BY Name 
                    HAVING COUNT(*) > 1";

                using var checkCmd = new SqliteCommand(checkDuplicatesSql, connection);
                using var reader = checkCmd.ExecuteReader();

                bool hasDuplicates = false;
                while (reader.Read())
                {
                    hasDuplicates = true;
                    Console.WriteLine($"Найден дубликат материала: {reader["Name"]} ({reader["count"]} раз)");
                }

                if (hasDuplicates)
                {
                    Console.WriteLine("Удаляем дубликаты материалов...");

                    // Создаем временную таблицу без дубликатов
                    string removeSql = @"
                        CREATE TEMPORARY TABLE MaterialsTemp AS 
                        SELECT MIN(Id) as Id, Name, Category, Quantity, MinQuantity, SupplierId
                        FROM Materials 
                        GROUP BY Name;
                        
                        DELETE FROM Materials;
                        
                        INSERT INTO Materials (Id, Name, Category, Quantity, MinQuantity, SupplierId)
                        SELECT Id, Name, Category, Quantity, MinQuantity, SupplierId FROM MaterialsTemp;
                        
                        DROP TABLE MaterialsTemp;
                    ";

                    using var cmd = new SqliteCommand(removeSql, connection);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Дубликаты материалов удалены");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении дубликатов материалов: {ex.Message}");
            }
        }

        // Метод для полной очистки базы (только для отладки)
        public static void CleanDatabase()
        {
            try
            {
                isInitialized = false; // Сбрасываем флаг

                using var connection = GetConnection();
                connection.Open();

                // Очищаем таблицы (но не удаляем структуру)
                string cleanSql = @"
                    DELETE FROM Users;
                    DELETE FROM Suppliers;
                    DELETE FROM Materials;
                    DELETE FROM MaterialOperations;
                    
                    -- Сбрасываем автоинкремент
                    DELETE FROM sqlite_sequence WHERE name IN ('Users', 'Suppliers', 'Materials', 'MaterialOperations');
                ";

                using var cmd = new SqliteCommand(cleanSql, connection);
                cmd.ExecuteNonQuery();

                // Добавляем тестовые данные заново
                AddTestDataIfNeeded(connection);

                MessageBox.Show("База данных очищена и заполнена тестовыми данными", "Информация");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка очистки базы: {ex.Message}", "Ошибка");
            }
        }

        // Метод для полного пересоздания базы
        public static void RecreateDatabase()
        {
            try
            {
                isInitialized = false;

                // Удаляем файл базы данных
                if (System.IO.File.Exists("database.db"))
                {
                    System.IO.File.Delete("database.db");
                    Console.WriteLine("Старая база данных удалена");
                }

                // Создаем новую
                Initialize();
                MessageBox.Show("База данных пересоздана", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка пересоздания базы: {ex.Message}", "Ошибка");
            }
        }
        public static void CleanOperations()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();

                string sql = "DELETE FROM MaterialOperations";
                using var cmd = new SqliteCommand(sql, connection);
                int rowsDeleted = cmd.ExecuteNonQuery();

                Console.WriteLine($"Удалено {rowsDeleted} операций");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка очистки операций: {ex.Message}");
            }
        }
    }
}