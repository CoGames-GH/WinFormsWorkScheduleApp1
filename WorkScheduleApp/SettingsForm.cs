using System;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            rbLight.Checked = !Global.IsDarkMode;
            rbDark.Checked = Global.IsDarkMode;
            rbSystem.Checked = false; 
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
        private void rbLight_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLight.Checked) Global.IsDarkMode = false;
        }

        private void rbDark_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDark.Checked) Global.IsDarkMode = true;
        }

        private void rbSystem_CheckedChanged(object sender, EventArgs e)
        {
            Global.IsDarkMode = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Global.SaveSettings(System.IO.Path.Combine(Application.StartupPath, "settings.txt"));
            this.Close();
        }
    }
}