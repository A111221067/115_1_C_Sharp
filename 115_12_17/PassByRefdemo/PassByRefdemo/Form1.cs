namespace PassByRefdemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            startButton.Click += StartButton_Click;
        }

        private void StartButton_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(originalValueTextBox.Text, out int value))
            {
                MessageBox.Show(
                    "請輸入有效的數字。",
                    "輸入錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            editingValueLabel.Text = value.ToString();

            MultiplyByTen(ref value);

            modifiedValueLabel.Text = value.ToString();
            valueContentLabel.Text = value.ToString();
        }

        private static void MultiplyByTen(ref int value)
        {
            value *= 10;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }
    }
}
