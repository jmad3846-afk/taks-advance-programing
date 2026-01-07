using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using wherer_house_managment_system.Exceptions;
using wherer_house_managment_system.Models;
using wherer_house_managment_system.Services;

namespace wherer_house_managment_system.Forms
{
    public class OrderForm : Form
    {
        private DataGridView dgvProducts, dgvCart;
        private FileService _fileService = new FileService();
        private List<Product> _cart = new List<Product>();

        public OrderForm()
        {
            this.Text = "POS System";
            this.Size = new Size(1000, 600);
            InitializeUI();
            LoadProducts();
        }

        private void InitializeUI()
        {
            dgvProducts = new DataGridView { Dock = DockStyle.Top, Height = 250, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvCart = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };

            Button btnAdd = new Button { Text = "Add to Cart", Dock = DockStyle.Bottom, Height = 50, BackColor = Color.LightBlue };
            btnAdd.Click += BtnAdd_Click;

            Button btnCheckout = new Button { Text = "Process Sale", Dock = DockStyle.Bottom, Height = 50, BackColor = Color.LightGreen };
            btnCheckout.Click += BtnCheckout_Click;

            this.Controls.Add(dgvCart);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnCheckout);
            this.Controls.Add(dgvProducts);
        }

        private void LoadProducts() => dgvProducts.DataSource = _fileService.Load<Product>("products.json");

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var prod = (Product)dgvProducts.CurrentRow.DataBoundItem;

            if (prod.Quantity <= 0) throw new InsufficientQuantityException(prod.Name);

            _cart.Add(new Product { ID = prod.ID, Name = prod.Name, Price = prod.Price, Quantity = 1 });
            dgvCart.DataSource = null; dgvCart.DataSource = _cart;
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            var orders = _fileService.Load<Order>("orders.json");
            var products = _fileService.Load<Product>("products.json");

            decimal total = 0;
            foreach (var item in _cart)
            {
                total += item.Price;
                var p = products.Find(x => x.ID == item.ID);
                if (p != null) p.Quantity--;
            }

            orders.Add(new Order { OrderID = orders.Count + 1, Products = _cart, OrderDate = DateTime.Now, TotalAmount = total, CustomerName = "Default Customer" });

            _fileService.Save(orders, "orders.json");
            _fileService.Save(products, "products.json");

            MessageBox.Show("Order Saved Successfully!");
            this.Close();
        }
    }
}
