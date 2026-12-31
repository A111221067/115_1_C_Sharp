using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        private int[] results = new int[30];

        private int count;

        private int invalidCount;

        private int fastest;
        private int slowest;
        private double average;
        private int qualifiedCount;

        private bool hasUnreadData;

        public Form1()
        {
            InitializeComponent();
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            ResetDisplay();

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
                reader = File.OpenText(openFileDialog.FileName);

                while (!reader.EndOfStream && count < results.Length)
                {
                    string line = reader.ReadLine();

                    if (int.TryParse(line, out int seconds) &&
                        seconds >= 600 &&
                        seconds <= 7200)
                    {
                        results[count] = seconds;
                        count++;
                    }
                    else
                    {
                        invalidCount++;
                    }
                }

                if (count == results.Length && !reader.EndOfStream)
                {
                    hasUnreadData = true;
                }

                reader.Close();

                UpdateDisplay();
            }
            catch (Exception)
            {
                CloseAfterError(reader);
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
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter writer = null;

            try
            {
                writer = File.CreateText(saveFileDialog.FileName);

                writer.WriteLine("校園路跑成績報表");
                writer.WriteLine("有效筆數：" + count);
                writer.WriteLine("無效筆數：" + invalidCount);
                writer.WriteLine("尚有未讀資料：" + (hasUnreadData ? "是" : "否"));
                writer.WriteLine("最快完賽秒數：" + fastest);
                writer.WriteLine("最慢完賽秒數：" + slowest);
                writer.WriteLine("平均完賽秒數：" + average.ToString("F2"));
                writer.WriteLine("30 分鐘內完賽人數：" + qualifiedCount);
                writer.WriteLine();
                writer.WriteLine("序號,完賽秒數,達標狀態");

                for (int i = 0; i < count; i++)
                {
                    string status;

                    if (results[i] <= 1800)
                    {
                        status = "達標";
                    }
                    else
                    {
                        status = "未達標";
                    }

                    writer.WriteLine(
                        (i + 1) + "," + results[i] + "," + status);
                }

                writer.Close();

                statusLabel.Text = "報表儲存完成。";
            }
            catch (Exception)
            {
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
            resultsListBox.Items.Clear();

            if (count == 0)
            {
                validCountLabel.Text = "0";
                invalidCountLabel.Text = invalidCount.ToString();
                fastestLabel.Text = "—";
                slowestLabel.Text = "—";
                averageLabel.Text = "—";
                qualifiedLabel.Text = "—";
                statusLabel.Text = "沒有有效的完賽成績。";

                SetExportAvailable(false);
                return;
            }

            int total = 0;
            fastest = results[0];
            slowest = results[0];
            qualifiedCount = 0;

            for (int i = 0; i < count; i++)
            {
                resultsListBox.Items.Add(
                    (i + 1) + ". " + results[i] + " 秒");

                total += results[i];

                if (results[i] < fastest)
                {
                    fastest = results[i];
                }

                if (results[i] > slowest)
                {
                    slowest = results[i];
                }

                if (results[i] <= 1800)
                {
                    qualifiedCount++;
                }
            }

            average = (double)total / count;

            validCountLabel.Text = count.ToString();
            invalidCountLabel.Text = invalidCount.ToString();
            fastestLabel.Text = fastest.ToString();
            slowestLabel.Text = slowest.ToString();
            averageLabel.Text = average.ToString("F2");
            qualifiedLabel.Text = qualifiedCount.ToString();

            if (hasUnreadData)
            {
                statusLabel.Text = "匯入完成，但檔案尚有未讀資料。";
            }
            else
            {
                statusLabel.Text = "匯入完成。";
            }

            SetExportAvailable(true);
        }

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

            SetExportAvailable(false);
        }

        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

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
                }
            }
        }
    }
}
