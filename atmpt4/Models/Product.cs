using System;
using System.Collections.Generic;
using System.IO;

namespace atmpt4.Models;

public partial class Product
{
    public Product() { }

    public Product(string article, int productNamingId, int measureUnitId, decimal price, int supplierId, int manufacturerId, int categoryId, int? discount, int? quantity, string description, string? image)
    {
        Article = article;
        ProductNamingId = productNamingId;
        MeasureUnitId = measureUnitId;
        Price = price;
        SupplierId = supplierId;
        ManufacturerId = manufacturerId;
        CategoryId = categoryId;
        Discount = discount;
        Quantity = quantity;
        Description = description;
        Image = image;
    }

    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public int ProductNamingId { get; set; }

    public int MeasureUnitId { get; set; }

    public decimal Price { get; set; }

    public decimal PriceWithDiscount
    {
        get
        {
            if (Discount > 0)
            {
                return Math.Round(Convert.ToDecimal(Price - (Price / 100) * Discount), 2);
            }
            return Price;
        }
    }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int? Discount { get; set; }
    public bool IsHighDiscount
    {
        get
        {
            if (Discount > 15) return true;
            return false;
        }
    }

    public bool IsHasDiscount
    {
        get
        {
            if (Discount > 0) return true;
            return false;
        }
    }

    public int? Quantity { get; set; }

    public bool HasZeroQuantity
    {
        get
        {
            if (Quantity > 0) return false;
            return true;
        }
    }

    public string Description { get; set; } = null!;

    public string? Image { get; set; }

    public string ImagePath => Image != null ? Path.Combine(Directory.GetCurrentDirectory(), "Images", Image) : "/Assets/picture.png";

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual MeasureUnit MeasureUnit { get; set; } = null!;

    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();

    public virtual ProductNaming ProductNaming { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
