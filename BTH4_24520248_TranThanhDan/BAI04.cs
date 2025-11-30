using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_24520248_TranThanhDan
{
    public partial class BAI04 : Form
    {
        string FontFamily;
        FontStyle style;
        int FontSize;
        string FileAdress;
        public BAI04()
        {
            InitializeComponent();
            CreateListItem();
            FirstSetting();
            FontFamilyToolStrip.SelectedIndexChanged += FontFamilyToolStrip_SelectedIndexChanged;
            FontSizeToolStrip.SelectedIndexChanged += FontSizeToolStrip_SelectedIndexChanged;
            ItalicToolStrip.Click += ChooseFontStyle;
            BoldStyleToolStrip.Click += ChooseFontStyle;
            UnderlineToolStrip.Click += ChooseFontStyle;
            NewFileToolStrip.Click += CreateANewFile;
            TaoVanBanItem.Click += CreateANewFile;
            SaveFileToolStrip.Click += SaveThisFile;
            LuuNoiDungItem.Click += SaveThisFile;
            MoTapTinItem.Click += OpenFile;
            DinhDangMenuItem.Click += ShowFontDialog;
            ThoatItem.Click +=(_,_)=> this.Close();
        }

        private void FontSizeToolStrip_SelectedIndexChanged(object? sender, EventArgs e)
        {
            FontSize=int.Parse(FontSizeToolStrip.Text);
            SetLayout();
        }

        private void FontFamilyToolStrip_SelectedIndexChanged(object? sender, EventArgs e)
        {
            FontFamily = FontFamilyToolStrip.Text;
            SetLayout();
        }

        void CreateListItem()
        {
            InstalledFontCollection ListSystemFont=new InstalledFontCollection();
            foreach (var font in ListSystemFont.Families)
            {
                FontFamilyToolStrip.Items.Add(font.Name);
            }
            int[] ListSize = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var i in ListSize) {
                FontSizeToolStrip.Items.Add(i.ToString());
            }
        }
        void SetLayout()
        {
            richTextBox1.Font = new Font(FontFamily, FontSize, style);
        }
        void ChooseFontStyle(object? sender, EventArgs e)
        {
            ToolStripItem temp=sender as ToolStripItem;
            FontStyle current=richTextBox1.Font.Style;
            switch (temp.Text)
            {
                case "Bold":
                    style = current ^ FontStyle.Bold;
                    break;
                case "Italic":
                    style = current ^ FontStyle.Italic;
                    break;
                default:
                    style = current ^ FontStyle.Underline;
                    break;
            }    
            SetLayout();
        }
        void SaveThisFile(object? sender, EventArgs e)
        {
            if (FileAdress.Length == 0)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)| *.rtf";
                saveFileDialog.DefaultExt = "rtf";
                saveFileDialog.AddExtension = true;
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    FileAdress = saveFileDialog.FileName;
                }

            }
            else
            {
                string ext = Path.GetExtension(FileAdress).ToLower();
                if (ext == ".rtf")
                    richTextBox1.SaveFile(FileAdress, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.SaveFile(FileAdress, RichTextBoxStreamType.PlainText);
                MessageBox.Show("Đã lưu thành công!");
            }
        }
        void OpenFile(object? sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Format| *.rtf;*.txt"; ;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileAdress=openFileDialog.FileName;
                string ext = Path.GetExtension(openFileDialog.FileName).ToLower();
                if (ext == ".rtf")
                    richTextBox1.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.PlainText);
            }    
        }
        void CreateANewFile(object? sender, EventArgs e)
        {
            if (FileAdress.Length>0)
            {
                richTextBox1.SaveFile(FileAdress, RichTextBoxStreamType.RichText);
                MessageBox.Show("Đã lưu văn bản vào file cũ!");
            }
            FirstSetting();
        }
        void FirstSetting()
        {
            richTextBox1.Text = "";
            FontFamily = "Tahoma";
            style = FontStyle.Regular;
            FontSize = 14;
            FileAdress = "";
            FontFamilyToolStrip.Text = FontFamily;
            FontSizeToolStrip.Text = FontSize.ToString();
            SetLayout();
        }
        void ShowFontDialog(object? sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                FontFamily = fontDialog.Font.Name;
                FontSize = (int)(fontDialog.Font.Size);
                style = fontDialog.Font.Style;
                FontFamilyToolStrip.Text= FontFamily;
                FontSizeToolStrip.Text = FontSize.ToString();
                SetLayout();
            }    
        }
    }
}
