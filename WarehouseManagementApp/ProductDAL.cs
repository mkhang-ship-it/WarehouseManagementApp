using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementApp
{
    public class ProductDAL
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;
  Initial Catalog=WarehouseDB;
  Integrated Security=True;
  Encrypt=False;
  TrustServerCertificate=True;";


        // GET ALL PRODUCTS
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductID, ProductCode, ProductName, SellingPrice, InventoryQuantity, Description, ImagePath FROM Products";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = (int)reader["ProductID"],
                            ProductCode = reader["ProductCode"].ToString(),
                            ProductName = reader["ProductName"].ToString(),
                            SellingPrice = (decimal)reader["SellingPrice"],
                            InventoryQuantity = (int)reader["InventoryQuantity"],
                            Description = reader["Description"]?.ToString(),
                            ImagePath = reader["ImagePath"]?.ToString()
                        });
                    }
                }
            }
            return products;
        }

        // INSERT PRODUCT
        public void InsertProduct(Product product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Products (ProductCode, ProductName, SellingPrice, InventoryQuantity, Description, ImagePath) " +
                              "VALUES (@Code, @Name, @Price, @Quantity, @Description, @ImagePath)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", product.ProductCode);
                    cmd.Parameters.AddWithValue("@Name", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.SellingPrice);
                    cmd.Parameters.AddWithValue("@Quantity", product.InventoryQuantity);
                    cmd.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImagePath", product.ImagePath ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE PRODUCT
        public void UpdateProduct(Product product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Products SET ProductCode=@Code, ProductName=@Name, " +
                              "SellingPrice=@Price, InventoryQuantity=@Quantity, " +
                              "Description=@Description, ImagePath=@ImagePath " +
                              "WHERE ProductID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", product.ProductID);
                    cmd.Parameters.AddWithValue("@Code", product.ProductCode);
                    cmd.Parameters.AddWithValue("@Name", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.SellingPrice);
                    cmd.Parameters.AddWithValue("@Quantity", product.InventoryQuantity);
                    cmd.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ImagePath", product.ImagePath ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // DELETE PRODUCT
        public void DeleteProduct(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Products WHERE ProductID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", productId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // SEARCH PRODUCTS
        public List<Product> SearchProducts(string searchTerm)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductID, ProductCode, ProductName, SellingPrice, InventoryQuantity, Description, ImagePath " +
                              "FROM Products " +
                              "WHERE ProductCode LIKE @Search OR ProductName LIKE @Search";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                ProductID = (int)reader["ProductID"],
                                ProductCode = reader["ProductCode"].ToString(),
                                ProductName = reader["ProductName"].ToString(),
                                SellingPrice = (decimal)reader["SellingPrice"],
                                InventoryQuantity = (int)reader["InventoryQuantity"],
                                Description = reader["Description"]?.ToString(),
                                ImagePath = reader["ImagePath"]?.ToString()
                            });
                        }
                    }
                }
            }
            return products;
        }
    }
}
