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
    public class ReportForm : Form
    {
        private RichTextBox rtb;
        private TextBox txtCustomer;
        private ComboBox cmbMonth;
        private FileService _file = new FileService();
        private OrderService _orderService = new OrderService();

        public ReportForm()
        {
            this.Text = "Reports & Analytics";
            this.Size = new Size(600, 600);
            InitializeUI();
        }

        private void InitializeUI()
        {
            Panel p = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            cmbMonth = new ComboBox { Location = new Point(10, 20), Width = 150 };
            for (int i = 1; i <= 12; i++) cmbMonth.Items.Add(i);

            Button btnMonthly = new Button { Text = "Monthly Profit Report", Location = new Point(170, 18), Width = 150 };
            btnMonthly.Click += (s, e) => GenerateMonthlyReport();

            txtCustomer = new TextBox { Location = new Point(10, 70), Width = 150, PlaceholderText = "Customer Name" };
            Button btnCustomer = new Button { Text = "Search Customer Orders", Location = new Point(170, 68), Width = 150 };
            btnCustomer.Click += (s, e) => GenerateCustomerReport();

            p.Controls.AddRange(new Control[] { cmbMonth, btnMonthly, txtCustomer, btnCustomer });
            rtb = new RichTextBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10), ReadOnly = true };

            this.Controls.Add(rtb);
            this.Controls.Add(p);
        }

        private void GenerateMonthlyReport()
        {
            if (cmbMonth.SelectedItem == null) return;
            int month = (int)cmbMonth.SelectedItem;
            var orders = _file.Load<Order>("orders.json").Where(o => o.OrderDate.Month == month).ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"--- PROFIT REPORT FOR MONTH {month} ---");
            sb.AppendLine($"Total Orders: {orders.Count}");
            decimal totalProfit = orders.Sum(o => o.TotalAmount);
            sb.AppendLine($"Total Sales: {totalProfit:C}");
            sb.AppendLine("---------------------------------------");
            rtb.Text = sb.ToString();
        }

        private void GenerateCustomerReport()
        {
            var orders = _file.Load<Order>("orders.json")
                        .Where(o => o.CustomerName.ToLower().Contains(txtCustomer.Text.ToLower())).ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"--- ORDERS FOR: {txtCustomer.Text} ---");
            foreach (var o in orders)
            {
                sb.AppendLine($"Order #{o.OrderID} | Date: {o.OrderDate.ToShortDateString()} | Total: {o.TotalAmount:C}");
            }
            rtb.Text = sb.ToString();
        }
    }
}
