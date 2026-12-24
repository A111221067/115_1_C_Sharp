using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Display_Elements
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getNamesButton_Click(object sender, EventArgs e)
        {

            const int SIZE = 3;
            string[] names = new string[SIZE];
            TextBox[] inputNames = new TextBox[SIZE] { name1TextBox, name2TextBox, name3TextBox };

            for (int index = 0; index < SIZE; index++)
            {
                names[index] = inputNames[index].Text;
            }


            for (int i = 0; i < SIZE; i++)
            {
                MessageBox.Show(names[i]);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void name1TextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}