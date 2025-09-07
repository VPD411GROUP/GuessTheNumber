using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // Объявляем переменные для хранения состояния игры
        private int minNumber;
        private int maxNumber;
        private int attempts;
        private int currentGuess; // Текущее предполагаемое число

        public Form1()
        {
            InitializeComponent();

            // Подписываемся на событие загрузки формы
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Начинать новую игру при загрузке формы
            StartNewGame();
        }

        // Метод для начала новой игры.
        private void StartNewGame()
        {
            // Сбрасываем счетчик попыток
            attempts = 0;

            // Инициализируем начальные границы диапазона
            minNumber = 1;
            maxNumber = 2000;

            MakeGuess();
        }

        // Метод для отгадывания числа компьютером
        private void MakeGuess()
        {
            // Увеличиваем счетчик попыток.
            attempts++;

            currentGuess = (minNumber + maxNumber) / 2;

            // Создаем сообщение для пользователя
            string message = $"Ваше число {currentGuess}?\n\n" +
                $"Нажмите: \n" +
                $"Да - если я угадал\n" +
                $"Нет - если число больше\n" +
                $"Отмена - если число меньше";

            // Показываем MessageBox с тремя кнопками
            DialogResult result = MessageBox.Show(message,
                $"Попытка #{attempts}",          // Заголовок
                MessageBoxButtons.YesNoCancel,    // Да-Нет-Отмена
                MessageBoxIcon.Question,           // Иконка вопроса,
                MessageBoxDefaultButton.Button2   // Кнопка по умолчанию - "Нет"
                );

            ProcessUserResponse(result);
        }

        // Метод для обработки ввода
        private void ProcessUserResponse(DialogResult result)
        {
            switch (result)
            {
                case DialogResult.Yes:
                    ShowVictoryMessage();
                    break;

                case DialogResult.No:
                    minNumber = currentGuess + 1;
                    ContinueGame();
                    break;

                case DialogResult.Cancel:
                    maxNumber = currentGuess + 1;
                    ContinueGame();
                    break;
            }
        }

        // Метод, реализующий логику продолжения игры
        private void ContinueGame()
        {
            // Если диапазон не сократился до одного числа,
            // Угадываем дальше
            if (minNumber != maxNumber)
            {
                MakeGuess();
            }
            else
            {
                // Если осталось только одно возможное число
                currentGuess = minNumber;
                attempts++;
                ShowVictoryMessage();
            }
        }

        // Сообщение о победе
        private void ShowVictoryMessage()
        {
            string victoryMessage = $"Я угадал ваше число: {currentGuess}\n" +
                $"Потребовалось попыток: {attempts}\n\n" +
                "Хотите сыграть ещё раз?";

            // Диалоговое окно для продолжения
            DialogResult playAgain = MessageBox.Show(
                victoryMessage,
                "Поздравляем!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1
                );

            if (playAgain == DialogResult.Yes)
            {
                // Начинаем новую игру
                StartNewGame();
            }
            else
            {
                MessageBox.Show(
                    "Спасибо за игру!",
                    "Игра завершена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                this.Close();
            }
        }

    }
}
