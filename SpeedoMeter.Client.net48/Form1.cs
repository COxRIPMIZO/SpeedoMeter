using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpeedoMeter.Client.net48
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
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
