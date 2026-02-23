using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{

    public partial class SurveyForm : Form
    {
        //Створення змінної для зберігання усіх полів введення.
        List<TextBox> questionTextBoxes;

        public SurveyForm()
        {
            InitializeComponent();

            //Усі поля введення тексту
            questionTextBoxes = new List<TextBox> { question1tb, question2tb, question3tb };
            //Додаємо обробник натискання клавіш до кожного поля вводу
            foreach (TextBox tb in questionTextBoxes)
            {
                tb.KeyDown += handleEnterKey;
            }
        }


        private void sendButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)+"/answers.csv";
            // Перевірка чи існує хоча б 1 не пустий рядок
            bool isSavable = questionTextBoxes.Any(tb => tb.Text.Trim().Length > 0);

            if (isSavable)
            {
                DialogResult dialogResult = MessageBox.Show("Точно надіслати усі відповіді? \nПісля надсилання ви не зможете їх змінити", "Увага", MessageBoxButtons.YesNoCancel);
                if (dialogResult == DialogResult.Yes)
                {
                    List<string> toSave = new List<string>();
                    //Вписуємо відповіді користувача у файл answers.csv
                    using (StreamWriter writer = new StreamWriter(filePath, true, new UTF8Encoding(true)))
                    {
                        foreach (TextBox tb in questionTextBoxes) 
                        {
                            toSave.Add(tb.Text.Trim());
                        }
                        writer.WriteLine(string.Join(";", toSave));
                    }
                    resetForm();
                }
            }
            else
            {
                MessageBox.Show("Перед відправленням необхідно дати відповідь хоча б на одне запитання", "Увага");
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Точно очистити усі відповіді?", "Увага", MessageBoxButtons.YesNoCancel);
            if (dialogResult == DialogResult.Yes)
            {
                foreach (TextBox tb in questionTextBoxes)
                {
                    tb.Clear();
                }
            }
        }

        private void handleEnterKey(object sender, KeyEventArgs e)
        {
            //Перевірка натискання на Enter 
            if (e.KeyCode == Keys.Enter)
            {
                //Отримуємо конкретне поле вводу, в якому працює користувач 
                TextBox current = (TextBox)sender;
                //Прибираємо зайві пропуски на початку і кінці вводу користувача
                current.Text = current.Text.Trim();

                //Перемикаємо курсор на наступне поле вводу
                //Якщо поле вводу останнє - виділяємо кнопку відпавлення відповідей
                int index = questionTextBoxes.IndexOf(current) + 1;
                if (index < questionTextBoxes.Count)
                {
                    questionTextBoxes[index].Focus();
                }
                else
                {
                    sendButton.Focus();
                }
            }
        }

        //Очищаємо елементи, додаємо текст з кнопкою, перестворюємо усі елементи
        private void resetForm() 
        {
            MessageBox.Show("Відповідь успішно записано!");

            foreach (var tb in questionTextBoxes)
                tb.Clear();
        }

        //Кнопки очищення вмісту полів вводу і логіка їх роботи/неактивності(Неможливо очистити пусте поле).
        private void eraseButton1_Click(object sender, EventArgs e)
        {
            question1tb.Clear();
            question1tb.Focus();
        }

        private void eraseButton2_Click(object sender, EventArgs e)
        {
            question2tb.Clear();
            question2tb.Focus();
        }

        private void eraseButton3_Click(object sender, EventArgs e)
        {
            question3tb.Clear();
            question3tb.Focus();
        }

        private void question1_TextChanged(object sender, EventArgs e)
        {
            eraseButton1.Enabled = question1tb.Text.Trim() != "";

            clearButton.Enabled = question3tb.Text.Trim() != "" || question2tb.Text.Trim() != "" || question1tb.Text.Trim() != "";
        }

        private void question2_TextChanged(object sender, EventArgs e)
        {
            eraseButton2.Enabled = question2tb.Text.Trim() != "";

            clearButton.Enabled = question3tb.Text.Trim() != "" || question2tb.Text.Trim() != "" || question1tb.Text.Trim() != "";
        }

        private void question3_TextChanged(object sender, EventArgs e)
        {
            eraseButton3.Enabled = question3tb.Text.Trim() != "";

            clearButton.Enabled = question3tb.Text.Trim() != "" || question2tb.Text.Trim() != "" || question1tb.Text.Trim() != "";
        }
    }
}