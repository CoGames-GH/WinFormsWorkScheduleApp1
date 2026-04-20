using NPOI.SS.Formula.Functions;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class CalendarForm : Form
    {
        private DateTime currentMonth = DateTime.Now;
        private Employee currentEmployee;
        public CalendarForm() : this(null) { }
        public CalendarForm(Employee emp)
        {
            ApplyTheme();
            InitializeComponent();
            currentEmployee = emp;
            LoadCalendar();
        }
        private void CalendarForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            lblMonthYear.Text = currentMonth.ToString("MMMM yyyy");
            LoadCalendar();
        }

        private void ApplyTheme()
        {
            if (Global.IsDarkMode)
            {
                this.BackColor = Color.Black;
                this.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;
            }
        }
        private void LoadCalendar()
        {
            pnlCalendar.Controls.Clear();
            for (int i = 1; i <= 7; i++)
            {
                Label lblDay = new Label();
                lblDay.Text = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames[i % 7];
                lblDay.TextAlign = ContentAlignment.MiddleCenter;
                lblDay.AutoSize = false;
                lblDay.Size = new Size(40, 30);
                pnlCalendar.Controls.Add(lblDay);
            }
            DateTime firstDay = new DateTime(currentMonth.Year, currentMonth.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0) startDayOfWeek = 7;
            for (int i = 1; i < startDayOfWeek; i++)
            {
                Panel blank = new Panel();
                pnlCalendar.Controls.Add(blank);
            }
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = firstDay.AddDays(day - 1);
                Panel dayPanel = new Panel();
                dayPanel.BackColor = Color.LightGray;
                dayPanel.BorderStyle = BorderStyle.FixedSingle;
                dayPanel.Size = new Size(40, 40);
                Label lblDate = new Label();
                lblDate.Text = day.ToString();
                lblDate.AutoSize = false;
                lblDate.Size = new Size(40, 20);
                lblDate.Location = new Point(0, 0);
                dayPanel.Controls.Add(lblDate);
                if (currentEmployee != null && currentEmployee.IsWorking(date))
                {
                    if (Global.IsDarkMode)
                    {
                        dayPanel.BackColor = currentEmployee.DarkColor;
                    }
                    else
                    {
                        dayPanel.BackColor = currentEmployee.LightColor;
                    }
                    lblDate.Text += " Work";
                }

                pnlCalendar.Controls.Add(dayPanel);
            }
        }
        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            lblMonthYear.Text = currentMonth.ToString("MMMM yyyy");
            LoadCalendar();
        }
        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            lblMonthYear.Text = currentMonth.ToString("MMMM yyyy");
            LoadCalendar();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm SF = new SettingsForm();
            SF.ShowDialog();
            ApplyTheme();
        }
    }
}