namespace BTH4_24520248_TranThanhDan
{
    public partial class BAI01 : Form
    {
        bool click = true;
        bool doubleclick= true;
        bool wheel= true;
        public BAI01()
        {
            InitializeComponent();
            this.MouseClick += Mouse_Click;
            this.MouseDoubleClick += Mouse_DoubleClick;
            this.MouseWheel += Mouse_Wheel;
            this.KeyDown += On_Key_Down;

        }
        private void Mouse_Click(object sender, MouseEventArgs e)
        {
            if (click)
            {
                click = false;
                MessageBox.Show($"Bạn vừa click chuột!Tọa độ {e.X}, {e.Y}");
            }
        }
        private void Mouse_DoubleClick(object sender, MouseEventArgs e)
        {
            if (doubleclick)
            {
                doubleclick = false;
                MessageBox.Show($"Bạn vừa double click chuột! Tọa độ {e.X}, {e.Y}");
            }
        }
        private void Mouse_Wheel(object sender, MouseEventArgs e)
        {
            if (wheel)
            {
                wheel = false;
                MessageBox.Show("Bạn vừa cuộn chuột!");
            }
        }
        private void On_Key_Press(object sender, KeyPressEventArgs e)
        {
            MessageBox.Show($"Bạn vừa nhấn phím {e.KeyChar}\n" +
                            $"Có mã ASCII: {(int)(e.KeyChar)}\n");
        }
        void On_Key_Down(object sender, KeyEventArgs e)
        {
            MessageBox.Show($"Bạn vừa nhấn phím {e.KeyCode.ToString()}\n" +
                            $"Có mã ASCII: {(int)(e.KeyValue)}\n");
        }

    }
}
