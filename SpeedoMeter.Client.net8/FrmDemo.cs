using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace SpeedoMeter.Client.net8
{
    public partial class FrmDemo : Form
    {
        public FrmDemo()
        {
            InitializeComponent();
        }

        private void FrmDemo_Load(object sender, EventArgs e)
        {
            Timer timer = new Timer();

            timer.Start();
            timer.Interval = 100;

            timer.Tick += (s, d) =>
            {
                speedometerControl1.Value += 1;
            };
        }
    }
}
