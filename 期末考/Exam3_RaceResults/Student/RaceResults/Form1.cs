using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        // 使用一維陣列依原順序儲存有效成績，容量固定為 30 筆。
        private int[] results = new int[30];

        // count 記錄目前實際存入陣列的有效成績筆數。
        private int count;

        // invalidCount 記錄讀取過程中無效資料的筆數。
        private int invalidCount;

        // 以下欄位儲存統計結果，供畫面及報表使用。
        private int fastest;
        private int slowest;
        private double average;
        private int qualifiedCount;

        // 記錄陣列存滿後，檔案是否仍有尚未讀取的資料。
        private bool hasUnreadData;

        public Form1()
        {
            InitializeComponent();
        }

            private void openButton_Click(object sender, EventArgs e)
        {
            // 顯示開啟檔案視窗，只有按下「確定」才會讀取檔案。
            // 使用者取消時直接結束，保留原本的成績與畫面。
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            // 匯入新檔案前，先清除前一次匯入的畫面。
            ResetDisplay();

            // 將新檔案的資料重新初始化，避免沿用前一次的結果。
            count = 0;
            invalidCount = 0;
            fastest = 0;
            slowest = 0;
            average = 0;
            qualifiedCount = 0;
            hasUnreadData = false;

            StreamReader reader = null;

            try
            {
                // File.OpenText 取得 StreamReader，準備逐行讀取文字檔。
                reader = File.OpenText(openFileDialog.FileName);

                // 尚未到檔案結尾，而且陣列尚未存滿時，持續讀取資料。
                while (!reader.EndOfStream && count < results.Length)
                {
                    // ReadLine 每次讀取一行文字。
                    string line = reader.ReadLine();

                    // 確認內容是整數，且秒數必須介於 600 到 7200。
                    if (int.TryParse(line, out int seconds) &&
                        seconds >= 600 &&
                        seconds <= 7200)
                    {
                        // 有效成績依原始順序存入陣列。
                        results[count] = seconds;

                        // 成功存入一筆後，有效筆數加一。
                        count++;
                    }
                    else
                    {
                        // 空白、非整數或超出範圍的資料都算無效。
                        invalidCount++;
                    }
                }

                // 陣列存滿且檔案尚未讀完，代表仍有未讀資料。
                if (count == results.Length && !reader.EndOfStream)
                {
                    hasUnreadData = true;
                }

                // 完成讀取後關閉檔案。
                reader.Close();

                // 根據讀取結果計算統計資料並更新畫面。
                UpdateDisplay();
            }
            catch (Exception)
            {
                // 發生讀取錯誤時，先關閉可能仍開啟的檔案。
                CloseAfterError(reader);

                // 讀取失敗後清空畫面並停用儲存按鈕。
                ResetDisplay();

                MessageBox.Show(
                    "讀取檔案時發生錯誤。",
                    "讀取錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // 顯示儲存檔案視窗，只有按下「確定」才會建立報表。
            // 使用者取消時不建立檔案，也不改變目前畫面。
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter writer = null;

            try
            {
                // File.CreateText 建立文字檔，準備逐行寫入報表。
                writer = File.CreateText(saveFileDialog.FileName);

                // 先寫入統計摘要。
                writer.WriteLine("校園路跑成績報表");
                writer.WriteLine("有效筆數：" + count);
                writer.WriteLine("無效筆數：" + invalidCount);
                writer.WriteLine("尚有未讀資料：" + (hasUnreadData ? "是" : "否"));
                writer.WriteLine("最快完賽秒數：" + fastest);
                writer.WriteLine("最慢完賽秒數：" + slowest);
                writer.WriteLine("平均完賽秒數：" + average.ToString("F2"));
                writer.WriteLine("30 分鐘內完賽人數：" + qualifiedCount);
                writer.WriteLine();

                // 寫入成績明細的欄位名稱。
                writer.WriteLine("序號,完賽秒數,達標狀態");

                // 只寫出 count 範圍內的有效資料。
                for (int i = 0; i < count; i++)
                {
                    string status;

                    // 1800 秒包含在達標範圍內。
                    if (results[i] <= 1800)
                    {
                        status = "達標";
                    }
                    else
                    {
                        status = "未達標";
                    }

                    // 使用 WriteLine 將每筆成績寫成一行。
                    writer.WriteLine(
                        (i + 1) + "," + results[i] + "," + status);
                }

                // 完成報表寫入後關閉檔案。
                writer.Close();

                statusLabel.Text = "報表儲存完成。";
            }
            catch (Exception)
            {
                // 發生寫入錯誤時，關閉可能仍開啟的檔案。
                CloseAfterError(writer);

                MessageBox.Show(
                    "寫入報表時發生錯誤。",
                    "儲存錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateDisplay()
        {
            // 匯入新檔案後，先清除清單中的舊成績。
            resultsListBox.Items.Clear();

            // 沒有有效成績時，不進行最快、最慢及平均值計算。
            if (count == 0)
            {
                validCountLabel.Text = "0";
                invalidCountLabel.Text = invalidCount.ToString();
                fastestLabel.Text = "—";
                slowestLabel.Text = "—";
                averageLabel.Text = "—";
                qualifiedLabel.Text = "—";
                statusLabel.Text = "沒有有效的完賽成績。";

                // 沒有有效成績時不可儲存報表。
                SetExportAvailable(false);
                return;
            }

            // total 用來累加所有有效成績。
            int total = 0;

            // 先以第一筆有效成績作為最快與最慢的初始值。
            fastest = results[0];
            slowest = results[0];

            // 每次重新統計時，達標人數從零開始計算。
            qualifiedCount = 0;

            // 逐筆處理陣列中的有效成績。
            for (int i = 0; i < count; i++)
            {
                // 依原本順序顯示在 ListBox。
                resultsListBox.Items.Add(
                    (i + 1) + ". " + results[i] + " 秒");

                // 累加所有有效成績。
                total += results[i];

                // 找出最小秒數，也就是最快成績。
                if (results[i] < fastest)
                {
                    fastest = results[i];
                }

                // 找出最大秒數，也就是最慢成績。
                if (results[i] > slowest)
                {
                    slowest = results[i];
                }

                // 1800 秒以內完成，包含 1800 秒，算作達標。
                if (results[i] <= 1800)
                {
                    qualifiedCount++;
                }
            }

            // 轉成 double 後再除以 count，確保使用浮點除法。
            average = (double)total / count;

            // 將統計結果顯示在表單上。
            validCountLabel.Text = count.ToString();
            invalidCountLabel.Text = invalidCount.ToString();
            fastestLabel.Text = fastest.ToString();
            slowestLabel.Text = slowest.ToString();

            // F2 表示平均秒數固定顯示小數點後兩位。
            averageLabel.Text = average.ToString("F2");
            qualifiedLabel.Text = qualifiedCount.ToString();

            // 陣列存滿且仍有未讀資料時，顯示提醒訊息。
            if (hasUnreadData)
            {
                statusLabel.Text = "匯入完成，但檔案尚有未讀資料。";
            }
            else
            {
                statusLabel.Text = "匯入完成。";
            }

            // 有效筆數大於零時，啟用儲存報表按鈕。
            SetExportAvailable(true);
        }

        // 讀取新檔案前清除舊畫面，並將統計欄位恢復為預設狀態。
        private void ResetDisplay()
        {
            resultsListBox.Items.Clear();
            validCountLabel.Text = "—";
            invalidCountLabel.Text = "—";
            fastestLabel.Text = "—";
            slowestLabel.Text = "—";
            averageLabel.Text = "—";
            qualifiedLabel.Text = "—";
            statusLabel.Text = "";

            // 重設畫面時停用儲存報表按鈕。
            SetExportAvailable(false);
        }

        // 根據是否有有效資料，切換儲存報表按鈕的可用狀態。
        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

        // 讀寫發生錯誤時，釋放仍開啟的檔案資源。
        private void CloseAfterError(IDisposable file)
        {
            if (file != null)
            {
                try
                {
                    file.Dispose();
                }
                catch (Exception)
                {
                    // 保留原本的讀寫錯誤訊息。
                }
            }
        }
    }
}
