using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace WordCards
{
    public partial class frmWordCards : Form
    {
        WordCollection _WordList = new WordCollection();
        string strWordFile = "WordCards.txt";
        bool isPlay = false;

        [DllImport("winmm.dll")]
        private static extern int mciSendString(string command, string buffer, int bufferSize, IntPtr hwndCallback);

        public frmWordCards()
        {
            InitializeComponent();
        }

        private void ShowWord(WordItem word)
        {
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtExplain.Text = word.Explain;
        }

        private void UpdateWordList()
        {
            lstWordList.BeginUpdate();
            lstWordList.Items.Clear();
            foreach (WordItem item in _WordList)
                lstWordList.Items.Add(item);
            lstWordList.EndUpdate();
        }

        public void PlayWord(WordItem word)
        {
            if (string.IsNullOrEmpty(word.SoundPath)) return;
            if (File.Exists(word.SoundPath))
            {
                try
                {
                    string fullPath = Path.GetFullPath(word.SoundPath);
                    mciSendString("close mp3", null, 0, IntPtr.Zero);
                    mciSendString($"open \"{fullPath}\" type mpegvideo alias mp3", null, 0, IntPtr.Zero);
                    mciSendString("play mp3", null, 0, IntPtr.Zero);
                }
                catch { }
            }
            else
                tsslMessage.Text = $"找無 {word.SoundPath} 音效檔";
        }

        private void PlaySelectedWord()
        {
            if (lstWordList.SelectedItem != null)
            {
                int idx = lstWordList.SelectedIndex;
                ShowWord(_WordList[idx]);
                PlayWord(_WordList[idx]);
            }
        }

        private void NextWordList()
        {
            lstWordList.Focus();
            if (lstWordList.SelectedIndex + 1 >= lstWordList.Items.Count)
                lstWordList.SelectedIndex = 0;
            else
                lstWordList.SelectedIndex++;

            int lstRows = lstWordList.Height / lstWordList.GetItemHeight(0);
            if (lstWordList.SelectedIndex >= lstRows / 2)
                lstWordList.TopIndex = lstWordList.SelectedIndex - lstRows / 2;
        }

        private void frmWordCards_Load(object sender, EventArgs e)
        {
            // 載入 Logo 圖片
            string logoPath = "WordCards_Logo.png";
            if (File.Exists(logoPath))
                picLogo.Image = System.Drawing.Image.FromFile(logoPath);

            if (!File.Exists(strWordFile))
            {
                MessageBox.Show($"找不到單字檔\n{strWordFile}", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // 自動偵測編碼 (UTF-16 LE 或 UTF-8)
            string[] lines;
            byte[] bytes = File.ReadAllBytes(strWordFile);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                lines = File.ReadAllLines(strWordFile, Encoding.Unicode);
            else
                lines = File.ReadAllLines(strWordFile, Encoding.UTF8);

            _WordList.LoadFromStringArray(lines);

            if (_WordList.Count > 0)
            {
                UpdateWordList();
                lstWordList.SelectedIndex = 0;
                ShowWord(_WordList[0]);
                tsslMessage.Text = $"單字數量：{_WordList.Count}";
            }
        }

        private void lstWordList_Click(object sender, EventArgs e)
        {
            if (isPlay == true)
                btnAutoPlay.PerformClick();
            if (lstWordList.SelectedItem != null)
                if (lstWordList.SelectedItem.ToString().Length != 0)
                    PlaySelectedWord();
        }

        private void lstWordList_DoubleClick(object sender, EventArgs e)
        {
            lstWordList.Focus();
            int idx = lstWordList.SelectedIndex;
            if (idx < 0) return;

            frmEditWord edit = new frmEditWord(_WordList[idx]);
            DialogResult result = edit.ShowDialog(this);

            if (result == DialogResult.Yes)
            {
                lstWordList.Items[idx] = _WordList[idx];
                PlaySelectedWord();
                _WordList.SaveToFile(strWordFile);
            }
        }

        private void btnAutoPlay_Click(object sender, EventArgs e)
        {
            lstWordList.Focus();
            if (isPlay == false)
            {
                btnAutoPlay.Text = "Stop";
                isPlay = true;
                PlaySelectedWord();
                timPlayer.Start();
            }
            else
            {
                btnAutoPlay.Text = "Play";
                isPlay = false;
                timPlayer.Stop();
            }
        }

        private void timPlayer_Tick(object sender, EventArgs e)
        {
            NextWordList();
            PlaySelectedWord();
        }

        private void frmWordCards_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isPlay == true) return;
            switch (e.KeyChar)
            {
                case (char)Keys.Return:
                    NextWordList();
                    PlaySelectedWord();
                    e.Handled = true;
                    break;
                case (char)Keys.Space:
                    if (lstWordList.SelectedIndex >= 0)
                        PlaySelectedWord();
                    e.Handled = true;
                    break;
            }
        }
    }
}
