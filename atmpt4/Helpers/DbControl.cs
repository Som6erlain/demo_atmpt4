using atmpt4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atmpt4.Helpers
{
    internal static class DbControl
    {
        public static User? AuthorizeUser(string login, string password)
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.Users
                    .Where(q => q.Login == login)
                    .Where(q => q.Password == password)
                    .Include(q => q.Role)
                    .FirstOrDefault();
            }
        }

        public static List<Product> GetProductsList(string searchText, int? sortIndex, int? filterIndex)
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                var query = ctx.Products
                    .Include(q => q.ProductNaming)
                    .Include(q => q.Manufacturer)
                    .Include(q => q.Supplier)
                    .Include(q => q.Category)
                    .Include(q => q.MeasureUnit)
                    .Include(q => q.OrdersProducts)
                    .AsQueryable();

                if (searchText != "")
                {
                    query = query.Where(q =>
                        q.Description.ToLower().Contains(searchText) ||
                        q.Category.Name.ToLower().Contains(searchText) ||
                        q.ProductNaming.Name.ToLower().Contains(searchText) ||
                        q.Supplier.Name.ToLower().Contains(searchText) ||
                        q.Manufacturer.Name.ToLower().Contains(searchText) ||
                        q.MeasureUnit.Name.ToLower().Contains(searchText)
                        );
                }

                if (sortIndex != null)
                {
                    if (sortIndex == 0)
                    {
                        query = query.OrderBy(q => q.Quantity);
                    }
                    else if (sortIndex == 1)
                    {
                        query = query.OrderByDescending(q => q.Quantity);
                    }
                }

                if (filterIndex != 0)
                {
                    query = query.Where(q => q.SupplierId == filterIndex);
                }

                return query.ToList();
            }
        }

        public static List<Supplier> GetSuppliersList()
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.Suppliers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Category> GetCategoriesList()
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.Categories.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Manufacturer> GetManufacturersList()
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.Manufacturers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<MeasureUnit> GetMeasureUnitsList()
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.MeasureUnits.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<ProductNaming> GetProductNamingsList()
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                return ctx.ProductNamings.OrderBy(q => q.Id).ToList();
            }
        }

        public static void CreateProduct(Product product)
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                ctx.Products.Add(product);
                ctx.SaveChanges();
            }
        }

        public static void EditProduct(Product product, Product newProduct)
        {
            using (MochalovAtmpt4Context ctx = new MochalovAtmpt4Context())
            {
                ctx.SaveChanges();
            }
        }
    }
}
