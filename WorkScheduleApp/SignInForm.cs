using NPOI.SS.Formula.Functions;
using System;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            string settingsPath = System.IO.Path.Combine(Application.StartupPath, "settings.txt");
            Global.LoadSettings(settingsPath);
            InitializeComponent();
            ApplyTheme();
        }
        private void SIF_FormClosed(Object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) 
            {
                Application.Exit();
            }
        }
        private void SignInForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            LoadLogin(); 
        }

        private void SignInForm_Activated(object sender, EventArgs e)
        {
            LoadLogin(); 
        }
        private void ApplyTheme()
        {
            if (Global.IsDarkMode)
            {
                this.BackColor = System.Drawing.Color.Black;
                this.ForeColor = System.Drawing.Color.White;
                btnSignIn.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                this.BackColor = System.Drawing.Color.White;
                this.ForeColor = System.Drawing.Color.Black;
            }
        }
        private void LoadLogin()
        {
            string employeesPath = System.IO.Path.Combine(Application.StartupPath, "employees.csv");
            Global.LoadAndInitializeEmployees(employeesPath);
            cbLogin.Items.Clear();
            foreach (var emp in Global.Employees)
            {
                cbLogin.Items.Add(emp.Name);
            }
            if (Global.Employees.Count > 0)
            {
                cbLogin.SelectedIndex = Global.Employees.FindIndex(emp => emp.Name == Global.AdminLogin) >= 0 ?
                Global.Employees.FindIndex(emp => emp.Name == Global.AdminLogin) : 0;
            }
        }
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string login = cbLogin.SelectedItem?.ToString();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Выберите логин!");
                return;
            }
            var emp = Global.Employees.Find(empItem => empItem.Name == login);
            if (emp == null)
            {
                MessageBox.Show("Неправильный логин!");
                return;
            }

            if (login == Global.AdminLogin)
            {
                if (login == Global.AdminLogin && password == Global.AdminPassword)
                {
                    AdminPanelForm af = new AdminPanelForm();
                    af.Show(); 
                    this.Dispose();
                    ApplyTheme();
                }
                else
                {
                    MessageBox.Show("Неверные данные админа!");
                }
            }
            else
            {
                CalendarForm cf = new CalendarForm(emp);
                this.Hide();
                cf.ShowDialog();
                ApplyTheme();
                this.Show();
                LoadLogin();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminPanelForm af = new AdminPanelForm();
            this.Hide();
            af.ShowDialog();
            this.Show();
            LoadLogin();
        }
    }
}