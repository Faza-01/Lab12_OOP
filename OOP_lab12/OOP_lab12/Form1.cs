using System;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word; // Підключення бібліотеки Word

namespace OOP_lab12
{
    public partial class Form1 : Form
    {
        // Вказуємо шлях до шаблону наказу. 
        // СТВОРИ ФАЙЛ nakaz.dotx НА ДИСКУ D ЗАЗДАЛЕГІДЬ!
        string fn = @"D:\nakaz.dotx";

        Word.Application word = new Word.Application();
        Word.Document doc = new Word.Document();

        public Form1()
        {
            InitializeComponent();
            this.FormClosed += new FormClosedEventHandler(Form1_FormClosed);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Object missingObj = System.Reflection.Missing.Value;
            Object templatePathObj = fn;

            try
            {
                // Створюємо документ на основі шаблону
                doc = word.Documents.Add(ref templatePathObj, ref missingObj, ref missingObj, ref missingObj);
                doc.Activate();

                // Заповнюємо закладки (bookmarks) у Word
                foreach (Word.FormField f in doc.FormFields)
                {
                    switch (f.Name)
                    {
                        case "fio":
                            f.Range.Text = txtFio.Text;
                            break;
                        case "posada":
                            f.Range.Text = txtPosada.Text;
                            break;
                        case "date":
                            f.Range.Text = txtDate.Text;
                            break;
                        case "reason":
                            f.Range.Text = txtReason.Text;
                            break;
                    }
                }

                // Показуємо готовий документ Word
                word.Visible = true;
            }
            catch (Exception error)
            {
                doc.Close();
                word.Quit();
                doc = null;
                word = null;
                MessageBox.Show("Помилка створення документу: " + error.Message);
            }
        }

        // Очищення пам'яті при закритті програми
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (doc != null) doc.Close();
            if (word != null) word.Quit();
            doc = null;
            word = null;
        }
    }
}