IF DB_ID(N'АппетитБД') IS NOT NULL
BEGIN
    ALTER DATABASE [АппетитБД] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [АппетитБД];
END
GO

CREATE DATABASE [АппетитБД];
GO

USE [АппетитБД];
GO

CREATE TABLE [Роли]
(
    [КодРоли]      int IDENTITY(1,1) NOT NULL,
    [Наименование] nvarchar(50)      NOT NULL,
    CONSTRAINT [PK_Роли] PRIMARY KEY ([КодРоли]),
    CONSTRAINT [UQ_Роли_Наименование] UNIQUE ([Наименование])
);
GO

CREATE TABLE [Пользователи]
(
    [КодПользователя] int IDENTITY(1,1) NOT NULL,
    [Фамилия]         nvarchar(100)     NOT NULL,
    [Имя]             nvarchar(100)     NOT NULL,
    [Отчество]        nvarchar(100)     NULL,
    [Логин]           nvarchar(50)      NOT NULL,
    [КодРоли]         int               NOT NULL,
    CONSTRAINT [PK_Пользователи] PRIMARY KEY ([КодПользователя]),
    CONSTRAINT [UQ_Пользователи_Логин] UNIQUE ([Логин]),
    CONSTRAINT [FK_Пользователи_Роли] FOREIGN KEY ([КодРоли])
        REFERENCES [Роли] ([КодРоли]) ON DELETE NO ACTION ON UPDATE NO ACTION
);
GO

CREATE TABLE [Категории]
(
    [КодКатегории] int IDENTITY(1,1) NOT NULL,
    [Наименование] nvarchar(100)     NOT NULL,
    CONSTRAINT [PK_Категории] PRIMARY KEY ([КодКатегории]),
    CONSTRAINT [UQ_Категории_Наименование] UNIQUE ([Наименование])
);
GO

CREATE TABLE [Подкатегории]
(
    [КодПодкатегории] int IDENTITY(1,1) NOT NULL,
    [Наименование]    nvarchar(100)     NOT NULL,
    [КодКатегории]    int               NOT NULL,
    CONSTRAINT [PK_Подкатегории] PRIMARY KEY ([КодПодкатегории]),
    CONSTRAINT [UQ_Подкатегории_Категория_Наименование] UNIQUE ([КодКатегории], [Наименование]),
    CONSTRAINT [FK_Подкатегории_Категории] FOREIGN KEY ([КодКатегории])
        REFERENCES [Категории] ([КодКатегории]) ON DELETE NO ACTION ON UPDATE NO ACTION
);
GO

CREATE TABLE [Товары]
(
    [КодТовара]       int IDENTITY(1,1) NOT NULL,
    [Наименование]    nvarchar(200)     NOT NULL,
    [Производитель]   nvarchar(150)     NULL,
    [КодКатегории]    int               NOT NULL,
    [КодПодкатегории] int               NOT NULL,
    [Описание]        nvarchar(max)     NULL,
    [Состав]          nvarchar(max)     NULL,
    [ПутьИзображения] nvarchar(260)     NULL,
    [Цена]            decimal(18,2)     NOT NULL,
    [СкидкаПроцент]   decimal(5,2)      NOT NULL CONSTRAINT [DF_Товары_Скидка] DEFAULT (0),
    CONSTRAINT [PK_Товары] PRIMARY KEY ([КодТовара]),
    CONSTRAINT [FK_Товары_Категории] FOREIGN KEY ([КодКатегории])
        REFERENCES [Категории] ([КодКатегории]) ON DELETE NO ACTION ON UPDATE NO ACTION,
    CONSTRAINT [FK_Товары_Подкатегории] FOREIGN KEY ([КодПодкатегории])
        REFERENCES [Подкатегории] ([КодПодкатегории]) ON DELETE NO ACTION ON UPDATE NO ACTION,
    CONSTRAINT [CK_Товары_Цена] CHECK ([Цена] >= 0),
    CONSTRAINT [CK_Товары_Скидка] CHECK ([СкидкаПроцент] >= 0 AND [СкидкаПроцент] <= 100)
);
GO

CREATE TABLE [Фасовки]
(
    [КодФасовки] int IDENTITY(1,1) NOT NULL,
    [Значение]   nvarchar(50)      NOT NULL,
    CONSTRAINT [PK_Фасовки] PRIMARY KEY ([КодФасовки]),
    CONSTRAINT [UQ_Фасовки_Значение] UNIQUE ([Значение])
);
GO

CREATE TABLE [ТоварныеПозиции]
(
    [КодПозиции] int IDENTITY(1,1) NOT NULL,
    [КодТовара]  int               NOT NULL,
    [КодФасовки] int               NOT NULL,
    [Остаток]    int               NOT NULL,
    CONSTRAINT [PK_ТоварныеПозиции] PRIMARY KEY ([КодПозиции]),
    CONSTRAINT [UQ_ТоварныеПозиции_Товар_Фасовка] UNIQUE ([КодТовара], [КодФасовки]),
    CONSTRAINT [FK_ТоварныеПозиции_Товары] FOREIGN KEY ([КодТовара])
        REFERENCES [Товары] ([КодТовара]) ON DELETE NO ACTION ON UPDATE NO ACTION,
    CONSTRAINT [FK_ТоварныеПозиции_Фасовки] FOREIGN KEY ([КодФасовки])
        REFERENCES [Фасовки] ([КодФасовки]) ON DELETE NO ACTION ON UPDATE NO ACTION,
    CONSTRAINT [CK_ТоварныеПозиции_Остаток] CHECK ([Остаток] >= 0)
);
GO

CREATE TABLE [Клиенты]
(
    [КодКлиента] int IDENTITY(1,1) NOT NULL,
    [Фамилия]    nvarchar(100)     NOT NULL,
    [Имя]        nvarchar(100)     NOT NULL,
    [Отчество]   nvarchar(100)     NULL,
    CONSTRAINT [PK_Клиенты] PRIMARY KEY ([КодКлиента])
);
GO

CREATE TABLE [Заказы]
(
    [КодЗаказа]   int IDENTITY(1,1) NOT NULL,
    [НомерЗаказа] nvarchar(30)      NOT NULL,
    [ДатаЗаказа]  date              NOT NULL,
    [КодКлиента]  int               NOT NULL,
    CONSTRAINT [PK_Заказы] PRIMARY KEY ([КодЗаказа]),
    CONSTRAINT [UQ_Заказы_НомерЗаказа] UNIQUE ([НомерЗаказа]),
    CONSTRAINT [FK_Заказы_Клиенты] FOREIGN KEY ([КодКлиента])
        REFERENCES [Клиенты] ([КодКлиента]) ON DELETE NO ACTION ON UPDATE NO ACTION
);
GO

CREATE TABLE [СоставЗаказа]
(
    [КодПозицииЗаказа] int IDENTITY(1,1) NOT NULL,
    [КодЗаказа]        int               NOT NULL,
    [КодПозиции]       int               NOT NULL,
    [Количество]       int               NOT NULL,
    [ЦенаЗаЕдиницу]    decimal(18,2)     NOT NULL,
    CONSTRAINT [PK_СоставЗаказа] PRIMARY KEY ([КодПозицииЗаказа]),
    CONSTRAINT [FK_СоставЗаказа_Заказы] FOREIGN KEY ([КодЗаказа])
        REFERENCES [Заказы] ([КодЗаказа]) ON DELETE CASCADE ON UPDATE NO ACTION,
    CONSTRAINT [FK_СоставЗаказа_ТоварныеПозиции] FOREIGN KEY ([КодПозиции])
        REFERENCES [ТоварныеПозиции] ([КодПозиции]) ON DELETE NO ACTION ON UPDATE NO ACTION,
    CONSTRAINT [CK_СоставЗаказа_Количество] CHECK ([Количество] > 0),
    CONSTRAINT [CK_СоставЗаказа_ЦенаЗаЕдиницу] CHECK ([ЦенаЗаЕдиницу] >= 0)
);
GO

INSERT INTO [Роли] ([Наименование]) VALUES
(N'Пользователь'),
(N'Менеджер'),
(N'Администратор');

INSERT INTO [Пользователи] ([Фамилия], [Имя], [Отчество], [Логин], [КодРоли])
VALUES
(N'Соколов',   N'Иван',    N'Петрович',    N'admin_ip',      3),
(N'Морозова',  N'Елена',   N'Сергеевна',   N'admin_deputy',  3),
(N'Кузнецов',  N'Алексей', N'Игоревич',    N'it_manager',    2),
(N'Попова',    N'Ольга',   N'Викторовна',  N'manager_2',     2),
(N'Васильев',  N'Дмитрий', N'Андреевич',   N'manager_3',     2),
(N'Иванова',   N'Анна',    N'Михайловна',  N'seller_1',      1),
(N'Петрова',   N'Мария',   N'Алексеевна',  N'seller_2',      1),
(N'Сидоров',   N'Павел',   N'Николаевич',  N'seller_3',      1),
(N'Смирнова',  N'Татьяна', N'Олеговна',    N'user_4',        1),
(N'Орлов',     N'Сергей',  N'Владимирович',N'user_5',        1),
(N'Козлова',   N'Наталья', N'Дмитриевна',  N'user_6',        1),
(N'Новиков',   N'Андрей',  N'Петрович',    N'user_7',        1),
(N'Фёдорова',  N'Ирина',   N'Сергеевна',   N'user_8',        1),
(N'Волков',    N'Максим',  N'Александрович',N'user_9',       1),
(N'Егорова',   N'Светлана',N'Ивановна',    N'user_10',       1);

INSERT INTO [Категории] ([Наименование]) VALUES
(N'Молочные продукты'),
(N'Хлеб и выпечка'),
(N'Бакалея'),
(N'Напитки');

INSERT INTO [Подкатегории] ([Наименование], [КодКатегории]) VALUES
(N'Молоко и сливки',            1),
(N'Кисломолочные продукты',     1),
(N'Сыры',                       1),
(N'Хлеб',                       2),
(N'Булочные изделия',           2),
(N'Крупы и макароны',           3),
(N'Сахар и соль',               3),
(N'Консервы',                   3),
(N'Вода и соки',                4),
(N'Чай и кофе',                 4);

INSERT INTO [Фасовки] ([Значение]) VALUES
(N'200 г'), (N'400 г'), (N'500 г'), (N'1 кг'), (N'500 мл'), (N'1 л'), (N'1,5 л');

INSERT INTO [Товары] ([Наименование], [Производитель], [КодКатегории], [КодПодкатегории], [Описание], [Состав], [ПутьИзображения], [Цена], [СкидкаПроцент]) VALUES
(N'Молоко "Домик в деревне"',      N'Вимм-Билль-Данн', 1, 1, N'Пастеризованное молоко',        N'Молоко цельное',            N'images/milk_domik.jpg',   89.90,  0),
(N'Молоко "Простоквашино"',        N'Данон',           1, 1, N'Молоко питьевое',               N'Молоко цельное',            N'images/milk_prost.jpg',   95.00,  5),
(N'Кефир "Активиа"',               N'Данон',           1, 2, N'Кефир классический',            N'Молоко, закваска',          N'images/kefir_akt.jpg',    78.50,  0),
(N'Сметана "Савушкин"',            N'Савушкин',        1, 2, N'Сметана 15%',                   N'Сливки, закваска',          N'images/smetana_sav.jpg', 129.00, 10),
(N'Сыр "Российский"',              N'Сырный дом',      1, 3, N'Сыр полутвёрдый',               N'Молоко нормализованное',    N'images/cheese_rus.jpg',  349.00,  0),
(N'Сыр "Гауда"',                   N'Лакталис',        1, 3, N'Сыр твёрдый',                   N'Молоко, соль, закваска',    NULL,                      419.00,  0),
(N'Хлеб "Бородинский"',            N'Хлебозавод №1',   2, 4, N'Хлеб ржано-пшеничный',          N'Мука ржаная, пшеничная',    N'images/bread_borod.jpg',  45.00,  0),
(N'Хлеб "Белый"',                  N'Хлебозавод №1',   2, 4, N'Хлеб пшеничный',                N'Мука пшеничная',            N'images/bread_white.jpg',  39.00,  0),
(N'Батон "Нарезной"',              N'Хлебозавод №1',   2, 5, N'Батон пшеничный',               N'Мука пшеничная',            N'images/baton.jpg',        42.00,  0),
(N'Булочка "Сдобная"',             N'Пекарня "Аппетит"',2, 5, N'Булочка с изюмом',              N'Мука, сахар, изюм',         NULL,                       25.00,  0),
(N'Гречка "Увелка"',               N'Увелка',          3, 6, N'Крупа гречневая ядрица',        N'Гречка',                    N'images/grechka.jpg',      99.00,  5),
(N'Рис "Мистраль"',                N'Мистраль',        3, 6, N'Рис длиннозёрный',              N'Рис',                       N'images/rice.jpg',        115.00,  0),
(N'Макароны "Макфа"',              N'Макфа',           3, 6, N'Макароны из твёрдых сортов',    N'Мука из твёрдой пшеницы',   N'images/pasta_makfa.jpg',  89.00,  0),
(N'Сахар "Русский сахар"',         N'Русский сахар',   3, 7, N'Сахар белый',                   N'Сахар',                     N'images/sugar.jpg',        75.00,  0),
(N'Соль "Илецкая"',                N'Илецксоль',       3, 7, N'Соль поваренная',               N'Соль',                      N'images/salt.jpg',         22.00,  0),
(N'Тушёнка "Главпродукт"',         N'Главпродукт',     3, 8, N'Консервы мясные',               N'Говядина, жир, специи',     N'images/tushenka.jpg',    189.00,  0),
(N'Горошек "Bonduelle"',           N'Bonduelle',       3, 8, N'Горошек зелёный',               N'Горошек, вода, сахар, соль',N'images/goroshek.jpg',     79.00,  0),
(N'Вода "Святой источник"',        N'Святой источник', 4, 9, N'Вода питьевая негазированная',  N'Вода',                      N'images/water_sv.jpg',     35.00,  0),
(N'Сок "Добрый"',                  N'Мултон',          4, 9, N'Сок апельсиновый',              N'Сок апельсиновый',          N'images/sok_dobry.jpg',    89.90, 10),
(N'Чай "Lipton"',                  N'Unilever',        4, 10,N'Чай чёрный байховый',           N'Чай',                       N'images/tea_lipton.jpg',  129.00,  0),
(N'Кофе "Жокей"',                  N'Оримэ Трэйд',     4, 10,N'Кофе натуральный молотый',      N'Кофе',                      NULL,                      259.00,  0),
(N'Кофе "Нескафе"',                N'Nestle',          4, 10,N'Кофе растворимый',              N'Кофе',                      N'images/coffee_nes.jpg',  329.00,  5);

INSERT INTO [ТоварныеПозиции] ([КодТовара], [КодФасовки], [Остаток]) VALUES
(1, 5, 40), (1, 6, 25), (1, 7, 3),
(2, 5, 30), (2, 6, 18), (2, 7, 12),
(3, 5, 22), (3, 6, 15),
(4, 1, 2),  (4, 2, 14), (4, 5, 10),
(5, 1, 8),  (5, 2, 12),
(6, 1, 1),  (6, 2, 9), (6, 3, 6),
(7, 2, 20), (7, 3, 15),
(8, 2, 25), (8, 3, 10),
(9, 2, 18), (9, 3, 3),
(10,2, 30), (10,3, 12),
(11, 2, 16), (11, 4, 8),
(12, 2, 14), (12, 4, 6),
(13, 2, 12), (13, 3, 10), (13, 4, 5),
(14, 3, 7),  (14, 4, 2),
(15, 3, 20),
(16, 2, 9),  (16, 3, 6),
(17, 2, 11), (17, 3, 8),
(18, 5, 50), (18, 6, 35), (18, 7, 20),
(19, 5, 24), (19, 6, 16), (19, 7, 10),
(20, 1, 13), (20, 2, 9),
(21, 1, 7),  (21, 2, 3),
(22, 1, 5),  (22, 2, 8);

INSERT INTO [Клиенты] ([Фамилия], [Имя], [Отчество]) VALUES
(N'Абрамов',  N'Пётр',     N'Сергеевич'),
(N'Белова',   N'Ольга',    N'Ивановна'),
(N'Григорьев',N'Андрей',   N'Павлович'),
(N'Дмитриева',N'Екатерина',N'Алексеевна'),
(N'Ершов',    N'Николай',  N'Петрович'),
(N'Жукова',   N'Анна',     N'Дмитриевна'),
(N'Зайцев',   N'Михаил',   N'Юрьевич'),
(N'Ильина',   N'Марина',   N'Сергеевна'),
(N'Киселёв',  N'Олег',     N'Владимирович'),
(N'Лебедева', N'Светлана', N'Николаевна');

INSERT INTO [Заказы] ([НомерЗаказа], [ДатаЗаказа], [КодКлиента]) VALUES
(N'ORD-0001', DATEADD(month, 0, CAST(GETDATE() AS date)), 1),
(N'ORD-0002', DATEADD(month, 0, CAST(GETDATE() AS date)), 2),
(N'ORD-0003', DATEADD(month, 0, CAST(GETDATE() AS date)), 3),
(N'ORD-0004', DATEADD(month, 0, CAST(GETDATE() AS date)), 4),
(N'ORD-0005', DATEADD(month, 0, CAST(GETDATE() AS date)), 5),
(N'ORD-0006', DATEADD(month, 0, CAST(GETDATE() AS date)), 6),
(N'ORD-0007', DATEADD(month, 0, CAST(GETDATE() AS date)), 7),
(N'ORD-0008', DATEADD(month, 0, CAST(GETDATE() AS date)), 8),
(N'ORD-0009', DATEADD(month, 0, CAST(GETDATE() AS date)), 9),
(N'ORD-0010', DATEADD(month, 0, CAST(GETDATE() AS date)), 10),
(N'ORD-0011', DATEADD(month, -1, CAST(GETDATE() AS date)), 1),
(N'ORD-0012', DATEADD(month, -1, CAST(GETDATE() AS date)), 2),
(N'ORD-0013', DATEADD(month, -1, CAST(GETDATE() AS date)), 3),
(N'ORD-0014', DATEADD(month, -1, CAST(GETDATE() AS date)), 4),
(N'ORD-0015', DATEADD(month, -1, CAST(GETDATE() AS date)), 5),
(N'ORD-0016', DATEADD(month, -1, CAST(GETDATE() AS date)), 6),
(N'ORD-0017', DATEADD(month, -1, CAST(GETDATE() AS date)), 7),
(N'ORD-0018', DATEADD(month, -1, CAST(GETDATE() AS date)), 8),
(N'ORD-0019', DATEADD(month, -1, CAST(GETDATE() AS date)), 9),
(N'ORD-0020', DATEADD(month, -1, CAST(GETDATE() AS date)), 10),
(N'ORD-0021', DATEADD(month, -1, CAST(GETDATE() AS date)), 1),
(N'ORD-0022', DATEADD(month, -1, CAST(GETDATE() AS date)), 2),
(N'ORD-0023', DATEADD(month, -2, CAST(GETDATE() AS date)), 3),
(N'ORD-0024', DATEADD(month, -2, CAST(GETDATE() AS date)), 4),
(N'ORD-0025', DATEADD(month, -2, CAST(GETDATE() AS date)), 5),
(N'ORD-0026', DATEADD(month, -2, CAST(GETDATE() AS date)), 6),
(N'ORD-0027', DATEADD(month, -2, CAST(GETDATE() AS date)), 7),
(N'ORD-0028', DATEADD(month, -2, CAST(GETDATE() AS date)), 8),
(N'ORD-0029', DATEADD(month, -2, CAST(GETDATE() AS date)), 9),
(N'ORD-0030', DATEADD(month, -2, CAST(GETDATE() AS date)), 10);

INSERT INTO [СоставЗаказа] ([КодЗаказа], [КодПозиции], [Количество], [ЦенаЗаЕдиницу])
SELECT v.КодЗаказа, v.КодПозиции, v.Количество,
       p.[Цена] * (1 - p.[СкидкаПроцент]/100.0)
FROM (VALUES
    (1, 1, 2), (1, 7, 1), (1, 19, 3),
    (2, 2, 1), (2, 10, 2),
    (3, 4, 2), (3, 13, 1),
    (4, 5, 1), (4, 16, 1),
    (5, 6, 1), (5, 20, 2),
    (6, 8, 2), (6, 22, 1),
    (7, 9, 1), (7, 25, 2),
    (8, 11, 1), (8, 28, 1),
    (9, 12, 2), (9, 31, 1),
    (10,14, 1), (10,34, 2),
    (11, 1, 1), (11, 7, 2), (11, 22, 1),
    (12, 2, 2), (12, 10, 1),
    (13, 3, 1), (13, 16, 1),
    (14, 4, 1), (14, 19, 2),
    (15, 5, 2), (15, 25, 1),
    (16, 6, 1), (16, 28, 1),
    (17, 8, 1), (17, 31, 1),
    (18, 9, 2), (18, 34, 1),
    (19, 11, 1), (19, 13, 1),
    (20, 12, 1), (20, 14, 1),
    (21, 1, 1), (21, 20, 1),
    (22, 2, 1), (22, 22, 1),
    (23, 3, 1), (23, 25, 1),
    (24, 4, 1), (24, 28, 1),
    (25, 5, 1), (25, 31, 1),
    (26, 6, 1), (26, 34, 1),
    (27, 7, 1), (27, 10, 1),
    (28, 8, 1), (28, 16, 1),
    (29, 9, 1), (29, 19, 1),
    (30, 11, 1), (30, 22, 1)
) AS v(КодЗаказа, КодПозиции, Количество)
JOIN [ТоварныеПозиции] pi ON pi.[КодПозиции] = v.КодПозиции
JOIN [Товары] p ON p.[КодТовара] = pi.[КодТовара];

SELECT p.[КодТовара], p.[Наименование], c.[Наименование] AS Категория,
       sc.[Наименование] AS Подкатегория,
       p.[Цена], p.[СкидкаПроцент],
       CAST(p.[Цена] * (1 - p.[СкидкаПроцент]/100.0) AS decimal(18,2)) AS ЦенаСоСкидкой,
       SUM(pi.[Остаток]) AS СуммарныйОстаток
FROM [Товары] p
JOIN [Категории] c ON c.[КодКатегории] = p.[КодКатегории]
JOIN [Подкатегории] sc ON sc.[КодПодкатегории] = p.[КодПодкатегории]
JOIN [ТоварныеПозиции] pi ON pi.[КодТовара] = p.[КодТовара]
GROUP BY p.[КодТовара], p.[Наименование], c.[Наименование], sc.[Наименование],
         p.[Цена], p.[СкидкаПроцент];

DECLARE @НачалоМесяца date = DATEFROMPARTS(YEAR(DATEADD(month,-1,GETDATE())),
                                            MONTH(DATEADD(month,-1,GETDATE())), 1);
DECLARE @КонецМесяца date = EOMONTH(@НачалоМесяца);
SELECT p.[КодТовара], p.[Наименование]
FROM [Товары] p
WHERE NOT EXISTS (
    SELECT 1
    FROM [СоставЗаказа] oi
    JOIN [Заказы] o ON o.[КодЗаказа] = oi.[КодЗаказа]
    JOIN [ТоварныеПозиции] pi ON pi.[КодПозиции] = oi.[КодПозиции]
    WHERE pi.[КодТовара] = p.[КодТовара]
      AND o.[ДатаЗаказа] BETWEEN @НачалоМесяца AND @КонецМесяца
);

SELECT pi.[КодПозиции], p.[Наименование], s.[Значение], pi.[Остаток]
FROM [ТоварныеПозиции] pi
JOIN [Товары] p ON p.[КодТовара] = pi.[КодТовара]
JOIN [Фасовки] s ON s.[КодФасовки] = pi.[КодФасовки]
WHERE pi.[Остаток] <= 3;

GO