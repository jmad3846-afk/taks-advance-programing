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
    public class CategoryForm : Form
    {
        private DataGridView dgv;
        private TextBox txtName;
        private FileService _file = new FileService();

        public CategoryForm()
        {
            this.Text = "Category Management";
            this.Size = new Size(400, 400);
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            Panel p = new Panel { Dock = DockStyle.Top, Height = 80 };
            txtName = new TextBox { Location = new Point(10, 25), Width = 200 };
            Button btn = new Button { Text = "Add Category", Location = new Point(220, 22), Width = 150, Height = 30 };
            btn.Click += (s, e) => {
                var list = _file.Load<Category>("categories.json");
                list.Add(new Category { ID = list.Count + 1, Name = txtName.Text });
                _file.Save(list, "categories.json");
                LoadData();
            };
            p.Controls.AddRange(new Control[] { txtName, btn });
            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            this.Controls.Add(dgv);
            this.Controls.Add(p);
        }

        private void LoadData() => dgv.DataSource = _file.Load<Category>("categories.json");

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CategoryForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "CategoryForm";
            this.Load += new System.EventHandler(this.CategoryForm_Load);
            this.ResumeLayout(false);

        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
