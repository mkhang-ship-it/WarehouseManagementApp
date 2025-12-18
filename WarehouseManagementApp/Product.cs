using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementApp
{
    public class Product
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;
  Initial Catalog=WarehouseDB;
  Integrated Security=True;
  Encrypt=False;
  TrustServerCertificate=True;";
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal SellingPrice { get; set; }
        public int InventoryQuantity { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
    }
}
