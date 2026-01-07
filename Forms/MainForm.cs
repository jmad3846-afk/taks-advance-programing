using System;
using System.Drawing;
using System.Windows.Forms;
using wherer_house_managment_system.Models;   // لكي يرى UserRole
using wherer_house_managment_system.Services; // لكي يرى AuthService

namespace wherer_house_managment_system.Forms
{
    public class MainForm : Form
    {
        // تعريف الأزرار كحقول على مستوى الكلاس (Class Members) لكي نراها في كل الدوال
        private Button btnProducts;
        private Button btnCategories;
        private Button btnOrders;
        private Button btnReports;
        private Button btnReturns;

        public MainForm()
        {
            this.Text = "نظام إدارة المستودع - الرئيسية";
            this.Size = new Size(400, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeUI();
            ApplyPermissions(); // دالة فحص الصلاحيات
        }

        private void InitializeUI()
        {
            Label lblTitle = new Label
            {
                Text = "لوحة التحكم",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // تهيئة الأزرار
            btnProducts = CreateMenuButton("إدارة المنتجات", (s, e) => OpenForm("Products"));
            btnCategories = CreateMenuButton("إدارة التصنيفات", (s, e) => OpenForm("Categories"));
            btnOrders = CreateMenuButton("إنشاء طلبية (POS)", (s, e) => OpenForm("Orders"));
            btnReports = CreateMenuButton("التقارير والفواتير", (s, e) => OpenForm("Reports"));
            btnReturns = CreateMenuButton("إرجاع الطلبيات", (s, e) => OpenForm("Returns"));

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(50)
            };

            panel.Controls.AddRange(new Control[] { lblTitle, btnProducts, btnCategories, btnOrders, btnReports, btnReturns });
            this.Controls.Add(panel);
        }

        private void ApplyPermissions()
        {
            // الآن AuthService و UserRole سيتم التعرف عليهما بسبب أسطر الـ using في الأعلى
            if (AuthService.CurrentUser != null && AuthService.CurrentUser.Role == UserRole.Employee)
            {
                // الموظف لا يرى التقارير والتصنيفات
                btnCategories.Visible = false;
                btnReports.Visible = false;

                // إضافة ملصق يوضح نوع الصلاحية
                Label lblStatus = new Label
                {
                    Text = "صلاحية: موظف",
                    ForeColor = Color.Red,
                    Dock = DockStyle.Bottom,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(lblStatus);
            }
        }

        private Button CreateMenuButton(string text, EventHandler onClick)
        {
            Button btn = new Button { Text = text, Width = 280, Height = 50, Margin = new Padding(0, 10, 0, 10), Font = new Font("Arial", 12) };
            btn.Click += onClick;
            return btn;
        }

        private void OpenForm(string name)
        {
            Form f = null;
            switch (name)
            {
                case "Products": f = new ProductForm(); break;
                case "Categories": f = new CategoryForm(); break;
                case "Orders": f = new OrderForm(); break;
                case "Reports": f = new ReportForm(); break;
                case "Returns": f = new ReturnOrderForm(); break;
            }
            if (f != null) f.Show();
        }
    }
}