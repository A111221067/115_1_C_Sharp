using System.Drawing;
using System.Windows.Forms;

namespace PrintShop
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label titleLabel = null!;
        private Label pageCountLabel = null!;
        private TextBox pageCountTextBox = null!;
        private GroupBox printTypeGroupBox = null!;
        private RadioButton blackWhiteRadioButton = null!;
        private RadioButton colorRadioButton = null!;
        private CheckBox bindingCheckBox = null!;
        private Button calculateButton = null!;
        private Button clearButton = null!;
        private GroupBox resultGroupBox = null!;
        private Label unitPriceLabel = null!;
        private Label bindingFeeLabel = null!;
        private Label totalLabel = null!;
        private Label unitPriceResultLabel = null!;
        private Label bindingFeeResultLabel = null!;
        private Label totalResultLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            pageCountLabel = new Label();
            pageCountTextBox = new TextBox();
            printTypeGroupBox = new GroupBox();
            blackWhiteRadioButton = new RadioButton();
            colorRadioButton = new RadioButton();
            bindingCheckBox = new CheckBox();
            calculateButton = new Button();
            clearButton = new Button();
            resultGroupBox = new GroupBox();
            unitPriceLabel = new Label();
            bindingFeeLabel = new Label();
            totalLabel = new Label();
            unitPriceResultLabel = new Label();
            bindingFeeResultLabel = new Label();
            totalResultLabel = new Label();
            errorMessageLabel = new Label();
            printTypeGroupBox.SuspendLayout();
            resultGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(20, 49, 77);
            titleLabel.Location = new Point(52, 65);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(459, 61);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "校園影印店費用試算";
            // 
            // pageCountLabel
            // 
            pageCountLabel.AutoSize = true;
            pageCountLabel.ForeColor = Color.FromArgb(65, 86, 105);
            pageCountLabel.Location = new Point(52, 155);
            pageCountLabel.Name = "pageCountLabel";
            pageCountLabel.Size = new Size(243, 30);
            pageCountLabel.TabIndex = 1;
            pageCountLabel.Text = "列印張數（1 ~ 100）";
            // 
            // pageCountTextBox
            // 
            pageCountTextBox.BorderStyle = BorderStyle.FixedSingle;
            pageCountTextBox.Font = new Font("Microsoft JhengHei UI", 14F);
            pageCountTextBox.Location = new Point(331, 149);
            pageCountTextBox.Name = "pageCountTextBox";
            pageCountTextBox.Size = new Size(136, 43);
            pageCountTextBox.TabIndex = 2;
            // 
            // printTypeGroupBox
            // 
            printTypeGroupBox.Controls.Add(blackWhiteRadioButton);
            printTypeGroupBox.Controls.Add(colorRadioButton);
            printTypeGroupBox.ForeColor = Color.FromArgb(65, 86, 105);
            printTypeGroupBox.Location = new Point(45, 225);
            printTypeGroupBox.Name = "printTypeGroupBox";
            printTypeGroupBox.Size = new Size(710, 61);
            printTypeGroupBox.TabIndex = 3;
            printTypeGroupBox.TabStop = false;
            printTypeGroupBox.Text = "列印類型";
            printTypeGroupBox.Enter += printTypeGroupBox_Enter;
            // 
            // blackWhiteRadioButton
            // 
            blackWhiteRadioButton.AutoSize = true;
            blackWhiteRadioButton.Checked = true;
            blackWhiteRadioButton.Location = new Point(19, 28);
            blackWhiteRadioButton.Name = "blackWhiteRadioButton";
            blackWhiteRadioButton.Size = new Size(86, 34);
            blackWhiteRadioButton.TabIndex = 0;
            blackWhiteRadioButton.TabStop = true;
            blackWhiteRadioButton.Text = "黑白";
            blackWhiteRadioButton.UseVisualStyleBackColor = true;
            // 
            // colorRadioButton
            // 
            colorRadioButton.AutoSize = true;
            colorRadioButton.Location = new Point(145, 28);
            colorRadioButton.Name = "colorRadioButton";
            colorRadioButton.Size = new Size(86, 34);
            colorRadioButton.TabIndex = 1;
            colorRadioButton.Text = "彩色";
            colorRadioButton.UseVisualStyleBackColor = true;
            // 
            // bindingCheckBox
            // 
            bindingCheckBox.AutoSize = true;
            bindingCheckBox.Checked = true;
            bindingCheckBox.CheckState = CheckState.Checked;
            bindingCheckBox.ForeColor = Color.FromArgb(65, 86, 105);
            bindingCheckBox.Location = new Point(45, 320);
            bindingCheckBox.Name = "bindingCheckBox";
            bindingCheckBox.Size = new Size(295, 34);
            bindingCheckBox.TabIndex = 4;
            bindingCheckBox.Text = "加購裝訂（每靠 10 元）";
            bindingCheckBox.UseVisualStyleBackColor = true;
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.FromArgb(22, 87, 133);
            calculateButton.FlatAppearance.BorderSize = 0;
            calculateButton.FlatStyle = FlatStyle.Flat;
            calculateButton.ForeColor = Color.White;
            calculateButton.Location = new Point(45, 372);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(132, 44);
            calculateButton.TabIndex = 5;
            calculateButton.Text = "試算";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += CalculateButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.White;
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.ForeColor = Color.FromArgb(90, 105, 118);
            clearButton.Location = new Point(194, 372);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(132, 44);
            clearButton.TabIndex = 6;
            clearButton.Text = "清除";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += ClearButton_Click;
            // 
            // resultGroupBox
            // 
            resultGroupBox.Controls.Add(unitPriceLabel);
            resultGroupBox.Controls.Add(bindingFeeLabel);
            resultGroupBox.Controls.Add(totalLabel);
            resultGroupBox.Controls.Add(unitPriceResultLabel);
            resultGroupBox.Controls.Add(bindingFeeResultLabel);
            resultGroupBox.Controls.Add(totalResultLabel);
            resultGroupBox.ForeColor = Color.FromArgb(65, 86, 105);
            resultGroupBox.Location = new Point(45, 475);
            resultGroupBox.Name = "resultGroupBox";
            resultGroupBox.Size = new Size(710, 174);
            resultGroupBox.TabIndex = 7;
            resultGroupBox.TabStop = false;
            resultGroupBox.Text = "試算結果";
            // 
            // unitPriceLabel
            // 
            unitPriceLabel.AutoSize = true;
            unitPriceLabel.Location = new Point(24, 34);
            unitPriceLabel.Name = "unitPriceLabel";
            unitPriceLabel.Size = new Size(109, 30);
            unitPriceLabel.TabIndex = 0;
            unitPriceLabel.Text = "每張單價";
            // 
            // bindingFeeLabel
            // 
            bindingFeeLabel.AutoSize = true;
            bindingFeeLabel.Location = new Point(24, 76);
            bindingFeeLabel.Name = "bindingFeeLabel";
            bindingFeeLabel.Size = new Size(85, 30);
            bindingFeeLabel.TabIndex = 1;
            bindingFeeLabel.Text = "裝訂費";
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            totalLabel.ForeColor = Color.FromArgb(22, 87, 133);
            totalLabel.Location = new Point(24, 119);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(127, 36);
            totalLabel.TabIndex = 2;
            totalLabel.Text = "應付金額";
            // 
            // unitPriceResultLabel
            // 
            unitPriceResultLabel.AutoSize = true;
            unitPriceResultLabel.Location = new Point(636, 34);
            unitPriceResultLabel.Name = "unitPriceResultLabel";
            unitPriceResultLabel.Size = new Size(57, 30);
            unitPriceResultLabel.TabIndex = 3;
            unitPriceResultLabel.Text = "1 元";
            // 
            // bindingFeeResultLabel
            // 
            bindingFeeResultLabel.AutoSize = true;
            bindingFeeResultLabel.Location = new Point(625, 76);
            bindingFeeResultLabel.Name = "bindingFeeResultLabel";
            bindingFeeResultLabel.Size = new Size(71, 30);
            bindingFeeResultLabel.TabIndex = 4;
            bindingFeeResultLabel.Text = "10 元";
            // 
            // totalResultLabel
            // 
            totalResultLabel.AutoSize = true;
            totalResultLabel.Font = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold);
            totalResultLabel.ForeColor = Color.FromArgb(22, 87, 133);
            totalResultLabel.Location = new Point(588, 119);
            totalResultLabel.Name = "totalResultLabel";
            totalResultLabel.Size = new Size(72, 50);
            totalResultLabel.TabIndex = 5;
            totalResultLabel.Text = " 元";
            // 
            // errorMessageLabel
            // 
            errorMessageLabel.AutoSize = true;
            errorMessageLabel.ForeColor = Color.Firebrick;
            errorMessageLabel.Location = new Point(510, 149);
            errorMessageLabel.Name = "errorMessageLabel";
            errorMessageLabel.Size = new Size(0, 30);
            errorMessageLabel.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 248, 250);
            ClientSize = new Size(800, 700);
            Controls.Add(errorMessageLabel);
            Controls.Add(titleLabel);
            Controls.Add(pageCountLabel);
            Controls.Add(pageCountTextBox);
            Controls.Add(printTypeGroupBox);
            Controls.Add(bindingCheckBox);
            Controls.Add(calculateButton);
            Controls.Add(clearButton);
            Controls.Add(resultGroupBox);
            Font = new Font("Microsoft JhengHei UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "校園影印店";
            Load += Form1_Load;
            printTypeGroupBox.ResumeLayout(false);
            printTypeGroupBox.PerformLayout();
            resultGroupBox.ResumeLayout(false);
            resultGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label errorMessageLabel;
    }
}
