using System;
using System.Windows.Forms;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            pageCountTextBox.Text = string.Empty;

            blackWhiteRadioButton.Checked = true;
            colorRadioButton.Checked = false;

            bindingCheckBox.Checked = false;

            errorMessageLabel.Text = string.Empty;
            unitPriceResultLabel.Text = "—";
            bindingFeeResultLabel.Text = "—";
            totalResultLabel.Text = "—";

            bindingCheckBox.Text = "加購裝訂（每本 10 元）";
        }

        private void CalculateButton_Click(object? sender, EventArgs e)
        {
            errorMessageLabel.Text = string.Empty;

            if (!int.TryParse(pageCountTextBox.Text, out int pageCount) ||
                pageCount < 1 ||
                pageCount > 100)
            {
                errorMessageLabel.Text = "請輸入 1 到 100 之間的整數。";
                ResetResults();
                pageCountTextBox.Focus();
                return;
            }

            int unitPrice;

            if (colorRadioButton.Checked)
            {
                unitPrice = 5;
            }
            else
            {
                unitPrice = pageCount >= 30 ? 1 : 2;
            }

            int bindingFee = bindingCheckBox.Checked ? 10 : 0;
            int total = pageCount * unitPrice + bindingFee;

            unitPriceResultLabel.Text = $"{unitPrice} 元";
            bindingFeeResultLabel.Text = $"{bindingFee} 元";
            totalResultLabel.Text = $"{total} 元";
        }

        private void ClearButton_Click(object? sender, EventArgs e)
        {
            pageCountTextBox.Text = string.Empty;

            blackWhiteRadioButton.Checked = true;
            colorRadioButton.Checked = false;

            bindingCheckBox.Checked = false;

            errorMessageLabel.Text = string.Empty;
            ResetResults();

            pageCountTextBox.Focus();
        }

        private void ResetResults()
        {
            unitPriceResultLabel.Text = "—";
            bindingFeeResultLabel.Text = "—";
            totalResultLabel.Text = "—";
        }

        private void printTypeGroupBox_Enter(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
