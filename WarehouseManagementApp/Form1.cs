using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WarehouseManagementApp
{
    public partial class Form1 : Form
    {
        private ProductDAL productDAL = new ProductDAL();
        private List<Product> productList;
        private string currentImagePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            // Cấu hình DataGridView
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;

            LoadProducts();
        }

        // LOAD PRODUCTS
        private void LoadProducts()
        {
            try
            {
                productList = productDAL.GetAllProducts();
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = productList;

                // Ẩn cột ProductID
                if (dgvProducts.Columns["ProductID"] != null)
                {
                    dgvProducts.Columns["ProductID"].Visible = false;
                }

                // Ẩn cột ImagePath
                if (dgvProducts.Columns["ImagePath"] != null)
                {
                    dgvProducts.Columns["ImagePath"].Visible = false;
                }

                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BUTTON LOAD
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadProducts();
            ClearFields();
            MessageBox.Show("Products loaded successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // BUTTON ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtProductCode.Text) ||
                    string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Product Code and Name are required!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtSellingPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid selling price!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSellingPrice.Focus();
                    return;
                }

                if (!int.TryParse(txtInventoryQuantity.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Please enter a valid inventory quantity!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtInventoryQuantity.Focus();
                    return;
                }

                Product newProduct = new Product
                {
                    ProductCode = txtProductCode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    SellingPrice = price,
                    InventoryQuantity = quantity,
                    Description = txtDescription.Text.Trim(),
                    ImagePath = currentImagePath
                };

                productDAL.InsertProduct(newProduct);
                LoadProducts();
                ClearFields();
                MessageBox.Show("Product added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Price and Quantity!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BUTTON EDIT
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtProductCode.Text) ||
                        string.IsNullOrWhiteSpace(txtProductName.Text))
                    {
                        MessageBox.Show("Product Code and Name are required!", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Product selectedProduct = (Product)dgvProducts.SelectedRows[0].DataBoundItem;

                    selectedProduct.ProductCode = txtProductCode.Text.Trim();
                    selectedProduct.ProductName = txtProductName.Text.Trim();
                    selectedProduct.SellingPrice = decimal.Parse(txtSellingPrice.Text);
                    selectedProduct.InventoryQuantity = int.Parse(txtInventoryQuantity.Text);
                    selectedProduct.Description = txtDescription.Text.Trim();
                    selectedProduct.ImagePath = currentImagePath;

                    productDAL.UpdateProduct(selectedProduct);
                    LoadProducts();
                    MessageBox.Show("Product updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating product: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to edit.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // BUTTON DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Product selectedProduct = (Product)dgvProducts.SelectedRows[0].DataBoundItem;
                        productDAL.DeleteProduct(selectedProduct.ProductID);
                        LoadProducts();
                        ClearFields();
                        MessageBox.Show("Product deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting product: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // BUTTON SEARCH
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadProducts(); // Load all if search is empty
                }
                else
                {
                    productList = productDAL.SearchProducts(searchTerm);
                    dgvProducts.DataSource = null;
                    dgvProducts.DataSource = productList;

                    if (dgvProducts.Columns["ProductID"] != null)
                        dgvProducts.Columns["ProductID"].Visible = false;
                    if (dgvProducts.Columns["ImagePath"] != null)
                        dgvProducts.Columns["ImagePath"].Visible = false;

                    if (productList.Count == 0)
                    {
                        MessageBox.Show("No products found matching your search.", "Search Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching products: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BUTTON BROWSE IMAGE
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select Product Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentImagePath = openFileDialog.FileName;
                try
                {
                    pbProductImage.Image = Image.FromFile(currentImagePath);
                    pbProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // BUTTON CLEAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // DATAGRIDVIEW SELECTION CHANGED
        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                Product selectedProduct = (Product)dgvProducts.SelectedRows[0].DataBoundItem;

                txtProductCode.Text = selectedProduct.ProductCode;
                txtProductName.Text = selectedProduct.ProductName;
                txtSellingPrice.Text = selectedProduct.SellingPrice.ToString();
                txtInventoryQuantity.Text = selectedProduct.InventoryQuantity.ToString();
                txtDescription.Text = selectedProduct.Description;

                currentImagePath = selectedProduct.ImagePath;

                // Load image if exists
                if (!string.IsNullOrEmpty(currentImagePath) && System.IO.File.Exists(currentImagePath))
                {
                    try
                    {
                        pbProductImage.Image = Image.FromFile(currentImagePath);
                        pbProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch
                    {
                        pbProductImage.Image = null;
                    }
                }
                else
                {
                    pbProductImage.Image = null;
                }
            }
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtSellingPrice.Clear();
            txtInventoryQuantity.Clear();
            txtDescription.Clear();
            txtSearch.Clear();
            currentImagePath = null;
            pbProductImage.Image = null;
            txtProductCode.Focus();
        }
    }
}