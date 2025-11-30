using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_24520248_TranThanhDan
{
    public partial class BAI02 : Form
    {
        System.Windows.Forms.Timer timer;
        string Ngaythangnam;
        public BAI02()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Time_Tick;
            Ngaythangnam = DateTime.Now.ToString("dddd, MMMM dd, yyyy ");
            timer.Start();
            ClockBox.Text = "";
        }
        void Time_Tick(object sender, EventArgs e)
        {
            ClockBox.Text = Ngaythangnam + DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
