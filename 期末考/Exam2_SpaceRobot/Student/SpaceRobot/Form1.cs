using System;
using System.Windows.Forms;

namespace SpaceRobot
{
    public partial class Form1 : Form
    {
        // 記錄目前剩餘的能量，遊戲開始時為 12 點。
        private int energy = 12;

        // 記錄目前取得的水晶數量，遊戲開始時為 0 顆。
        private int crystals = 0;

        // 記錄掃描器是否已充能。
        // true 表示已充能，false 表示未充能。
        private bool scannerCharged = false;

        // 用來產生挑戰路線所需的六面骰點數。
        private Random random = new Random();

        public Form1()
        {
            // 建立設計工具中的所有控制項。
            InitializeComponent();
            restartButton.Click += restartButton_Click;

            // 將目前的遊戲資料顯示在畫面上。
            UpdateStatus();
        }

        private void safeButton_Click(object sender, EventArgs e)
        {
            // 使用路線代號 1 代表安全路線。
            PlayTurn(1);
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            // 使用路線代號 2 代表挑戰路線。
            PlayTurn(2);
        }

        private void PlayTurn(int route)
        {
            // 根據選擇的路線及掃描器狀態，決定本回合需要的能量。
            int cost;

            if (route == 1)
            {
                // 安全路線固定消耗 2 點能量。
                cost = 2;
            }
            else
            {
                // 挑戰路線在已充能時消耗 3 點，未充能時消耗 4 點。
                cost = scannerCharged ? 3 : 4;
            }

            // 能量不足時，不執行回合，也不擲骰。
            if (energy < cost)
            {
                messageLabel.Text = "能量不足，無法執行這條路線。";
                return;
            }

            // 記錄回合開始前的掃描器狀態。
            // 挑戰路線的基礎水晶必須使用回合開始時的狀態判斷。
            bool wasCharged = scannerCharged;

            // 安全路線不需要擲骰，因此初始值設為 0。
            int roll = 0;

            if (route == 2)
            {
                // random.Next(1, 7) 會產生 1 到 6 的亂數，
                // 用來模擬六面骰。
                roll = random.Next(1, 7);
            }

            // 根據路線、回合開始時的充能狀態及骰子點數計算獎勵。
            int reward = GetReward(route, wasCharged, roll);

            // 扣除本回合能量，並增加本回合取得的水晶。
            ApplyTurn(cost, reward, ref energy, ref crystals);

            if (route == 1)
            {
                // 成功完成安全路線後，掃描器會變成已充能。
                scannerCharged = true;

                // 顯示安全路線圖片，隱藏其他圖片。
                readyPictureBox.Visible = false;
                safePictureBox.Visible = true;
                challengePictureBox.Visible = false;

                // 顯示安全路線的結果。
                messageLabel.Text = $"安全路線完成，獲得 {reward} 顆水晶。";
            }
            else
            {
                // 挑戰路線完成後，掃描器會變成未充能。
                scannerCharged = false;

                // 顯示挑戰路線圖片，隱藏其他圖片。
                readyPictureBox.Visible = false;
                safePictureBox.Visible = false;
                challengePictureBox.Visible = true;

                // 顯示骰子點數及本回合獲得的水晶數量。
                messageLabel.Text =
                    $"挑戰路線完成，骰出 {roll} 點，本回合獲得 {reward} 顆水晶。";
            }

            // 更新畫面上的能量、水晶及掃描器狀態。
            UpdateStatus();

            // 優先判斷是否已達到過關所需的 44 顆水晶。
            if (crystals >= 44)
            {
                messageLabel.Text += " 達成 44 顆水晶，恭喜過關！";

                // 遊戲結束後，停用兩個路線按鈕。
                SetRouteButtonsEnabled(false);
            }
            // 未達到目標且能量低於 2 時，兩條路線都無法再執行。
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足，無法再走任何路線，挑戰失敗。";

                // 遊戲失敗後，停用兩個路線按鈕。
                SetRouteButtonsEnabled(false);
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            // 安全路線固定取得 4 顆水晶，不需要參考骰子點數。
            if (route == 1)
            {
                return 4;
            }

            // 挑戰路線的基礎水晶取決於回合開始時的掃描器狀態。
            int baseReward = wasCharged ? 18 : 9;

            // 骰子點數為 1 或 2，基礎水晶減少 3 顆。
            if (roll <= 2)
            {
                return baseReward - 3;
            }

            // 骰子點數為 3 到 5，維持基礎水晶。
            if (roll <= 5)
            {
                return baseReward;
            }

            // 骰子點數為 6，基礎水晶增加 4 顆。
            return baseReward + 4;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            // 使用 ref 讓方法可以直接修改外部傳入的能量變數。
            energy -= cost;

            // 使用 ref 讓方法可以直接修改外部傳入的水晶變數。
            crystals += reward;
        }

        // 將目前的遊戲資料同步顯示到表單控制項。
        private void UpdateStatus()
        {
            // 顯示目前剩餘能量及水晶數量。
            energyLabel.Text = energy.ToString();
            crystalsLabel.Text = crystals.ToString();

            // 根據布林值顯示掃描器目前的狀態。
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        // 控制安全路線及挑戰路線按鈕是否可以使用。
        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
            }

        // 重新開始按鈕的事件處理方法。
        // 目前保留原本內容，不改動程式邏輯。
        private void restartButton_Click(object sender, EventArgs e)
        {
            energy = 12;
            crystals = 0;
            scannerCharged = false;

            readyPictureBox.Visible = true;
            safePictureBox.Visible = false;
            challengePictureBox.Visible = false;

            messageLabel.Text = "請選擇一條路線。";

            SetRouteButtonsEnabled(true);
            UpdateStatus();
        }

    }
}
