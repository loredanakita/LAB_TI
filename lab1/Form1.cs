namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReadFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    string fileContent = System.IO.File.ReadAllText(filePath);
                    text1.Text = fileContent;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEncode_Click(object sender, EventArgs e)
        {
            string text = text1.Text;
            string input = keyText.Text;

            if (RailFence.CheckCorrect(text) && RailFence.CheckCorrectKey(input))
            {
                string digitsOnly = new string(input.Where(char.IsDigit).ToArray());
                int key = int.Parse(digitsOnly);
                RailFence railFence = new RailFence(text, key);

                text2.Text = railFence.GetEncoded();
            }
            else
                text2.Text = "";
        }

        private void btnDecode_Click(object sender, EventArgs e)
        {
            string text = text1.Text;
            string input = keyText.Text;
            if (RailFence.CheckCorrect(text) && RailFence.CheckCorrectKey(input))
            {
                string digitsOnly = new string(input.Where(char.IsDigit).ToArray());
                int key = int.Parse(digitsOnly);
                RailFence railFence = new RailFence(text, key);

                text2.Text = railFence.GetDecoded();
            }
            else
                text2.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            keyText.Text = "";
            text1.Text = "";
            text2.Text = "";
        }

        private void btnSaveFile_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = saveFileDialog.FileName;

                try
                {
                    File.WriteAllText(fileName, text2.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReadFileVic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    string fileContent = System.IO.File.ReadAllText(filePath);
                    text1_2.Text = fileContent;
                }
            }
        }

        private void btnEncodeVic_Click(object sender, EventArgs e)
        {
            string text = text1_2.Text;
            string key = key_2.Text;
            if (Vigenere.CheckCorrect(text) && Vigenere.CheckCorrect(key))
            {
                Vigenere vigenere = new Vigenere(text, key);
                text2_2.Text = vigenere.Encode();
            }
            else
            {
                text2_2.Text = "";
            }
        }

        private void btnClearVic_Click(object sender, EventArgs e)
        {
            key_2.Text = "";
            text1_2.Text = "";
            text2_2.Text = "";
        }

        private void btnDecodeVic_Click(object sender, EventArgs e)
        {
            string text = text1_2.Text;
            string key = key_2.Text;
            if (Vigenere.CheckCorrect(text) && Vigenere.CheckCorrect(key))
            {
                Vigenere vigenere = new Vigenere(text, key);
                text2_2.Text = vigenere.Decode();
            }
            else
            {
                text2_2.Text = "";
            }
        }

        private void btnSaveFileVic_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = saveFileDialog.FileName;

                try
                {
                    File.WriteAllText(fileName, text2_2.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
