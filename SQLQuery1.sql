-- Создаём базу данных
CREATE DATABASE RestaurantMyau;
GO

USE RestaurantMyau;
GO

-- Таблица пользователей
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Login NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);
GO

-- Таблица меню
CREATE TABLE MenuItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
GO

-- Таблица столиков
CREATE TABLE Tables (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TableNumber INT NOT NULL,
    Seats INT NOT NULL,
    IsBooked BIT DEFAULT 0
);
GO

-- Таблица сувениров
CREATE TABLE Souvenirs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
GO

-- Тестовые данные
INSERT INTO Users (Login, Password) VALUES ('admin', '1234');

INSERT INTO MenuItems (Name, Category, Price) VALUES 
('Борщ', 'Горячее', 350),
('Котлета по-киевски', 'Горячее', 420),
('Цезарь с курицей', 'Салаты', 280),
('Греческий салат', 'Салаты', 260),
('Чай', 'Напитки', 120),
('Кофе', 'Напитки', 180),
('Лимонад', 'Напитки', 150);

INSERT INTO Tables (TableNumber, Seats, IsBooked) VALUES 
(1, 4, 0),
(2, 2, 0),
(3, 6, 1),
(4, 4, 0);

INSERT INTO Souvenirs (Name, Price) VALUES 
('Кружка Мяу', 500),
('Магнит кот', 150),
('Блокнот Мяу', 300),
('Брелок кот', 200);
GO