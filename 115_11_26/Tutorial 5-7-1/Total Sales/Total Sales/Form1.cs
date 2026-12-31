using System;
using System.Windows.Forms;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        private Label errorLabel;

        public Form1()
        {
            InitializeComponent();

            // 建立錯誤訊息標籤，並設定其外觀與位置
            errorLabel = new Label();
            errorLabel.AutoSize = true;
            errorLabel.ForeColor = System.Drawing.Color.Red;
            errorLabel.Location = new System.Drawing.Point(12, 80);
            this.Controls.Add(errorLabel);
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            int pageCount;

            // 將文字盒中的內容轉換為整數，並檢查頁數是否介於 1 到 100
            if (!int.TryParse(pageCountTextBox.Text, out pageCount) ||
                pageCount < 1 ||
                pageCount > 100)
            {
                // 輸入不正確時顯示錯誤訊息
                errorLabel.Text = "請輸入 1 到 100 之間的整數。";

                // 清除先前計算結果，避免顯示過期資料
                ResetResults();
                return;
            }

            // 輸入正確時清除錯誤訊息
            errorLabel.Text = "";

            int unitPrice;

            // 判斷是否選擇黑白列印
            if (blackWhiteRadioButton.Checked)
            {
                // 黑白列印滿 30 頁時，每頁 1 元
                if (pageCount >= 30)
                {
                    unitPrice = 1;
                }
                // 黑白列印未滿 30 頁時，每頁 2 元
                else
                {
                    unitPrice = 2;
                }
            }
            // 彩色列印固定為每頁 5 元
            else
            {
                unitPrice = 5;
            }

            int bindingFee;

            // 判斷是否需要裝訂
            if (bindingCheckBox.Checked)
            {
                // 選擇裝訂時收取 10 元
                bindingFee = 10;
            }
            else
            {
                // 不裝訂時不收費
                bindingFee = 0;
            }

            // 計算總金額：頁數 × 每頁單價 + 裝訂費
            int totalAmount = pageCount * unitPrice + bindingFee;

            // 將計算結果顯示在表單上
            unitPriceValueLabel.Text = unitPrice.ToString() + " 元";
            bindingFeeValueLabel.Text = bindingFee.ToString() + " 元";
            totalAmountValueLabel.Text = totalAmount.ToString() + " 元";
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // 清除頁數輸入
            pageCountTextBox.Text = "";

            // 將列印方式恢復為預設的黑白列印
            blackWhiteRadioButton.Checked = true;
            colorRadioButton.Checked = false;

            // 取消裝訂選項
            bindingCheckBox.Checked = false;

            // 清除錯誤訊息
            errorLabel.Text = "";

            // 清除計算結果
            ResetResults();

            // 將游標移回頁數輸入框，方便重新輸入
            pageCountTextBox.Focus();
        }

        private void ResetResults()
        {
            // 將所有計算結果恢復為未計算狀態
            unitPriceValueLabel.Text = "—";
            bindingFeeValueLabel.Text = "—";
            totalAmountValueLabel.Text = "—";
        }
    }
}
