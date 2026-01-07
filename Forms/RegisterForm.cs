using System;
using System.Drawing;
using System.Windows.Forms;
using wherer_house_managment_system.Models;   // تأكد من صحة الاسم
using wherer_house_managment_system.Services; // تأكد من صحة الاسم

namespace wherer_house_managment_system.Forms
{
	public class RegisterForm : Form
	{
		private TextBox txtUser, txtPass, txtEmail;
		private ComboBox cmbRole;
		private AuthService _auth = new AuthService();

		public RegisterForm()
		{
			this.Text = "إنشاء حساب جديد";
			this.Size = new Size(400, 450);
			this.StartPosition = FormStartPosition.CenterScreen;
			InitializeUI();
		}

		private void InitializeUI()
		{
			// إعداد العناصر برمجياً
			txtUser = new TextBox { Dock = DockStyle.Top, Margin = new Padding(10) };
			txtEmail = new TextBox { Dock = DockStyle.Top, Margin = new Padding(10) };
			txtPass = new TextBox { Dock = DockStyle.Top, PasswordChar = '*', Margin = new Padding(10) };

			cmbRole = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
			cmbRole.Items.AddRange(new object[] { UserRole.Admin, UserRole.Employee });
			cmbRole.SelectedIndex = 1;

			Button btnRegister = new Button { Text = "تسجيل الآن", Dock = DockStyle.Top, Height = 40, BackColor = Color.LightGreen };
			btnRegister.Click += BtnRegister_Click;

			Button btnBack = new Button { Text = "العودة لتسجيل الدخول", Dock = DockStyle.Top };
			btnBack.Click += (s, e) => { new LoginForm().Show(); this.Close(); };

			// إضافة العناصر للواجهة بالترتيب
			this.Controls.Add(btnBack);
			this.Controls.Add(btnRegister);
			this.Controls.Add(cmbRole);
			this.Controls.Add(new Label { Text = "الصلاحية:", Dock = DockStyle.Top });
			this.Controls.Add(txtPass);
			this.Controls.Add(new Label { Text = "كلمة المرور:", Dock = DockStyle.Top });
			this.Controls.Add(txtEmail);
			this.Controls.Add(new Label { Text = "البريد الإلكتروني:", Dock = DockStyle.Top });
			this.Controls.Add(txtUser);
			this.Controls.Add(new Label { Text = "اسم المستخدم:", Dock = DockStyle.Top });
		}

		private void BtnRegister_Click(object sender, EventArgs e)
		{
			try
			{
				UserRole selectedRole = (UserRole)cmbRole.SelectedItem;

				if (_auth.Register(txtUser.Text, txtPass.Text, txtEmail.Text, selectedRole))
				{
					MessageBox.Show("تم إنشاء الحساب بنجاح! يمكنك الآن تسجيل الدخول.");
					new LoginForm().Show();
					this.Close();
				}
				else
				{
					MessageBox.Show("اسم المستخدم موجود مسبقاً!");
				}
			}
			catch (Exception ex)
			{
				// هنا سيتم التقاط خطأ الـ Regex إذا كان الإيميل خاطئاً
				MessageBox.Show(ex.Message);
			}
		}
	}
}