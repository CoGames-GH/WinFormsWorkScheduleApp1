using NPOI.SS.Formula.Functions;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class AdminPanelForm : Form
    {
        private DateTime currentMonth = DateTime.Now;
        private DateTime selectedDate;

        public AdminPanelForm()
        {
            InitializeComponent();
            LoadCalendarAll();
            LoadCalendarAdmin();
            LoadCharts();
            ApplyTheme();
        }
        private void Adm_FormClosed(Object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            lblMonthYearAdmin.Text = currentMonth.ToString("MMMM yyyy");
            string employeesPath = System.IO.Path.Combine(Application.StartupPath, "employees.csv");
            Global.LoadAndInitializeEmployees(employeesPath);
            lbEmployees.DataSource = Global.Employees;
            lbEmployees.DisplayMember = "Name";
            lbEmployees.SelectedItem = Global.Employees.FirstOrDefault(emp => emp.Name == Global.AdminLogin);
            selectedDate = dtpSelectedDate.Value;
            LoadCharts();
            LoadCalendarAll();
            LoadCalendarAdmin();
        }
        private void ApplyTheme()
        {
            if (Global.IsDarkMode)
            {
                this.BackColor = System.Drawing.Color.Black;
                this.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                this.BackColor = System.Drawing.Color.White;
                this.ForeColor = System.Drawing.Color.Black;
            }
            LoadCalendarAll();
            LoadCalendarAdmin();
        }
        private void btnColorDialog_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                btnColorDialog.BackColor = colorDialog.Color;
            }
        }
        private void btnAddVacation_Click(object sender, EventArgs e)
        {
            if (lbEmployees.SelectedItem != null)
            {
                Employee emp = (Employee)lbEmployees.SelectedItem;
                VacationForm rangeForm = new VacationForm(isAdding: true); 
                if (rangeForm.ShowDialog() == DialogResult.OK)
                {
                    bool anyAdded = false;
                    for (DateTime date = rangeForm.StartDate; date <= rangeForm.EndDate; date = date.AddDays(1))
                    {
                        if (!emp.Vacations.Contains(date))
                        {
                            emp.Vacations.Add(date);
                            anyAdded = true;
                        }
                    }
                    if (anyAdded)
                    {
                        MessageBox.Show("отпуск добавлен.");
                        LoadCalendarAll();
                        LoadCalendarAdmin();
                        LoadCharts();
                        Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
                    }
                    else
                    {
                        MessageBox.Show("Невозможно добавить отпуск, происходит нахлест дат.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }

        private void btnRemoveVacation_Click(object sender, EventArgs e)
        {
            if (lbEmployees.SelectedItem != null)
            {
                Employee emp = (Employee)lbEmployees.SelectedItem;
                VacationForm rangeForm = new VacationForm(isAdding: false); 
                if (rangeForm.ShowDialog() == DialogResult.OK)
                {
                    bool anyRemoved = false;
                    for (DateTime date = rangeForm.StartDate; date <= rangeForm.EndDate; date = date.AddDays(1))
                    {
                        if (emp.Vacations.Contains(date))
                        {
                            emp.Vacations.Remove(date);
                            anyRemoved = true;
                        }
                    }
                    if (anyRemoved)
                    {
                        MessageBox.Show("отпуск удален.");
                        LoadCalendarAll();
                        LoadCalendarAdmin();
                        LoadCharts();
                        Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
                    }
                    else
                    {
                        MessageBox.Show("У данного сотрудника нет отпуска.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }
        private void btnChangeShift_Click(object sender, EventArgs e)
        {
            selectedDate = dtpSelectedDate.Value.Date;
            if (lbEmployees.SelectedItem != null)
            {
                Employee emp1 = (Employee)lbEmployees.SelectedItem;
                int index = Global.Employees.IndexOf(emp1);
                DateTime date = selectedDate;
                Employee emp2 = Global.Employees[Global.Employees.Count - 1];
                if (emp2 != emp1 && !emp1.SwapDates.ContainsKey(selectedDate))
                {
                    if (!emp1.Vacations.Contains(date))
                    {
                        emp1.Vacations.Add(date);
                    }
                    emp1.SwapDates[selectedDate] = emp2;
                    MessageBox.Show($"Обмен смен с {emp2.Name}.");
                    LoadCalendarAll();
                    LoadCalendarAdmin();
                    LoadCharts();
                    Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
                }
                else
                {
                    MessageBox.Show("Невозможно добавить смены сотруднику или уже добавлены.");
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }
        private void btnRemoveSwap_Click(object sender, EventArgs e)
        {
            selectedDate = dtpSelectedDate.Value.Date;
            if (lbEmployees.SelectedItem != null)
            {
                Employee emp = (Employee)lbEmployees.SelectedItem;
                if (emp.SwapDates.ContainsKey(selectedDate))
                {
                    emp.SwapDates.Remove(selectedDate);
                    MessageBox.Show("Swap removed.");
                    LoadCalendarAll();
                    LoadCalendarAdmin();
                    LoadCharts();
                    Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
                }
                else
                {
                    MessageBox.Show("Нет обмена смен в дату.");
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }
        private void btnChangeEmployee_Click(object sender, EventArgs e)
        {
            if (lbEmployees.SelectedItem != null && !string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                Employee emp = (Employee)lbEmployees.SelectedItem;
                emp.Name = txtEmployeeName.Text;
                if (Global.IsDarkMode)
                {
                    emp.DarkColor = btnColorDialog.BackColor;
                } 
                else
                {
                    emp.LightColor = btnColorDialog.BackColor;
                }
                lbEmployees.DataSource = null;
                lbEmployees.DataSource = Global.Employees;
                lbEmployees.DisplayMember = "Name";
                LoadCalendarAll();
                LoadCalendarAdmin();
                LoadCharts();
                MessageBox.Show("Сотрудник изменен.");
                Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }
        private void btnUpdateDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                Global.UpdateDatabaseFromAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления базы данных: {ex.Message}\n\n" +
                               "Изменения сохранены локально в CSV файлах.");
                Global.SaveEmployees(Path.Combine(Application.StartupPath, "employees.csv"));
                Global.SaveSettings(Path.Combine(Application.StartupPath, "settings.txt"));
            }
        }
        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            ExcelExportForm ExcelExF = new ExcelExportForm();
            this.Hide();
            ExcelExF.ShowDialog();
            this.Show();
        }
        private void btnChangeLoginPass_Click(object sender, EventArgs e)
        {
            if ((lbEmployees.SelectedItem != null && !string.IsNullOrWhiteSpace(txtEmployeeName.Text)) || (!string.IsNullOrWhiteSpace(txtNewPassword.Text)))
            {
                string settingsPath = System.IO.Path.Combine(Application.StartupPath, "settings.txt");
                Employee emp = (Employee)lbEmployees.SelectedItem;
                emp.Name = txtEmployeeName.Text;
                if (Global.IsDarkMode)
                {
                    emp.DarkColor = btnColorDialog.BackColor;
                }
                else
                {
                    emp.LightColor = btnColorDialog.BackColor;
                }
                lbEmployees.DataSource = null;
                lbEmployees.DataSource = Global.Employees;
                lbEmployees.DisplayMember = "Name";
                Global.AdminLogin = txtEmployeeName.Text;
                Global.AdminPassword = txtNewPassword.Text;
                Global.SaveSettings(settingsPath);
                LoadCalendarAll();
                LoadCalendarAdmin();
                LoadCharts();
                MessageBox.Show("Данные изменены.");
                Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
            }
            else
            {
                MessageBox.Show("Выберите сотрудника.");
            }
        }
        private void dtpSelectedDate_ValueChanged(object sender, EventArgs e)
        {
            selectedDate = dtpSelectedDate.Value;
            LoadCharts();
        }
        private void LoadCalendarAll()
        {
            pnlCalendarAll.Controls.Clear();
            for (int i = 1; i <= 7; i++)
            {
                Label lblDay = new Label();
                lblDay.Text = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames[i % 7];
                lblDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lblDay.AutoSize = false;
                lblDay.Size = new System.Drawing.Size(40, 30);
                pnlCalendarAll.Controls.Add(lblDay);
            }

            DateTime firstDay = new DateTime(currentMonth.Year, currentMonth.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0) startDayOfWeek = 7;
            for (int i = 1; i < startDayOfWeek; i++)
            {
                Panel blank = new Panel();
                pnlCalendarAll.Controls.Add(blank);
            }
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = firstDay.AddDays(day - 1);
                Panel dayPanel = new Panel();
                dayPanel.BackColor = System.Drawing.Color.LightGray;
                dayPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                dayPanel.Size = new System.Drawing.Size(40, 40);
                Label lblDate = new Label();
                lblDate.Text = day.ToString();
                lblDate.AutoSize = false;
                lblDate.Size = new System.Drawing.Size(40, 20);
                lblDate.Location = new System.Drawing.Point(0, 0);
                dayPanel.Controls.Add(lblDate);
                foreach (var emp in Global.Employees.Where(e => e.Name != Global.AdminLogin))
                {
                    if (emp.IsWorking(date))
                    {
                        if (Global.IsDarkMode)
                        {
                            dayPanel.BackColor = emp.DarkColor;
                        }
                        else
                        {
                            dayPanel.BackColor = emp.LightColor;
                        }
                        lblDate.Text += $" {emp.Name}";
                        break;
                    }
                }

                pnlCalendarAll.Controls.Add(dayPanel);
            }
        }
        private void LoadCalendarAdmin()
        {
            pnlCalendarAdmin.Controls.Clear();
            for (int i = 1; i <= 7; i++)
            {
                Label lblDay = new Label();
                lblDay.Text = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames[i % 7];
                lblDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lblDay.AutoSize = false;
                lblDay.Size = new System.Drawing.Size(40, 30);
                pnlCalendarAdmin.Controls.Add(lblDay);
            }

            DateTime firstDay = new DateTime(currentMonth.Year, currentMonth.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0) startDayOfWeek = 7;
            for (int i = 1; i < startDayOfWeek; i++)
            {
                Panel blank = new Panel();
                pnlCalendarAdmin.Controls.Add(blank);
            }
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = firstDay.AddDays(day - 1);
                Panel dayPanel = new Panel();
                dayPanel.BackColor = System.Drawing.Color.LightGray;
                dayPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                dayPanel.Size = new System.Drawing.Size(40, 40);
                Label lblDate = new Label();
                lblDate.Text = day.ToString();
                lblDate.AutoSize = false;
                lblDate.Size = new System.Drawing.Size(40, 20);
                lblDate.Location = new System.Drawing.Point(0, 0);
                dayPanel.Controls.Add(lblDate);
                bool adminWorks = Global.Employees.FirstOrDefault(emp => emp.Name == Global.AdminLogin)?.IsWorking(date) ?? false;
                foreach (var emp in Global.Employees.Where(e => e.Name == Global.AdminLogin)){
                    if (adminWorks)
                    {
                        if (Global.IsDarkMode)
                        {
                            dayPanel.BackColor = emp.DarkColor;
                        }
                        else
                        {
                            dayPanel.BackColor = emp.LightColor;
                        }
                        lblDate.Text += $" {emp.Name}";
                    }
                }
                pnlCalendarAdmin.Controls.Add(dayPanel);
            }
        }
        private void LoadCharts()
        {
            pnlChartEmployees.Invalidate();
            pnlChartAdmin.Invalidate();
        }
        private void pnlChartEmployees_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Global.IsDarkMode ? Color.Black : Color.White);

            var employees = Global.Employees.Where(emp => emp.Name != Global.AdminLogin).ToList();
            int barWidth = pnlChartEmployees.Width / (employees.Count > 0 ? employees.Count : 1);
            int maxHeight = pnlChartEmployees.Height - 20;

            float maxDays = employees.Max(emp => (float)Global.GetWorkingDaysInMonth(emp, currentMonth));
            if (maxDays == 0) maxDays = 1;

            if (Global.IsDarkMode)
            {
                for (int i = 0; i < employees.Count; i++)
                {
                    Employee emp = employees[i];
                    int workingDays = Global.GetWorkingDaysInMonth(emp, currentMonth);
                    int barHeight = (int)((workingDays / maxDays) * maxHeight);
                    Rectangle bar = new Rectangle(i * barWidth, pnlChartEmployees.Height - barHeight - 20, barWidth - 5, barHeight);
                    using (Brush brush = new SolidBrush(emp.DarkColor))
                    {
                        g.FillRectangle(brush, bar);
                    }
                    g.DrawRectangle(Pens.Black, bar);
                    g.DrawString(emp.Name, this.Font, Brushes.Black, i * barWidth + 5, pnlChartEmployees.Height - 18);
                }
            }
            else
            {
                for (int i = 0; i < employees.Count; i++)
                {
                    Employee emp = employees[i];
                    int workingDays = Global.GetWorkingDaysInMonth(emp, currentMonth);
                    int barHeight = (int)((workingDays / maxDays) * maxHeight);
                    Rectangle bar = new Rectangle(i * barWidth, pnlChartEmployees.Height - barHeight - 20, barWidth - 5, barHeight);
                    using (Brush brush = new SolidBrush(emp.LightColor))
                    {
                        g.FillRectangle(brush, bar);
                    }
                    g.DrawRectangle(Pens.Black, bar);
                    g.DrawString(emp.Name, this.Font, Brushes.Black, i * barWidth + 5, pnlChartEmployees.Height - 18);
                }
            }
            
        }
        private void pnlChartAdmin_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Global.IsDarkMode ? Color.Black : Color.White);

            var admin = Global.Employees.FirstOrDefault(emp => emp.Name == Global.AdminLogin);
            if (admin == null) return;

            int workingDays = Global.GetWorkingDaysInMonth(admin, currentMonth);
            int maxHeight = pnlChartAdmin.Height - 20;
            int barHeight = maxHeight;
            Rectangle bar = new Rectangle(0, pnlChartAdmin.Height - barHeight - 20, pnlChartAdmin.Width - 5, barHeight);

            if (Global.IsDarkMode)
            {
                using (Brush brush = new SolidBrush(admin.DarkColor))
                {
                    g.FillRectangle(brush, bar);
                }
            }
            else
            {
                using (Brush brush = new SolidBrush(admin.LightColor))
                {
                    g.FillRectangle(brush, bar);
                }
                g.DrawRectangle(Pens.Black, bar);
                g.DrawString($"{admin.Name}: {workingDays} days", this.Font, Brushes.Black, 5, pnlChartAdmin.Height - 18);
            }
        }
        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            lblMonthYearAdmin.Text = currentMonth.ToString("MMMM yyyy");
            LoadCalendarAll();
            LoadCalendarAdmin();
            LoadCharts();
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            lblMonthYearAdmin.Text = currentMonth.ToString("MMMM yyyy");
            LoadCalendarAll();
            LoadCalendarAdmin();
            LoadCharts();
        }

        private void AdminPanelForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Global.SaveEmployees(System.IO.Path.Combine(Application.StartupPath, "employees.csv"));
            Global.SaveSettings(System.IO.Path.Combine(Application.StartupPath, "settings.txt"));
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm SF = new SettingsForm();
            SF.ShowDialog();
            ApplyTheme();
        }
    }
}