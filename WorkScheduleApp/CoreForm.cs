using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class CoreForm : Form
    {
        public CoreForm()
        {
            InitializeComponent();
            SignInForm SIF = new SignInForm();
            SIF.Show();
            timer1.Interval = 100;
            timer1.Tick += delegate
            {
                this.Hide();
                timer1.Stop();
                timer1.Dispose();
            };
            timer1.Start();

        }
    }
}
