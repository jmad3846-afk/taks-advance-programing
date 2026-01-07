using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using wherer_house_managment_system.Models;
using wherer_house_managment_system.Services;

namespace wherer_house_managment_system.Forms
{
    public class ProductForm : Form
    {
        private DataGridView dgvProducts;
        private TextBox txtName, txtPrice, txtQuantity;
        private ComboBox cmbCategory;
        private InventoryService _inventoryService = new InventoryService();
        private FileService _fileService = new FileService();

        public ProductForm()
        {
            this.Text = "Inventory Management";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            InitializeUI();
            RefreshGrid();
        }

        private void InitializeUI()
        {
            // Input Panel
            Panel pnl = new Panel { Dock = DockStyle.Left, Width = 250, Padding = new Padding(10), BackColor = Color.WhiteSmoke };

            txtName = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Product Name" };
            txtPrice = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Price" };
            txtQuantity = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Quantity" };
            cmbCategory = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };

            // Load Categories into ComboBox
            var cats = _fileService.Load<Category>("categories.json");
            cmbCategory.DataSource = cats;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "ID";

            Button btnAdd = new Button { Text = "Save Product", Dock = DockStyle.Top, Height = 40, BackColor = Color.LightGreen, Margin = new Padding(0, 20, 0, 0) };
            btnAdd.Click += (s, e) => SaveProduct();

            Button btnDelete = new Button { Text = "Delete Selected", Dock = DockStyle.Top, Height = 40, BackColor = Color.LightPink };
            btnDelete.Click += (s, e) => DeleteProduct();

            pnl.Controls.AddRange(new Control[] { btnDelete, btnAdd, cmbCategory, new Label { Text = "Category:", Dock = DockStyle.Top }, txtQuantity, txtPrice, txtName });

            dgvProducts = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            this.Controls.Add(dgvProducts);
            this.Controls.Add(pnl);
        }

        private void SaveProduct()
        {
            try
            {
                var p = new Product
                {
                    Name = txtName.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    Quantity = int.Parse(txtQuantity.Text),
                    CategoryID = (int)cmbCategory.SelectedValue
                };
                _inventoryService.SaveProduct(p);
                RefreshGrid();
                MessageBox.Show("Product Saved!");
            }
            catch { MessageBox.Show("Please enter valid data"); }
        }

        private void DeleteProduct()
        {
            if (dgvProducts.CurrentRow == null) return;
            var id = (int)dgvProducts.CurrentRow.Cells["ID"].Value;
            _inventoryService.DeleteProduct(id);
            RefreshGrid();
        }

        private void RefreshGrid() => dgvProducts.DataSource = _inventoryService.GetAllProducts();
    }
}
