        namespace PassByRefdemo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label originalValueTitleLabel;
        private TextBox originalValueTextBox;
        private Label editingValueTitleLabel;
        private Label editingValueLabel;
        private Label modifiedValueTitleLabel;
        private Label modifiedValueLabel;
        private Label valueContentTitleLabel;
        private Label valueContentLabel;
        private Button startButton;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            originalValueTitleLabel = new Label();
            originalValueTextBox = new TextBox();
            editingValueTitleLabel = new Label();
            editingValueLabel = new Label();
            modifiedValueTitleLabel = new Label();
            modifiedValueLabel = new Label();
            valueContentTitleLabel = new Label();
            valueContentLabel = new Label();
            startButton = new Button();
            SuspendLayout();
            // 
            // originalValueTitleLabel
            // 
            originalValueTitleLabel.AutoSize = true;
            originalValueTitleLabel.Location = new Point(40, 40);
            originalValueTitleLabel.Name = "originalValueTitleLabel";
            originalValueTitleLabel.Size = new Size(92, 19);
            originalValueTitleLabel.TabIndex = 0;
            originalValueTitleLabel.Text = "原本的值：";
            // 
            // originalValueTextBox
            // 
            originalValueTextBox.Location = new Point(180, 36);
            originalValueTextBox.Name = "originalValueTextBox";
            originalValueTextBox.Size = new Size(300, 27);
            originalValueTextBox.TabIndex = 1;
            // 
            // editingValueTitleLabel
            // 
            editingValueTitleLabel.AutoSize = true;
            editingValueTitleLabel.Location = new Point(40, 90);
            editingValueTitleLabel.Name = "editingValueTitleLabel";
            editingValueTitleLabel.Size = new Size(107, 19);
            editingValueTitleLabel.TabIndex = 2;
            editingValueTitleLabel.Text = "修改中的值：";
            // 
            // editingValueLabel
            // 
            editingValueLabel.BorderStyle = BorderStyle.FixedSingle;
            editingValueLabel.Location = new Point(180, 86);
            editingValueLabel.Name = "editingValueLabel";
            editingValueLabel.Size = new Size(300, 27);
            editingValueLabel.TabIndex = 3;
            // 
            // modifiedValueTitleLabel
            // 
            modifiedValueTitleLabel.AutoSize = true;
            modifiedValueTitleLabel.Location = new Point(40, 140);
            modifiedValueTitleLabel.Name = "modifiedValueTitleLabel";
            modifiedValueTitleLabel.Size = new Size(122, 19);
            modifiedValueTitleLabel.TabIndex = 4;
            modifiedValueTitleLabel.Text = "修改過後的值：";
            // 
            // modifiedValueLabel
            // 
            modifiedValueLabel.BorderStyle = BorderStyle.FixedSingle;
            modifiedValueLabel.Location = new Point(180, 136);
            modifiedValueLabel.Name = "modifiedValueLabel";
            modifiedValueLabel.Size = new Size(300, 27);
            modifiedValueLabel.TabIndex = 5;
            // 
            // valueContentTitleLabel
            // 
            valueContentTitleLabel.AutoSize = true;
            valueContentTitleLabel.Location = new Point(40, 190);
            valueContentTitleLabel.Name = "valueContentTitleLabel";
            valueContentTitleLabel.Size = new Size(92, 19);
            valueContentTitleLabel.TabIndex = 6;
            valueContentTitleLabel.Text = "值的內容：";
            // 
            // valueContentLabel
            // 
            valueContentLabel.BorderStyle = BorderStyle.FixedSingle;
            valueContentLabel.Location = new Point(180, 186);
            valueContentLabel.Name = "valueContentLabel";
            valueContentLabel.Size = new Size(300, 27);
            valueContentLabel.TabIndex = 7;
            // 
            // startButton
            // 
            startButton.Location = new Point(180, 240);
            startButton.Name = "startButton";
            startButton.Size = new Size(100, 35);
            startButton.TabIndex = 8;
            startButton.Text = "開始";
            startButton.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 340);
            Controls.Add(startButton);
            Controls.Add(valueContentLabel);
            Controls.Add(valueContentTitleLabel);
            Controls.Add(modifiedValueLabel);
            Controls.Add(modifiedValueTitleLabel);
            Controls.Add(editingValueLabel);
            Controls.Add(editingValueTitleLabel);
            Controls.Add(originalValueTextBox);
            Controls.Add(originalValueTitleLabel);
            Name = "Form1";
            Text = "值修改器";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
