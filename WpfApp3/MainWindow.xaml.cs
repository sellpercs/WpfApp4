using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private List<Question> questions = new List<Question>()
        {
            new Question("1. Столица Франции?",
                new string[]{"Париж", "Лондон", "Берлин"},
                correctIndex: 0),

            new Question("2. Сколько будет 2 + 2?",
                new string[]{"3", "4", "5"},
                correctIndex: 1),

            new Question("3. Как называется планета, на которой мы живём?",
                new string[]{"Венера", "Марс", "Земля"},
                correctIndex: 2),

            new Question("4. В каком году началась Вторая мировая война?",
                new string[]{"1939", "1945", "1914"},
                correctIndex: 0),

            new Question("5. Какое животное — самое большое на Земле?",
                new string[]{"Слон", "Синий кит", "Жираф"},
                correctIndex: 1),

            new Question("6. Сколько дней в неделе?",
                new string[]{"5", "7", "10"},
                correctIndex: 1),

            new Question("7. Столица России?",
                new string[]{"Москва", "Пермь", "Сочи"},
                correctIndex: 0),

            new Question("8. Самая длинная река мира?",
                new string[]{"Амазонка", "Нил", "Волга"},
                correctIndex: 0),

            new Question("9. Кто написал «Война и мир»?",
                new string[]{"Достоевский", "Толстой", "Пушкин"},
                correctIndex: 1),

            new Question("10. Сколько будет 5 × 5?",
                new string[]{"10", "20", "25"},
                correctIndex: 2),

            new Question("11. Какая планета ближе всего к Солнцу?",
                new string[]{"Земля", "Меркурий", "Марс"},
                correctIndex: 1),

            new Question("12. Сколько месяцев в году?",
                new string[]{"10", "12", "14"},
                correctIndex: 1),

            new Question("13. Цвет неба в ясный день?",
                new string[]{"Синий", "Красный", "Желтый"},
                correctIndex: 0),

            new Question("14. Самое быстрое наземное животное?",
                new string[]{"Гепард", "Лев", "Кролик"},
                correctIndex: 0),

            new Question("15. Кто создал Windows?",
                new string[]{"Стив Джобс", "Билл Гейтс", "Линус Торвальдс"},
                correctIndex: 1)
        };

        public MainWindow()
        {
            InitializeComponent();
            CreateQuestions();
        }

        private void CreateQuestions()
        {
            int qIndex = 0;

            foreach (var q in questions)
            {
                StackPanel panel = new StackPanel()
                {
                    Margin = new Thickness(0, 0, 0, 15)
                };

                TextBlock tb = new TextBlock()
                {
                    Text = q.Text,
                    FontSize = 18
                };

                panel.Children.Add(tb);

                for (int i = 0; i < q.Answers.Length; i++)
                {
                    RadioButton rb = new RadioButton()
                    {
                        Content = q.Answers[i],
                        GroupName = "Q" + qIndex,
                        Margin = new Thickness(10, 5, 0, 5)
                    };

                    q.RadioButtons.Add(rb);
                    panel.Children.Add(rb);
                }

                QuestionsPanel.Children.Add(panel);
                qIndex++;
            }
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            int correct = 0;

            foreach (var q in questions)
            {
                if (q.RadioButtons[q.CorrectIndex].IsChecked == true)
                    correct++;
            }

            ResultText.Text = $"Правильных ответов: {correct} из {questions.Count}";
        }
    }

    public class Question
    {
        public string Text { get; }
        public string[] Answers { get; }
        public int CorrectIndex { get; }

        public List<RadioButton> RadioButtons { get; } = new List<RadioButton>();

        public Question(string text, string[] answers, int correctIndex)
        {
            Text = text;
            Answers = answers;
            CorrectIndex = correctIndex;
        }
    }
}