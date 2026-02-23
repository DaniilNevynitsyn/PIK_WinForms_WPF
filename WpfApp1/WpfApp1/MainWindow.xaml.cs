using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfSurveyApp
{
    public partial class MainWindow : Window
    {
        private List<TextBox> textBoxes;

        public MainWindow()
        {
            InitializeComponent();

            textBoxes = new List<TextBox>
            {
                textBox1,
                textBox2,
                textBox3
            };
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string filePath = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "answers.csv");

            bool isSavable = textBoxes.Any(tb => !string.IsNullOrWhiteSpace(tb.Text));

            if (!isSavable)
            {
                MessageBox.Show("Перед відправленням необхідно дати відповідь хоча б на одне запитання", "Увага");
                return;
            }

            var result = MessageBox.Show(
                "Точно надіслати усі відповіді?\nПісля надсилання ви не зможете їх змінити",
                "Увага",
                MessageBoxButton.YesNoCancel);

            if (result == MessageBoxResult.Yes)
            {
                List<string> toSave = textBoxes
                    .Select(tb => tb.Text.Trim())
                    .ToList();

                using (StreamWriter writer =
                    new StreamWriter(filePath, true, new UTF8Encoding(true)))
                {
                    writer.WriteLine(string.Join(";", toSave));
                }

                FinishAndRestart();
            }
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Точно очистити усі відповіді?", "Увага",
                MessageBoxButton.YesNoCancel);

            if (result == MessageBoxResult.Yes)
            {
                foreach (var tb in textBoxes)
                    tb.Clear();
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                if (btn == button1) textBox1.Clear();
                if (btn == button2) textBox2.Clear();
                if (btn == button3) textBox3.Clear();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == textBox1)
                button1.IsEnabled = !string.IsNullOrWhiteSpace(textBox1.Text);

            if (sender == textBox2)
                button2.IsEnabled = !string.IsNullOrWhiteSpace(textBox2.Text);

            if (sender == textBox3)
                button3.IsEnabled = !string.IsNullOrWhiteSpace(textBox3.Text);

            clearButton.IsEnabled = !string.IsNullOrWhiteSpace(textBox1.Text+textBox2.Text+textBox3.Text);
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox current = sender as TextBox;
                current.Text = current.Text.Trim();

                int index = textBoxes.IndexOf(current);

                if (index < textBoxes.Count - 1)
                {
                    textBoxes[index + 1].Focus();
                }
                else
                {
                    sendButton.Focus();
                }
            }
        }

        private void FinishAndRestart()
        {
            MessageBox.Show("Відповідь успішно записано!");

            foreach (var tb in textBoxes)
                tb.Clear();
        }
    }
}
