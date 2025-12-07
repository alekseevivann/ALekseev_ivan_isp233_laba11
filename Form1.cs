using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace TypingGameWinForms
{
    public partial class Form1 : Form
    {
        private int correctWords = 0;
        private int incorrectWords = 0;
        private int timeLeft = 60;
        private bool gameActive = false;
        private Random random = new Random();

        private List<string> words = new List<string>
        {
            "компьютер", "программа", "алгоритм", "база данных", "интерфейс",
            "клавиатура", "монитор", "процессор", "память", "жесткий диск",
            "сеть", "сервер", "клиент", "браузер", "приложение",
            "файл", "папка", "документ", "формат", "система"
        };

        public Form1()
        {
            InitializeComponent();
            SetupForm();
            UpdateStats();
        }

        private void SetupForm()
        {
            // Настройка формы
            this.Text = "Тренажер набора текста";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Заголовок
            Label titleLabel = new Label();
            titleLabel.Text = "ТРЕНАЖЕР НАБОРА ТЕКСТА";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = false;
            titleLabel.Size = new Size(550, 40);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Location = new Point(10, 10);

            // Статистика
            statsLabel = new Label();
            statsLabel.Font = new Font("Arial", 12, FontStyle.Regular);
            statsLabel.AutoSize = false;
            statsLabel.Size = new Size(550, 40);
            statsLabel.Location = new Point(10, 60);

            // Отображение слова
            wordLabel = new Label();
            wordLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            wordLabel.ForeColor = Color.DarkGreen;
            wordLabel.AutoSize = false;
            wordLabel.Size = new Size(550, 60);
            wordLabel.TextAlign = ContentAlignment.MiddleCenter;
            wordLabel.Location = new Point(10, 110);

            // Поле ввода
            inputTextBox = new TextBox();
            inputTextBox.Font = new Font("Arial", 14, FontStyle.Regular);
            inputTextBox.Size = new Size(400, 30);
            inputTextBox.Location = new Point(90, 190);
            inputTextBox.KeyPress += InputTextBox_KeyPress;

            // Кнопка старта
            startButton = new Button();
            startButton.Text = "НАЧАТЬ ИГРУ";
            startButton.Font = new Font("Arial", 12, FontStyle.Bold);
            startButton.Size = new Size(150, 40);
            startButton.Location = new Point(220, 250);
            startButton.BackColor = Color.LightGreen;
            startButton.Click += StartButton_Click;

            // Кнопка сброса
            resetButton = new Button();
            resetButton.Text = "СБРОС";
            resetButton.Font = new Font("Arial", 10, FontStyle.Regular);
            resetButton.Size = new Size(100, 30);
            resetButton.Location = new Point(250, 300);
            resetButton.BackColor = Color.LightSalmon;
            resetButton.Click += ResetButton_Click;

            // Таймер
            gameTimer = new Timer();
            gameTimer.Interval = 1000; // 1 секунда
            gameTimer.Tick += GameTimer_Tick;

            // Таймер метка
            timerLabel = new Label();
            timerLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            timerLabel.AutoSize = false;
            timerLabel.Size = new Size(200, 30);
            timerLabel.Location = new Point(10, 310);
            timerLabel.Text = "Время: 60 сек";

            // Подсказка
            Label hintLabel = new Label();
            hintLabel.Text = "Введите слово и нажмите Enter";
            hintLabel.Font = new Font("Arial", 10, FontStyle.Italic);
            hintLabel.ForeColor = Color.Gray;
            hintLabel.AutoSize = false;
            hintLabel.Size = new Size(300, 20);
            hintLabel.Location = new Point(140, 220);

            // Добавление элементов на форму
            this.Controls.Add(titleLabel);
            this.Controls.Add(statsLabel);
            this.Controls.Add(wordLabel);
            this.Controls.Add(inputTextBox);
            this.Controls.Add(startButton);
            this.Controls.Add(resetButton);
            this.Controls.Add(timerLabel);
            this.Controls.Add(hintLabel);

            // Показываем начальное сообщение
            wordLabel.Text = "Нажмите 'НАЧАТЬ ИГРУ'";
            inputTextBox.Enabled = false;
        }

        private void UpdateStats()
        {
            statsLabel.Text = $"Правильных слов: {correctWords}    Неправильных слов: {incorrectWords}";
            timerLabel.Text = $"Время: {timeLeft} сек";
        }

        private string GetRandomWord()
        {
            return words[random.Next(words.Count)];
        }

        private void StartGame()
        {
            correctWords = 0;
            incorrectWords = 0;
            timeLeft = 60;
            gameActive = true;

            inputTextBox.Enabled = true;
            inputTextBox.Focus();
            startButton.Enabled = false;

            ShowNewWord();
            gameTimer.Start();

            UpdateStats();
        }

        private void ShowNewWord()
        {
            wordLabel.Text = GetRandomWord();
            inputTextBox.Clear();
        }

        private void CheckWord()
        {
            if (!gameActive) return;

            string userWord = inputTextBox.Text.Trim();
            string targetWord = wordLabel.Text;

            if (userWord.Equals(targetWord, StringComparison.OrdinalIgnoreCase))
            {
                correctWords++;
                ShowMessage("✓ Правильно!", Color.Green);
            }
            else
            {
                incorrectWords++;
                ShowMessage($"✗ Неправильно! Правильно: {targetWord}", Color.Red);
            }

            UpdateStats();
            ShowNewWord();
        }

        private void ShowMessage(string message, Color color)
        {
            var messageLabel = new Label();
            messageLabel.Text = message;
            messageLabel.Font = new Font("Arial", 11, FontStyle.Regular);
            messageLabel.ForeColor = color;
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(200, 170);

            this.Controls.Add(messageLabel);

            // Удалить сообщение через 1 секунду
            Task.Delay(1000).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    this.Controls.Remove(messageLabel);
                }));
            });
        }

        private void EndGame()
        {
            gameActive = false;
            gameTimer.Stop();
            inputTextBox.Enabled = false;
            startButton.Enabled = true;

            int totalWords = correctWords + incorrectWords;
            double accuracy = totalWords > 0 ? (double)correctWords / totalWords * 100 : 0;

            MessageBox.Show(
                $"Игра окончена!\n\n" +
                $"Правильных слов: {correctWords}\n" +
                $"Неправильных слов: {incorrectWords}\n" +
                $"Точность: {accuracy:F1}%\n\n" +
                $"Спасибо за игру!",
                "Результаты",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Обработчики событий
        private void StartButton_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            correctWords = 0;
            incorrectWords = 0;
            timeLeft = 60;
            UpdateStats();
            wordLabel.Text = "Нажмите 'НАЧАТЬ ИГРУ'";
            inputTextBox.Clear();
            inputTextBox.Enabled = false;
            startButton.Enabled = true;
            gameTimer.Stop();
            gameActive = false;
        }

        private void InputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && gameActive)
            {
                e.Handled = true;
                CheckWord();
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            UpdateStats();

            if (timeLeft <= 0)
            {
                EndGame();
            }
        }

        // Элементы управления
        private Label statsLabel;
        private Label wordLabel;
        private TextBox inputTextBox;
        private Button startButton;
        private Button resetButton;
        private Timer gameTimer;
        private Label timerLabel;
    }
}