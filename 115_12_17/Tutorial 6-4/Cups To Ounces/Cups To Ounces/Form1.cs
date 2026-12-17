using System;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups;    

            if (double.TryParse(cupsTextBox.Text, out cups))
            {
                double ounces = Cups_To_Ounces(cups);

                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                MessageBox.Show(
                    "請輸入有效的杯數。",
                    "輸入錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private double Cups_To_Ounces(double cups)
        {
            return cups * 8;    
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
