using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Test_Average
{
    public partial class Form1 : Form
    {
        private int[] testScores = new int[0];

        public Form1()
        {
            InitializeComponent();
        }

        // The Average method accepts an int array argument
        // and returns the Average of the values in the array.
        private double Average(int[] scores)
        {
            if (scores == null || scores.Length == 0)
            {
                return 0;
            }

            return scores.Average();
        }

        // The Highest method accepts an int array argument
        // and returns the highest value in that array.
        private int Highest(int[] scores)
        {
            if (scores == null || scores.Length == 0)
            {
                return 0;
            }

            return scores.Max();
        }

        // The Lowest method accepts an int array argument
        // and returns the lowest value in that array.
        private int Lowest(int[] scores)
        {
            if (scores == null || scores.Length == 0)
            {
                return 0;
            }

            return scores.Min();
        }

        private void getScoresButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "選取測驗成績檔案";
                openFileDialog.Filter = "文字檔案 (*.txt)|*.txt|所有檔案 (*.*)|*.*";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string fileContent = File.ReadAllText(openFileDialog.FileName);
                    string[] scoreTexts = fileContent.Split(
                        new[] { ' ', '\t', '\r', '\n', ',', ';' },
                        StringSplitOptions.RemoveEmptyEntries);
                    List<int> loadedScores = new List<int>();

                    foreach (string scoreText in scoreTexts)
                    {
                        int score;
                        if (!int.TryParse(scoreText, out score) || score < 0 || score > 100)
                        {
                            MessageBox.Show(
                                "成績檔案只能包含 0 到 100 之間的整數。",
                                "檔案格式錯誤",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        loadedScores.Add(score);
                    }

                    if (loadedScores.Count == 0)
                    {
                        MessageBox.Show(
                            "檔案中沒有可用的測驗成績。",
                            "沒有資料",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    testScores = loadedScores.ToArray();
                    testScoresListBox.Items.Clear();
                    foreach (int score in testScores)
                    {
                        testScoresListBox.Items.Add(score);
                    }

                    highScoreLabel.Text = Highest(testScores).ToString();
                    lowScoreLabel.Text = Lowest(testScores).ToString();
                    averageScoreLabel.Text = Average(testScores).ToString("F2");
                }
                catch (IOException ex)
                {
                    MessageBox.Show(
                        "讀取檔案時發生錯誤：\n" + ex.Message,
                        "讀取失敗",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(
                        "沒有權限讀取此檔案：\n" + ex.Message,
                        "讀取失敗",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void testScoresListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (testScoresListBox.SelectedIndex >= 0 &&
                testScoresListBox.SelectedIndex < testScores.Length)
            {
                int selectedScore = testScores[testScoresListBox.SelectedIndex];
                Text = "測驗平均成績 - 已選取：" + selectedScore;
            }
        }

        private void highScoreDescriptionLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
