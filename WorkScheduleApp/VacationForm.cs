using System;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class VacationForm : Form
    {
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        private bool _isAdding; 

        public VacationForm(bool isAdding = true)
        {
            ApplyTheme();
            InitializeComponent();
            _isAdding = isAdding;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddDays(7);
            this.Text = _isAdding ? "Выберите даты добавления отпуска" : "Выберите даты для удаления отпуска";
            btnOK.Text = _isAdding ? "Добавить" : "Удалить";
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
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            StartDate = dtpStartDate.Value.Date;
            EndDate = dtpEndDate.Value.Date;
            if (StartDate > EndDate)
            {
                string action = _isAdding ? "Добавить" : "Удалить";
                MessageBox.Show($"Начальная дата должна быть позже или в день окончания другого отпуска {action} .", "Неверные даты", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}