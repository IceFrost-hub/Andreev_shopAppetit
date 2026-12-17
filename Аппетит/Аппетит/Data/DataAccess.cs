using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Аппетит.Data
{
    public static class DataAccess
    {
        
        public static User GetUserByLogin(string login)
        {
            const string sql = @"
                SELECT u.[КодПользователя], u.[Фамилия], u.[Имя], u.[Отчество],
                       u.[Логин], u.[КодРоли], r.[Наименование] AS RoleName
                FROM [Пользователи] u
                JOIN [Роли] r ON r.[КодРоли] = u.[КодРоли]
                WHERE u.[Логин] = @Login";

            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@Login", SqlDbType.NVarChar, 50) { Value = login });
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new User
                    {
                        UserId = r.GetInt32(0),
                        LastName = r.GetString(1),
                        FirstName = r.GetString(2),
                        MiddleName = r.IsDBNull(3) ? null : r.GetString(3),
                        Login = r.GetString(4),
                        RoleId = r.GetInt32(5),
                        RoleName = r.GetString(6)
                    };
                }
            }
        }

        public static List<ProductView> GetCatalog(
            string search, int? categoryId, int? subcategoryId,
            bool lowStockOnly, string sortColumn, bool sortAsc)
        {
            string orderBy;
            switch (sortColumn)
            {
                case "Наименование": orderBy = "p.[Наименование]"; break;
                case "Цена": orderBy = "p.[Цена]"; break;
                case "Остаток": orderBy = "SUM(pi.[Остаток])"; break;
                default: orderBy = "p.[Наименование]"; break;
            }
            string dir = sortAsc ? "ASC" : "DESC";

            string sql = @"
                SELECT p.[КодТовара], p.[Наименование], p.[Производитель],
                       c.[Наименование] AS CategoryName,
                       sc.[Наименование] AS SubcategoryName,
                       p.[Цена], p.[СкидкаПроцент],
                       CAST(p.[Цена] * (1 - p.[СкидкаПроцент]/100.0) AS decimal(18,2)) AS PriceWithDiscount,
                       SUM(pi.[Остаток]) AS TotalStock,
                       p.[ПутьИзображения]
                FROM [Товары] p
                JOIN [Категории] c ON c.[КодКатегории] = p.[КодКатегории]
                JOIN [Подкатегории] sc ON sc.[КодПодкатегории] = p.[КодПодкатегории]
                JOIN [ТоварныеПозиции] pi ON pi.[КодТовара] = p.[КодТовара]
                WHERE (@Search IS NULL OR p.[Наименование] LIKE @Search)
                  AND (@CatId IS NULL OR p.[КодКатегории] = @CatId)
                  AND (@SubId IS NULL OR p.[КодПодкатегории] = @SubId)
                GROUP BY p.[КодТовара], p.[Наименование], p.[Производитель],
                         c.[Наименование], sc.[Наименование], p.[Цена],
                         p.[СкидкаПроцент], p.[ПутьИзображения]
                HAVING (@LowStockOnly = 0 OR SUM(pi.[Остаток]) <= 3)
                ORDER BY " + orderBy + " " + dir;

            var result = new List<ProductView>();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 200)
                { Value = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : "%" + search + "%" });
                cmd.Parameters.Add(new SqlParameter("@CatId", SqlDbType.Int)
                { Value = (object)categoryId ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@SubId", SqlDbType.Int)
                { Value = (object)subcategoryId ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@LowStockOnly", SqlDbType.Bit)
                { Value = lowStockOnly });
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        result.Add(new ProductView
                        {
                            ProductId = r.GetInt32(0),
                            ProductName = r.GetString(1),
                            Manufacturer = r.IsDBNull(2) ? null : r.GetString(2),
                            CategoryName = r.GetString(3),
                            SubcategoryName = r.GetString(4),
                            Price = r.GetDecimal(5),
                            DiscountPercent = r.GetDecimal(6),
                            PriceWithDiscount = r.GetDecimal(7),
                            TotalStock = r.GetInt32(8),
                            ImagePath = r.IsDBNull(9) ? null : r.GetString(9)
                        });
                    }
                }
            }
            return result;
        }

        public static List<ProductItemView> GetProductItems(int productId)
        {
            const string sql = @"
                SELECT pi.[КодПозиции], pi.[КодТовара], p.[Наименование],
                       s.[Значение], pi.[Остаток],
                       p.[Цена], p.[СкидкаПроцент],
                       CAST(p.[Цена] * (1 - p.[СкидкаПроцент]/100.0) AS decimal(18,2))
                FROM [ТоварныеПозиции] pi
                JOIN [Товары] p ON p.[КодТовара] = pi.[КодТовара]
                JOIN [Фасовки] s ON s.[КодФасовки] = pi.[КодФасовки]
                WHERE pi.[КодТовара] = @ProductId
                ORDER BY s.[Значение]";

            var list = new List<ProductItemView>();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ProductItemView
                        {
                            ProductItemId = r.GetInt32(0),
                            ProductId = r.GetInt32(1),
                            ProductName = r.GetString(2),
                            SizeValue = r.GetString(3),
                            StockQuantity = r.GetInt32(4),
                            Price = r.GetDecimal(5),
                            DiscountPercent = r.GetDecimal(6),
                            PriceWithDiscount = r.GetDecimal(7)
                        });
                    }
                }
            }
            return list;
        }

        public static List<OrderView> GetOrders(string search)
        {
            const string sql = @"
                SELECT o.[КодЗаказа], o.[НомерЗаказа], o.[ДатаЗаказа],
                       c.[Фамилия] + N' ' + c.[Имя] +
                           ISNULL(N' ' + c.[Отчество], N'') AS CustomerName,
                       ISNULL(SUM(oi.[Количество] * oi.[ЦенаЗаЕдиницу]), 0) AS TotalSum
                FROM [Заказы] o
                JOIN [Клиенты] c ON c.[КодКлиента] = o.[КодКлиента]
                LEFT JOIN [СоставЗаказа] oi ON oi.[КодЗаказа] = o.[КодЗаказа]
                WHERE (@Search IS NULL OR o.[НомерЗаказа] LIKE @Search
                       OR c.[Фамилия] LIKE @Search)
                GROUP BY o.[КодЗаказа], o.[НомерЗаказа], o.[ДатаЗаказа],
                         c.[Фамилия], c.[Имя], c.[Отчество]
                ORDER BY o.[ДатаЗаказа] DESC, o.[КодЗаказа] DESC";

            var list = new List<OrderView>();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 200)
                { Value = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : "%" + search + "%" });
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new OrderView
                        {
                            OrderId = r.GetInt32(0),
                            OrderNumber = r.GetString(1),
                            OrderDate = r.GetDateTime(2),
                            CustomerName = r.GetString(3),
                            TotalSum = r.GetDecimal(4)
                        });
                    }
                }
            }
            return list;
        }

        public static List<OrderItemView> GetOrderItems(int orderId)
        {
            const string sql = @"
                SELECT oi.[КодПозицииЗаказа], oi.[КодПозиции], p.[Наименование],
                       s.[Значение], oi.[Количество], oi.[ЦенаЗаЕдиницу]
                FROM [СоставЗаказа] oi
                JOIN [ТоварныеПозиции] pi ON pi.[КодПозиции] = oi.[КодПозиции]
                JOIN [Товары] p ON p.[КодТовара] = pi.[КодТовара]
                JOIN [Фасовки] s ON s.[КодФасовки] = pi.[КодФасовки]
                WHERE oi.[КодЗаказа] = @OrderId
                ORDER BY oi.[КодПозицииЗаказа]";

            var list = new List<OrderItemView>();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@OrderId", SqlDbType.Int) { Value = orderId });
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new OrderItemView
                        {
                            OrderItemId = r.GetInt32(0),
                            ProductItemId = r.GetInt32(1),
                            ProductName = r.GetString(2),
                            SizeValue = r.GetString(3),
                            Quantity = r.GetInt32(4),
                            UnitPrice = r.GetDecimal(5)
                        });
                    }
                }
            }
            return list;
        }

        public static int CreateOrder(int customerId, DateTime orderDate,
                                      List<Tuple<int, int, decimal>> lines)
        {
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var l in lines)
                        {
                            using (var chk = new SqlCommand(
                                "SELECT [Остаток] FROM [ТоварныеПозиции] WHERE [КодПозиции]=@Id", conn, tran))
                            {
                                chk.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = l.Item1 });
                                var stock = Convert.ToInt32(chk.ExecuteScalar());
                                if (stock < l.Item2)
                                    throw new InvalidOperationException(
                                        $"Недостаточно товара (позиция {l.Item1}): остаток {stock}, запрошено {l.Item2}");
                            }
                        }

                        string number;
                        using (var numCmd = new SqlCommand(
                            "SELECT N'ORD-' + RIGHT(N'0000' + CAST(ISNULL(MAX([КодЗаказа]),0)+1 AS nvarchar(10)),4) FROM [Заказы]", conn, tran))
                        {
                            number = (string)numCmd.ExecuteScalar();
                        }

                        int orderId;
                        using (var ins = new SqlCommand(@"
                            INSERT INTO [Заказы] ([НомерЗаказа],[ДатаЗаказа],[КодКлиента])
                            OUTPUT INSERTED.[КодЗаказа]
                            VALUES (@Num,@Date,@Cust)", conn, tran))
                        {
                            ins.Parameters.Add(new SqlParameter("@Num", SqlDbType.NVarChar, 30) { Value = number });
                            ins.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = orderDate });
                            ins.Parameters.Add(new SqlParameter("@Cust", SqlDbType.Int) { Value = customerId });
                            orderId = (int)ins.ExecuteScalar();
                        }

                        foreach (var l in lines)
                        {
                            using (var insItem = new SqlCommand(@"
                                INSERT INTO [СоставЗаказа] ([КодЗаказа],[КодПозиции],[Количество],[ЦенаЗаЕдиницу])
                                VALUES (@O,@P,@Q,@Price)", conn, tran))
                            {
                                insItem.Parameters.Add(new SqlParameter("@O", SqlDbType.Int) { Value = orderId });
                                insItem.Parameters.Add(new SqlParameter("@P", SqlDbType.Int) { Value = l.Item1 });
                                insItem.Parameters.Add(new SqlParameter("@Q", SqlDbType.Int) { Value = l.Item2 });
                                insItem.Parameters.Add(new SqlParameter("@Price", SqlDbType.Decimal) { Value = l.Item3 });
                                insItem.ExecuteNonQuery();
                            }
                            using (var upd = new SqlCommand(
                                "UPDATE [ТоварныеПозиции] SET [Остаток]=[Остаток]-@Q WHERE [КодПозиции]=@P", conn, tran))
                            {
                                upd.Parameters.Add(new SqlParameter("@Q", SqlDbType.Int) { Value = l.Item2 });
                                upd.Parameters.Add(new SqlParameter("@P", SqlDbType.Int) { Value = l.Item1 });
                                upd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return orderId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void DeleteOrder(int orderId)
        {
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var ret = new SqlCommand(@"
                            UPDATE pi SET pi.[Остаток] = pi.[Остаток] + oi.[Количество]
                            FROM [ТоварныеПозиции] pi
                            JOIN [СоставЗаказа] oi ON oi.[КодПозиции] = pi.[КодПозиции]
                            WHERE oi.[КодЗаказа] = @O", conn, tran))
                        {
                            ret.Parameters.Add(new SqlParameter("@O", SqlDbType.Int) { Value = orderId });
                            ret.ExecuteNonQuery();
                        }
                        using (var del = new SqlCommand(
                            "DELETE FROM [Заказы] WHERE [КодЗаказа]=@O", conn, tran))
                        {
                            del.Parameters.Add(new SqlParameter("@O", SqlDbType.Int) { Value = orderId });
                            del.ExecuteNonQuery();
                        }
                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public static void UpdateOrderDate(int orderId, DateTime newDate)
        {
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var cmd = new SqlCommand(
                "UPDATE [Заказы] SET [ДатаЗаказа]=@D WHERE [КодЗаказа]=@O", conn))
            {
                cmd.Parameters.Add(new SqlParameter("@D", SqlDbType.Date) { Value = newDate });
                cmd.Parameters.Add(new SqlParameter("@O", SqlDbType.Int) { Value = orderId });
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteOrderItem(int orderItemId)
        {
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var ret = new SqlCommand(@"
                            UPDATE pi SET pi.[Остаток] = pi.[Остаток] + oi.[Количество]
                            FROM [ТоварныеПозиции] pi
                            JOIN [СоставЗаказа] oi ON oi.[КодПозиции] = pi.[КодПозиции]
                            WHERE oi.[КодПозицииЗаказа] = @Id", conn, tran))
                        {
                            ret.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = orderItemId });
                            ret.ExecuteNonQuery();
                        }
                        using (var del = new SqlCommand(
                            "DELETE FROM [СоставЗаказа] WHERE [КодПозицииЗаказа]=@Id", conn, tran))
                        {
                            del.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = orderItemId });
                            del.ExecuteNonQuery();
                        }
                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public static DataTable GetCategories()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var da = new SqlDataAdapter(
                "SELECT [КодКатегории],[Наименование] FROM [Категории] ORDER BY [Наименование]", conn))
                da.Fill(dt);
            return dt;
        }

        public static DataTable GetSubcategories(int categoryId)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var da = new SqlDataAdapter(
                "SELECT [КодПодкатегории],[Наименование] FROM [Подкатегории] WHERE [КодКатегории]=@C ORDER BY [Наименование]", conn))
            {
                da.SelectCommand.Parameters.Add(new SqlParameter("@C", SqlDbType.Int) { Value = categoryId });
                da.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetCustomers()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var da = new SqlDataAdapter(
                "SELECT [КодКлиента], [Фамилия]+N' '+[Имя]+ISNULL(N' '+[Отчество],N'') AS ФИО FROM [Клиенты] ORDER BY [Фамилия]", conn))
                da.Fill(dt);
            return dt;
        }

      
        public static DataTable GetProductsWithoutOrdersLastMonth()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(DbConfig.ConnectionString))
            using (var da = new SqlDataAdapter(@"
                DECLARE @S date = DATEFROMPARTS(YEAR(DATEADD(month,-1,GETDATE())),
                                                MONTH(DATEADD(month,-1,GETDATE())),1);
                DECLARE @E date = EOMONTH(@S);
                SELECT p.[Наименование]
                FROM [Товары] p
                WHERE NOT EXISTS (
                    SELECT 1 FROM [СоставЗаказа] oi
                    JOIN [Заказы] o ON o.[КодЗаказа]=oi.[КодЗаказа]
                    JOIN [ТоварныеПозиции] pi ON pi.[КодПозиции]=oi.[КодПозиции]
                    WHERE pi.[КодТовара]=p.[КодТовара]
                      AND o.[ДатаЗаказа] BETWEEN @S AND @E)", conn))
                da.Fill(dt);
            return dt;
        }
    }
}