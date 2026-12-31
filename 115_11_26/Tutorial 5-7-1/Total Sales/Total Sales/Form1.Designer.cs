namespace Total_Sales
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.pageCountLabel = new System.Windows.Forms.Label();
            this.pageCountTextBox = new System.Windows.Forms.TextBox();
            this.printTypeGroupBox = new System.Windows.Forms.GroupBox();
            this.colorRadioButton = new System.Windows.Forms.RadioButton();
            this.blackWhiteRadioButton = new System.Windows.Forms.RadioButton();
            this.bindingCheckBox = new System.Windows.Forms.CheckBox();
            this.calculateButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.resultGroupBox = new System.Windows.Forms.GroupBox();
            this.totalAmountValueLabel = new System.Windows.Forms.Label();
            this.bindingFeeValueLabel = new System.Windows.Forms.Label();
            this.unitPriceValueLabel = new System.Windows.Forms.Label();
            this.totalAmountLabel = new System.Windows.Forms.Label();
            this.bindingFeeLabel = new System.Windows.Forms.Label();
            this.unitPriceLabel = new System.Windows.Forms.Label();
            this.printTypeGroupBox.SuspendLayout();
            this.resultGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(66)))), ((int)(((byte)(105)))));
            this.titleLabel.Location = new System.Drawing.Point(73, 46);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(382, 50);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "校園影印店費用試算";
            // 
            // pageCountLabel
            // 
            this.pageCountLabel.AutoSize = true;
            this.pageCountLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.pageCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(82)))), ((int)(((byte)(108)))));
            this.pageCountLabel.Location = new System.Drawing.Point(77, 150);
            this.pageCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pageCountLabel.Name = "pageCountLabel";
            this.pageCountLabel.Size = new System.Drawing.Size(237, 30);
            this.pageCountLabel.TabIndex = 1;
            this.pageCountLabel.Text = "列印張數（1～100）";
            // 
            // pageCountTextBox
            // 
            this.pageCountTextBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.pageCountTextBox.Location = new System.Drawing.Point(373, 143);
            this.pageCountTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pageCountTextBox.Name = "pageCountTextBox";
            this.pageCountTextBox.Size = new System.Drawing.Size(183, 38);
            this.pageCountTextBox.TabIndex = 2;
            // 
            // printTypeGroupBox
            // 
            this.printTypeGroupBox.Controls.Add(this.colorRadioButton);
            this.printTypeGroupBox.Controls.Add(this.blackWhiteRadioButton);
            this.printTypeGroupBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.printTypeGroupBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(82)))), ((int)(((byte)(108)))));
            this.printTypeGroupBox.Location = new System.Drawing.Point(66, 233);
            this.printTypeGroupBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.printTypeGroupBox.Name = "printTypeGroupBox";
            this.printTypeGroupBox.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.printTypeGroupBox.Size = new System.Drawing.Size(969, 97);
            this.printTypeGroupBox.TabIndex = 3;
            this.printTypeGroupBox.TabStop = false;
            this.printTypeGroupBox.Text = "列印類型";
            // 
            // colorRadioButton
            // 
            this.colorRadioButton.AutoSize = true;
            this.colorRadioButton.Location = new System.Drawing.Point(199, 38);
            this.colorRadioButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.colorRadioButton.Name = "colorRadioButton";
            this.colorRadioButton.Size = new System.Drawing.Size(86, 34);
            this.colorRadioButton.TabIndex = 1;
            this.colorRadioButton.Text = "彩色";
            this.colorRadioButton.UseVisualStyleBackColor = true;
            // 
            // blackWhiteRadioButton
            // 
            this.blackWhiteRadioButton.AutoSize = true;
            this.blackWhiteRadioButton.Checked = true;
            this.blackWhiteRadioButton.Location = new System.Drawing.Point(27, 38);
            this.blackWhiteRadioButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.blackWhiteRadioButton.Name = "blackWhiteRadioButton";
            this.blackWhiteRadioButton.Size = new System.Drawing.Size(86, 34);
            this.blackWhiteRadioButton.TabIndex = 0;
            this.blackWhiteRadioButton.TabStop = true;
            this.blackWhiteRadioButton.Text = "黑白";
            this.blackWhiteRadioButton.UseVisualStyleBackColor = true;
            // 
            // bindingCheckBox
            // 
            this.bindingCheckBox.AutoSize = true;
            this.bindingCheckBox.Checked = true;
            this.bindingCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.bindingCheckBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.bindingCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(82)))), ((int)(((byte)(108)))));
            this.bindingCheckBox.Location = new System.Drawing.Point(67, 364);
            this.bindingCheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bindingCheckBox.Name = "bindingCheckBox";
            this.bindingCheckBox.Size = new System.Drawing.Size(295, 34);
            this.bindingCheckBox.TabIndex = 4;
            this.bindingCheckBox.Text = "加購裝訂（每筆 10 元）";
            this.bindingCheckBox.UseVisualStyleBackColor = true;
            // 
            // calculateButton
            // 
            this.calculateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(83)))), ((int)(((byte)(127)))));
            this.calculateButton.FlatAppearance.BorderSize = 0;
            this.calculateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calculateButton.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.calculateButton.ForeColor = System.Drawing.Color.White;
            this.calculateButton.Location = new System.Drawing.Point(67, 427);
            this.calculateButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(181, 56);
            this.calculateButton.TabIndex = 5;
            this.calculateButton.Text = "試算";
            this.calculateButton.UseVisualStyleBackColor = false;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.clearButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(82)))), ((int)(((byte)(108)))));
            this.clearButton.Location = new System.Drawing.Point(271, 427);
            this.clearButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(181, 56);
            this.clearButton.TabIndex = 6;
            this.clearButton.Text = "清除";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // resultGroupBox
            // 
            this.resultGroupBox.Controls.Add(this.totalAmountValueLabel);
            this.resultGroupBox.Controls.Add(this.bindingFeeValueLabel);
            this.resultGroupBox.Controls.Add(this.unitPriceValueLabel);
            this.resultGroupBox.Controls.Add(this.totalAmountLabel);
            this.resultGroupBox.Controls.Add(this.bindingFeeLabel);
            this.resultGroupBox.Controls.Add(this.unitPriceLabel);
            this.resultGroupBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.resultGroupBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(82)))), ((int)(((byte)(108)))));
            this.resultGroupBox.Location = new System.Drawing.Point(66, 535);
            this.resultGroupBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.resultGroupBox.Name = "resultGroupBox";
            this.resultGroupBox.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.resultGroupBox.Size = new System.Drawing.Size(969, 222);
            this.resultGroupBox.TabIndex = 7;
            this.resultGroupBox.TabStop = false;
            this.resultGroupBox.Text = "試算結果";
            // 
            // totalAmountValueLabel
            // 
            this.totalAmountValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 17F, System.Drawing.FontStyle.Bold);
            this.totalAmountValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(66)))), ((int)(((byte)(105)))));
            this.totalAmountValueLabel.Location = new System.Drawing.Point(782, 150);
            this.totalAmountValueLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.totalAmountValueLabel.Name = "totalAmountValueLabel";
            this.totalAmountValueLabel.Size = new System.Drawing.Size(154, 42);
            this.totalAmountValueLabel.TabIndex = 5;
            this.totalAmountValueLabel.Text = "元";
            this.totalAmountValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bindingFeeValueLabel
            // 
            this.bindingFeeValueLabel.AutoSize = true;
            this.bindingFeeValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.bindingFeeValueLabel.Location = new System.Drawing.Point(854, 98);
            this.bindingFeeValueLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bindingFeeValueLabel.Name = "bindingFeeValueLabel";
            this.bindingFeeValueLabel.Size = new System.Drawing.Size(71, 30);
            this.bindingFeeValueLabel.TabIndex = 4;
            this.bindingFeeValueLabel.Text = "10 元";
            // 
            // unitPriceValueLabel
            // 
            this.unitPriceValueLabel.AutoSize = true;
            this.unitPriceValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.unitPriceValueLabel.Location = new System.Drawing.Point(854, 48);
            this.unitPriceValueLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.unitPriceValueLabel.Name = "unitPriceValueLabel";
            this.unitPriceValueLabel.Size = new System.Drawing.Size(57, 30);
            this.unitPriceValueLabel.TabIndex = 3;
            this.unitPriceValueLabel.Text = "1 元";
            // 
            // totalAmountLabel
            // 
            this.totalAmountLabel.AutoSize = true;
            this.totalAmountLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F, System.Drawing.FontStyle.Bold);
            this.totalAmountLabel.Location = new System.Drawing.Point(35, 156);
            this.totalAmountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.totalAmountLabel.Name = "totalAmountLabel";
            this.totalAmountLabel.Size = new System.Drawing.Size(127, 36);
            this.totalAmountLabel.TabIndex = 2;
            this.totalAmountLabel.Text = "應付金額";
            // 
            // bindingFeeLabel
            // 
            this.bindingFeeLabel.AutoSize = true;
            this.bindingFeeLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.bindingFeeLabel.Location = new System.Drawing.Point(35, 98);
            this.bindingFeeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bindingFeeLabel.Name = "bindingFeeLabel";
            this.bindingFeeLabel.Size = new System.Drawing.Size(85, 30);
            this.bindingFeeLabel.TabIndex = 1;
            this.bindingFeeLabel.Text = "裝訂費";
            // 
            // unitPriceLabel
            // 
            this.unitPriceLabel.AutoSize = true;
            this.unitPriceLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.unitPriceLabel.Location = new System.Drawing.Point(35, 48);
            this.unitPriceLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.unitPriceLabel.Name = "unitPriceLabel";
            this.unitPriceLabel.Size = new System.Drawing.Size(109, 30);
            this.unitPriceLabel.TabIndex = 0;
            this.unitPriceLabel.Text = "每張單價";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1089, 804);
            this.Controls.Add(this.resultGroupBox);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.bindingCheckBox);
            this.Controls.Add(this.printTypeGroupBox);
            this.Controls.Add(this.pageCountTextBox);
            this.Controls.Add(this.pageCountLabel);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "校園影印店";
            this.printTypeGroupBox.ResumeLayout(false);
            this.printTypeGroupBox.PerformLayout();
            this.resultGroupBox.ResumeLayout(false);
            this.resultGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label pageCountLabel;
        private System.Windows.Forms.TextBox pageCountTextBox;
        private System.Windows.Forms.GroupBox printTypeGroupBox;
        private System.Windows.Forms.RadioButton colorRadioButton;
        private System.Windows.Forms.RadioButton blackWhiteRadioButton;
        private System.Windows.Forms.CheckBox bindingCheckBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.GroupBox resultGroupBox;
        private System.Windows.Forms.Label totalAmountValueLabel;
        private System.Windows.Forms.Label bindingFeeValueLabel;
        private System.Windows.Forms.Label unitPriceValueLabel;
        private System.Windows.Forms.Label totalAmountLabel;
        private System.Windows.Forms.Label bindingFeeLabel;
        private System.Windows.Forms.Label unitPriceLabel;
    }
}

