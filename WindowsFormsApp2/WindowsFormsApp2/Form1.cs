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

    public partial class Form1 : Form
    {
        //Створення змінної для зберігання усіх полів введення.
        List<TextBox> textBoxes;

        public Form1()
        {
            InitializeComponent();

            //Усі поля введення тексту
            textBoxes = new List<TextBox> { textBox1, textBox2, textBox3 };
            //Додаємо обробник натискання клавіш до кожного поля вводу
            foreach (TextBox tb in textBoxes)
            {
                tb.KeyDown += TextBox_KeyDown;
            }
        }


        private void sendButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)+"/answers.csv";
            // Перевірка чи існує хоча б 1 не пустий рядок
            bool isSavable = textBoxes.Any(tb => tb.Text.Trim().Length > 0);

            if (isSavable)
            {
                DialogResult dialogResult = MessageBox.Show("Точно надіслати усі відповіді? \nПісля надсилання ви не зможете їх змінити", "Увага", MessageBoxButtons.YesNoCancel);
                if (dialogResult == DialogResult.Yes)
                {
                    List<string> toSave = new List<string>();
                    //Вписуємо відповіді користувача у файл answers.csv
                    using (StreamWriter writer = new StreamWriter(filePath, true, new UTF8Encoding(true)))
                    {
                        foreach (TextBox tb in textBoxes) 
                        {
                            toSave.Add(tb.Text.Trim());
                        }
                        writer.WriteLine(string.Join(";", toSave));
                    }
                    finishAndRestart();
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
                foreach (TextBox tb in textBoxes)
                {
                    tb.Clear();
                }
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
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
                int index = textBoxes.IndexOf(current) + 1;
                if (index < textBoxes.Count)
                {
                    textBoxes[index].Focus();
                }
                else
                {
                    sendButton.Focus();
                }
            }
        }

        //Очищаємо елементи, додаємо текст з кнопкою, перестворюємо усі елементи
        private void finishAndRestart() 
        {
            MessageBox.Show("Відповідь успішно записано!");

            foreach (var tb in textBoxes)
                tb.Clear();
        }
        private void restartButton_Click(object sender, EventArgs e)
        {
            Controls.Clear();
            InitializeComponent();
        }

        //Кнопки очищення вмісту полів вводу і логіка їх роботи/неактивності(Неможливо очистити пусте поле).
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox2.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox3.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = textBox1.Text.Trim() != "";

            clearButton.Enabled = textBox3.Text.Trim() != "" || textBox2.Text.Trim() != "" || textBox1.Text.Trim() != "";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            button2.Enabled = textBox2.Text.Trim() != "";

            clearButton.Enabled = textBox3.Text.Trim() != "" || textBox2.Text.Trim() != "" || textBox1.Text.Trim() != "";
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            button3.Enabled = textBox3.Text.Trim() != "";

            clearButton.Enabled = textBox3.Text.Trim() != "" || textBox2.Text.Trim() != "" || textBox1.Text.Trim() != "";
        }
    }
}