namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnStart.Click += btnStart_Click;
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtOriginalValue.Text, out int value))
            {
                MessageBox.Show(
                    "請輸入有效的數字。",
                    "輸入錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Value(value);
        }

        private void Value(int value)
        {
            // 顯示傳入方法時的原始值
            lblChangingValueContent.Text = value.ToString();

            // value 是傳值取得的複本，因此只修改方法內的 value
            value *= 10;

            // 顯示乘以 10 後的結果
            lblModifiedValueContent.Text = value.ToString();
        }
    }
}
