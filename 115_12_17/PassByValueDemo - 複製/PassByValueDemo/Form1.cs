namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnStart.Click += btnStart_Click;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int inputValue;

            if (int.TryParse(txtOriginalValue.Text, out inputValue))
            {
                inputValue = modifyValue(inputValue);
                lblModifiedValueContent.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private int modifyValue(int value)
        {
            value *= 10; // 嘗試修改傳入的值

            lblChangingValueContent.Text = value.ToString(); // 顯示修改中的值

            return value; // 返回修改後的值
        }
    }
}
