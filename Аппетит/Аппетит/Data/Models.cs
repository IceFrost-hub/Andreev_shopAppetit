using System;

namespace Аппетит.Data
{
    public class User
    {
        public int UserId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Login { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class ProductView
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Manufacturer { get; set; }
        public string CategoryName { get; set; }
        public string SubcategoryName { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal PriceWithDiscount { get; set; }
        public int TotalStock { get; set; }
        public string ImagePath { get; set; }
    }

    public class ProductItemView
    {
        public int ProductItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string SizeValue { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal PriceWithDiscount { get; set; }
    }

    public class OrderView
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalSum { get; set; }
    }

    public class OrderItemView
    {
        public int OrderItemId { get; set; }
        public int ProductItemId { get; set; }
        public string ProductName { get; set; }
        public string SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineSum => Quantity * UnitPrice;
    }
}