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
    public class ReturnOrderForm : Form
    {
        private DataGridView dgvOrders;
        private FileService _file = new FileService();
        private InventoryService _inventory = new InventoryService();

        public ReturnOrderForm()
        {
            this.Text = "Return/Cancel Order";
            this.Size = new Size(700, 500);
            dgvOrders = new DataGridView { Dock = DockStyle.Top, Height = 350, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Button btnReturn = new Button { Text = "Cancel Selected Order & Return Items to Stock", Dock = DockStyle.Fill, BackColor = Color.OrangeRed };
            btnReturn.Click += BtnReturn_Click;

            this.Controls.Add(btnReturn);
            this.Controls.Add(dgvOrders);
            LoadOrders();
        }

        private void LoadOrders() => dgvOrders.DataSource = _file.Load<Order>("orders.json");

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            var order = (Order)dgvOrders.CurrentRow.DataBoundItem;

            // 1. Return stock
            foreach (var item in order.Products)
            {
                _inventory.AddStock(item.ID, item.Quantity);
            }

            // 2. Remove order
            var allOrders = _file.Load<Order>("orders.json");
            allOrders.RemoveAll(o => o.OrderID == order.OrderID);
            _file.Save(allOrders, "orders.json");

            LoadOrders();
            MessageBox.Show("Order cancelled and stock updated.");
        }
    }
}
