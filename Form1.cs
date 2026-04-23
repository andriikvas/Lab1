using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Lab1 // назва твого проєкту
{
    public partial class Form1 : Form
    {
        // 1. Наші 6 питань
        private string[] questions = {
            "Як тебе звати?",
            "Скільки тобі років?",
            "Твоє основне хобі?",
            "Улюблена страва чи напій?",
            "Останній цікавий фільм чи книга?",
            "Твоя мета на цей рік?"
        };

        private int currentQuestionIndex = 0;
        private List<string> userAnswers = new List<string>();

        public Form1()
        {
            InitializeComponent();
            // Встановлюємо перше питання при запуску
            labelQuestion.Text = questions[0];
        }

        // Цей метод створиться автоматично, коли ти двічі клацнеш на кнопку в дизайнері
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxAnswer.Text))
            {
                MessageBox.Show("Будь ласка, введіть відповідь!");
                return;
            }

            // Зберігаємо відповідь
            userAnswers.Add($"{questions[currentQuestionIndex]}: {textBoxAnswer.Text}");
            textBoxAnswer.Clear();
            currentQuestionIndex++;

            if (currentQuestionIndex < questions.Length)
            {
                // Показуємо наступне питання
                labelQuestion.Text = questions[currentQuestionIndex];
            }
            else
            {
                // Питання закінчилися — записуємо у файл
                SaveResultsToFile();
            }
        }

        private void SaveResultsToFile()
        {
            try
            {
                string filePath = "survey_results.txt";
                File.WriteAllLines(filePath, userAnswers);

                MessageBox.Show($"Опитування завершено! Результати збережено у файл {filePath}");
                Application.Exit(); // Закрити програму
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}