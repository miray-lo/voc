using System.Windows.Forms;

namespace WordCards
{
    public partial class frmEditWord : Form
    {
        public WordItem Word { get; set; } = null;

        /// <summary>
        /// 修改建構子，可以傳入 WordItem 變數
        /// </summary>
        public frmEditWord(WordItem word)
        {
            InitializeComponent();
            this.Word = word;
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtSoundPath.Text = word.SoundPath;
            txtExplain.Text = word.Explain;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            // 儲存單字
            Word.Word = txtWord.Text;
            Word.Phonogram = txtPhonogram.Text;
            Word.SoundPath = txtSoundPath.Text;
            Word.Explain = txtExplain.Text;
        }
    }
}
