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

namespace Subtitle_Fixer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string file;

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Изберете файла за субтитрите";
            dialog.Filter = "srt files (*.srt)|*.srt|All files (*.*)|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                file = dialog.FileName;

                string[] directory = file.Split('\\');
                foreach (string str in directory)
                 txt_choosed_file.Text += "->" + str.ToString();

                string check = file.ToString().Substring(file.ToString().Length - 4);

                if (check != ".srt")
                {
                    MessageBox.Show("Има шанс да сте объркали избраният от вас " +
                                    "файл и той да не е файл за субтитри ! " +
                                    "Моля проверете дали това е файлът ! ",
                                    "Конвертор за субтитри",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
        }
        private void btn_fixsrt_Click(object sender, EventArgs e)
        {
            if (file != null)
            {
                try
                {
                    //GetEncoding(file).CodePage
                    var text = File.ReadAllText(file, Encoding.GetEncoding(1251));
                    if (ch_box_save_original.Checked)
                        File.WriteAllText(file.ToString().Insert(file.ToString().Length - 4, "(поправен)"), text.ToString(), Encoding.UTF8);
                    else
                        File.WriteAllText(file, text.ToString(), Encoding.UTF8);
                    MessageBox.Show("Субтитрите бяха конвертирани успешно !",
                        "Конвертор за субтитри",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Възникна грешка !",
                        "Конвертор за субтитри",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
