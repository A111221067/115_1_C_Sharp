using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        private readonly Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int sideUp_1 = 0;
            int sideUp_2 = 0;

            sideUp_1 = random.Next(2);
            sideUp_2 = random.Next(2);

            if (sideUp_1 == 0)
            {
                headsPictureBox.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                headsPictureBox.Visible = false;
                tailsPictureBox.Visible = true;
            }
            if (sideUp_2 == 0)
            {
                pictureBox1.Image = Properties.Resources.Heads1;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.Tails1;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
