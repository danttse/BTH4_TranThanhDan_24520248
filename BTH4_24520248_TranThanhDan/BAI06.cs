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
    public partial class BAI06 : Form
    {
        string Thumucnguon;
        string Thumucdich;
        public BAI06()
        {
            InitializeComponent();
            OpenFolder1.Click += MoFileDialog1;
            OpenFolder2.Click += MoFileDialog2;
            StartCopyBtn.Click += StartCopyBtn_Click;
        }

        private void StartCopyBtn_Click(object? sender, EventArgs e)
        {
            if (Directory.Exists(Thumucnguon) && Directory.Exists(Thumucdich))
            {
                var listoffile = Directory.GetFiles(Thumucnguon);
                int NumofFile = listoffile.Count();
                int dem = 1;
                foreach (var file in listoffile)
                {
                    progressBar.Value = (dem / NumofFile) *100;
                    dem++;
                    string filename = Path.GetFileName(file);
                    LabelCopyProcess.Text = "Đang sao chép: " + filename;
                    string newfilename = Path.Combine(Thumucdich, filename);
                    File.Copy(file, newfilename, true);
                }
            }
            else
                MessageBox.Show("Có vấn đề liên quan đến đường dẫn thư mục!");
        }

        void MoFileDialog1(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                Thumucnguon = folderBrowserDialog.SelectedPath;
                Folder1.Text = Thumucnguon;
            }
        }
        void MoFileDialog2(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                Thumucdich=folderBrowserDialog.SelectedPath;
                Folder2.Text = Thumucdich;
            }    
        }

    }
}
