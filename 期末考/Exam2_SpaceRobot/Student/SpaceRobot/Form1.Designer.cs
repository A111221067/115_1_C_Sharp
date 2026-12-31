using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceRobot
{
    partial class Form1
    {
        private Label titleLabel;
        private Label energyCaptionLabel;
        private Label energyLabel;
        private Label crystalsCaptionLabel;
        private Label crystalsLabel;
        private Label scannerLabel;
        private Label goalLabel;
        private PictureBox readyPictureBox;
        private PictureBox safePictureBox;
        private PictureBox challengePictureBox;
        private Button safeButton;
        private Button challengeButton;

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            titleLabel = new Label();
            energyCaptionLabel = new Label();
            energyLabel = new Label();
            crystalsCaptionLabel = new Label();
            crystalsLabel = new Label();
            scannerLabel = new Label();
            goalLabel = new Label();
            readyPictureBox = new PictureBox();
            safePictureBox = new PictureBox();
            challengePictureBox = new PictureBox();
            safeButton = new Button();
            challengeButton = new Button();
            restartButton = new Button();
            messageLabel = new Label();
            ((ISupportInitialize)readyPictureBox).BeginInit();
            ((ISupportInitialize)safePictureBox).BeginInit();
            ((ISupportInitialize)challengePictureBox).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(244, 248, 251);
            titleLabel.Location = new Point(24, 15);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(592, 46);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "太空機器人闖關";
            // 
            // energyCaptionLabel
            // 
            energyCaptionLabel.ForeColor = Color.FromArgb(203, 220, 232);
            energyCaptionLabel.Location = new Point(24, 77);
            energyCaptionLabel.Name = "energyCaptionLabel";
            energyCaptionLabel.Size = new Size(61, 32);
            energyCaptionLabel.TabIndex = 1;
            energyCaptionLabel.Text = "能量";
            energyCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // energyLabel
            // 
            energyLabel.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            energyLabel.ForeColor = Color.FromArgb(255, 211, 151);
            energyLabel.Location = new Point(82, 74);
            energyLabel.Name = "energyLabel";
            energyLabel.Size = new Size(69, 36);
            energyLabel.TabIndex = 2;
            energyLabel.Text = "12";
            energyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // crystalsCaptionLabel
            // 
            crystalsCaptionLabel.ForeColor = Color.FromArgb(203, 220, 232);
            crystalsCaptionLabel.Location = new Point(174, 77);
            crystalsCaptionLabel.Name = "crystalsCaptionLabel";
            crystalsCaptionLabel.Size = new Size(61, 32);
            crystalsCaptionLabel.TabIndex = 3;
            crystalsCaptionLabel.Text = "水晶";
            crystalsCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // crystalsLabel
            // 
            crystalsLabel.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            crystalsLabel.ForeColor = Color.FromArgb(143, 234, 211);
            crystalsLabel.Location = new Point(232, 74);
            crystalsLabel.Name = "crystalsLabel";
            crystalsLabel.Size = new Size(69, 36);
            crystalsLabel.TabIndex = 4;
            crystalsLabel.Text = "0";
            crystalsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // scannerLabel
            // 
            scannerLabel.ForeColor = Color.FromArgb(203, 220, 232);
            scannerLabel.Location = new Point(307, 77);
            scannerLabel.Name = "scannerLabel";
            scannerLabel.Size = new Size(156, 32);
            scannerLabel.TabIndex = 5;
            scannerLabel.Text = "掃描器：未充能";
            scannerLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // goalLabel
            // 
            goalLabel.ForeColor = Color.FromArgb(203, 220, 232);
            goalLabel.Location = new Point(454, 77);
            goalLabel.Name = "goalLabel";
            goalLabel.Size = new Size(162, 32);
            goalLabel.TabIndex = 6;
            goalLabel.Text = "過關目標 44 顆";
            goalLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // readyPictureBox
            // 
            readyPictureBox.AccessibleName = "機器人待機";
            readyPictureBox.BackColor = Color.FromArgb(16, 31, 45);
            readyPictureBox.Image = (Image)resources.GetObject("readyPictureBox.Image");
            readyPictureBox.Location = new Point(24, 120);
            readyPictureBox.Name = "readyPictureBox";
            readyPictureBox.Size = new Size(592, 350);
            readyPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            readyPictureBox.TabIndex = 7;
            readyPictureBox.TabStop = false;
            // 
            // safePictureBox
            // 
            safePictureBox.AccessibleName = "安全路線";
            safePictureBox.BackColor = Color.FromArgb(16, 31, 45);
            safePictureBox.Image = (Image)resources.GetObject("safePictureBox.Image");
            safePictureBox.Location = new Point(24, 120);
            safePictureBox.Name = "safePictureBox";
            safePictureBox.Size = new Size(592, 350);
            safePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            safePictureBox.TabIndex = 8;
            safePictureBox.TabStop = false;
            safePictureBox.Visible = false;
            // 
            // challengePictureBox
            // 
            challengePictureBox.AccessibleName = "挑戰路線";
            challengePictureBox.BackColor = Color.FromArgb(16, 31, 45);
            challengePictureBox.Image = (Image)resources.GetObject("challengePictureBox.Image");
            challengePictureBox.Location = new Point(24, 120);
            challengePictureBox.Name = "challengePictureBox";
            challengePictureBox.Size = new Size(592, 350);
            challengePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            challengePictureBox.TabIndex = 9;
            challengePictureBox.TabStop = false;
            challengePictureBox.Visible = false;
            // 
            // safeButton
            // 
            safeButton.BackColor = Color.FromArgb(123, 214, 191);
            safeButton.FlatAppearance.BorderSize = 0;
            safeButton.FlatStyle = FlatStyle.Flat;
            safeButton.ForeColor = Color.FromArgb(17, 39, 43);
            safeButton.Location = new Point(24, 529);
            safeButton.Name = "safeButton";
            safeButton.Size = new Size(184, 38);
            safeButton.TabIndex = 0;
            safeButton.Text = "安全路線（−2 能量）";
            safeButton.UseVisualStyleBackColor = false;
            safeButton.Click += safeButton_Click;
            // 
            // challengeButton
            // 
            challengeButton.BackColor = Color.FromArgb(255, 195, 125);
            challengeButton.FlatAppearance.BorderSize = 0;
            challengeButton.FlatStyle = FlatStyle.Flat;
            challengeButton.ForeColor = Color.FromArgb(63, 36, 20);
            challengeButton.Location = new Point(220, 529);
            challengeButton.Name = "challengeButton";
            challengeButton.Size = new Size(184, 38);
            challengeButton.TabIndex = 1;
            challengeButton.Text = "挑戰路線（−3／−4）";
            challengeButton.UseVisualStyleBackColor = false;
            challengeButton.Click += challengeButton_Click;
            // 
            // restartButton
            // 
            restartButton.BackColor = Color.Black;
            restartButton.ForeColor = Color.Transparent;
            restartButton.Location = new Point(441, 529);
            restartButton.Name = "restartButton";
            restartButton.Size = new Size(125, 38);
            restartButton.TabIndex = 10;
            restartButton.Text = "重新開始";
            restartButton.UseVisualStyleBackColor = false;
            restartButton.Click += restartButton_Click;
            // 
            // messageLabel
            // 
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(64, 483);
            messageLabel.Name = "messageLabel";
            messageLabel.Size = new Size(188, 28);
            messageLabel.TabIndex = 11;
            messageLabel.Text = "請選擇一條路線。";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(22, 38, 54);
            ClientSize = new Size(640, 592);
            Controls.Add(messageLabel);
            Controls.Add(restartButton);
            Controls.Add(titleLabel);
            Controls.Add(energyCaptionLabel);
            Controls.Add(energyLabel);
            Controls.Add(crystalsCaptionLabel);
            Controls.Add(crystalsLabel);
            Controls.Add(scannerLabel);
            Controls.Add(goalLabel);
            Controls.Add(readyPictureBox);
            Controls.Add(safePictureBox);
            Controls.Add(challengePictureBox);
            Controls.Add(safeButton);
            Controls.Add(challengeButton);
            Font = new Font("Microsoft JhengHei UI", 11F);
            ForeColor = Color.FromArgb(244, 248, 251);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "太空機器人闖關";
            ((ISupportInitialize)readyPictureBox).EndInit();
            ((ISupportInitialize)safePictureBox).EndInit();
            ((ISupportInitialize)challengePictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Button restartButton;
        private Label messageLabel;
    }
}
