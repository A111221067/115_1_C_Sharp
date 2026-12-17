using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 提撥比例常數
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            // 初始化表單元件
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m;
            decimal bonus = 0m;

            // 按下計算按鈕時，執行退休金提撥計算流程
            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution =
                    CalculateContribution(grossPay, bonus);

                // 顯示計算後的退休金提撥金額
                contributionLabel.Text = contribution.ToString("C");
            }
        }

        private bool InputIsValid(
            ref decimal grossPay,
            ref decimal bonus)
        {
            bool isValid = false;

            if (decimal.TryParse(
                grossPayTextBox.Text,
                out grossPay))
            {
                if (decimal.TryParse(
                    bonusTextBox.Text,
                    out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金格式錯誤");
                }
            }
            else
            {
                isValid = false;
                MessageBox.Show("總薪資格式錯誤");
            }

            return isValid;
        }

        private decimal CalculateContribution(
            decimal grossPay,
            decimal bonus)
        {
            // 計算退休金提撥金額
            return (grossPay + bonus) * CONTRIB_RATE;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前視窗
            this.Close();
        }
    }
}
