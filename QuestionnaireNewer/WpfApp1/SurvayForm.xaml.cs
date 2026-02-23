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
        private List<TextBox> questionTextBoxes;

        public MainWindow()
        {
            InitializeComponent();

            questionTextBoxes = new List<TextBox>
            {
                question1tb,
                question2tb,
                question3tb
            };
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string filePath = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "answers.csv");

            bool isSavable = questionTextBoxes.Any(tb => !string.IsNullOrWhiteSpace(tb.Text));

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
                List<string> toSave = questionTextBoxes
                    .Select(tb => tb.Text.Trim())
                    .ToList();

                using (StreamWriter writer =
                    new StreamWriter(filePath, true, new UTF8Encoding(true)))
                {
                    writer.WriteLine(string.Join(";", toSave));
                }

                ResetForm();
            }
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Точно очистити усі відповіді?", "Увага",
                MessageBoxButton.YesNoCancel);

            if (result == MessageBoxResult.Yes)
            {
                foreach (var tb in questionTextBoxes)
                    tb.Clear();
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                if (btn == eraseButton1) question1tb.Clear();
                if (btn == eraseButton2) question2tb.Clear();
                if (btn == eraseButton3) question3tb.Clear();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == question1tb)
                eraseButton1.IsEnabled = !string.IsNullOrWhiteSpace(question1tb.Text);

            if (sender == question2tb)
                eraseButton2.IsEnabled = !string.IsNullOrWhiteSpace(question2tb.Text);

            if (sender == question3tb)
                eraseButton3.IsEnabled = !string.IsNullOrWhiteSpace(question3tb.Text);

            clearButton.IsEnabled = !string.IsNullOrWhiteSpace(question1tb.Text+ question2tb.Text+ question3tb.Text);
        }

        private void HandleEnterKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox current = sender as TextBox;
                current.Text = current.Text.Trim();

                int index = questionTextBoxes.IndexOf(current);

                if (index < questionTextBoxes.Count - 1)
                {
                    questionTextBoxes[index + 1].Focus();
                }
                else
                {
                    sendButton.Focus();
                }
            }
        }

        private void ResetForm()
        {
            MessageBox.Show("Відповідь успішно записано!");

            foreach (var tb in questionTextBoxes)
                tb.Clear();
        }
    }
}
