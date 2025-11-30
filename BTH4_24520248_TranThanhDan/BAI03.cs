using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_24520248_TranThanhDan
{
    public partial class BAI03 : Form
    {
        string layoutTimebox;
        string FileAdress="";
        public BAI03()
        {
            InitializeComponent();
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            layoutTimebox="Hôm nay là ngày "+DateTime.Now.ToString("dd/MM/yyyy")+"-Bây giờ là ";
            TimeShow.Text = layoutTimebox + DateTime.Now.ToString("hh:mm:ss tt");
            timer.Start();
            openFileToolStripMenuItem.Click += OpenFileToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
        }

        private void ExitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void OpenFileToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            FileDialog fileDialog = new OpenFileDialog() { Filter = "Media File|*.avi;*.mpeg;*.wav;*.midi;*.mp4;*.mp3" };
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                FileAdress=(new FileInfo(fileDialog.FileName)).FullName;
                PlayMedia();
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            TimeShow.Text= layoutTimebox+DateTime.Now.ToString("hh:mm:ss tt");
        }
        void PlayMedia()
        {
            axWindowsMediaPlayer1.URL = FileAdress;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

    }
}
