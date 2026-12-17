namespace PassByValueDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblOriginalValue;
        private TextBox txtOriginalValue;
        private Label lblModifiedValue;
        private Label lblModifiedValueContent;
        private Label lblChangingValue;
        private Label lblChangingValueContent;
        private Button btnStart;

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
            lblOriginalValue = new Label();
            txtOriginalValue = new TextBox();
            lblModifiedValue = new Label();
            lblModifiedValueContent = new Label();
            lblChangingValue = new Label();
            lblChangingValueContent = new Label();
            btnStart = new Button();
            SuspendLayout();
            // 
            // lblOriginalValue
            // 
            lblOriginalValue.AutoSize = true;
            lblOriginalValue.Location = new Point(69, 61);
            lblOriginalValue.Margin = new Padding(4, 0, 4, 0);
            lblOriginalValue.Name = "lblOriginalValue";
            lblOriginalValue.Size = new Size(100, 23);
            lblOriginalValue.TabIndex = 0;
            lblOriginalValue.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            txtOriginalValue.Location = new Point(220, 56);
            txtOriginalValue.Margin = new Padding(4, 4, 4, 4);
            txtOriginalValue.Name = "txtOriginalValue";
            txtOriginalValue.Size = new Size(342, 30);
            txtOriginalValue.TabIndex = 1;
            // 
            // lblModifiedValue
            // 
            lblModifiedValue.AutoSize = true;
            lblModifiedValue.Location = new Point(69, 182);
            lblModifiedValue.Margin = new Padding(4, 0, 4, 0);
            lblModifiedValue.Name = "lblModifiedValue";
            lblModifiedValue.Size = new Size(136, 23);
            lblModifiedValue.TabIndex = 4;
            lblModifiedValue.Text = "修改過後的值：";
            // 
            // lblModifiedValueContent
            // 
            lblModifiedValueContent.BorderStyle = BorderStyle.FixedSingle;
            lblModifiedValueContent.Location = new Point(220, 177);
            lblModifiedValueContent.Margin = new Padding(4, 0, 4, 0);
            lblModifiedValueContent.Name = "lblModifiedValueContent";
            lblModifiedValueContent.Size = new Size(343, 32);
            lblModifiedValueContent.TabIndex = 5;
            // 
            // lblChangingValue
            // 
            lblChangingValue.AutoSize = true;
            lblChangingValue.Location = new Point(69, 121);
            lblChangingValue.Margin = new Padding(4, 0, 4, 0);
            lblChangingValue.Name = "lblChangingValue";
            lblChangingValue.Size = new Size(118, 23);
            lblChangingValue.TabIndex = 2;
            lblChangingValue.Text = "修改中的值：";
            // 
            // lblChangingValueContent
            // 
            lblChangingValueContent.BorderStyle = BorderStyle.FixedSingle;
            lblChangingValueContent.Location = new Point(220, 116);
            lblChangingValueContent.Margin = new Padding(4, 0, 4, 0);
            lblChangingValueContent.Name = "lblChangingValueContent";
            lblChangingValueContent.Size = new Size(343, 32);
            lblChangingValueContent.TabIndex = 3;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(220, 248);
            btnStart.Margin = new Padding(4, 4, 4, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(138, 42);
            btnStart.TabIndex = 6;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 363);
            Controls.Add(btnStart);
            Controls.Add(lblModifiedValueContent);
            Controls.Add(lblModifiedValue);
            Controls.Add(lblChangingValueContent);
            Controls.Add(lblChangingValue);
            Controls.Add(txtOriginalValue);
            Controls.Add(lblOriginalValue);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
