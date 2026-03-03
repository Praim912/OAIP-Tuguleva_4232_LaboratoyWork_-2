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
using System.Windows.Shapes;

namespace WpfApp3
{
    public partial class Window3 : Window
    {
        public Window3()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            //Получаем строку, предварительно удалив лишние пробелы
            string input = ArrayInputTextBox.Text.Trim();
            //Проверка на пустое поле
            if (string.IsNullOrEmpty(input))
            {
                ResultTextBlock.Text = "Введите числа!";
                return;
            }
            //Пытаемся совершить дальнейшие действия
            try
            {
                // Создаём массив из введённых чисел
                string[] inputArray = input.Split(',');
                int[] numbers = new int[inputArray.Length];

                // Преобразуем строки в числа
                for (int i = 0; i < inputArray.Length; i++)
                {
                    numbers[i] = int.Parse(inputArray[i].Trim());
                }

                // Флаг наличия одинаковых соседних элементов
                bool hasNeighbors = false;

                // Проверяем соседние элементы
                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    if (numbers[i] == numbers[i + 1])
                    {
                        hasNeighbors = true;
                        break;
                    }
                }

                // Формируем результат
                if (hasNeighbors)
                {
                    ResultTextBlock.Text = "Да, есть одинаковые соседние элементы";
                }
                else
                {
                    ResultTextBlock.Text = "Нет одинаковых соседних элементов";
                }
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: введите числа через запятую!";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Произошла ошибка: {ex.Message}";
            }
        }
        //Переход к главному окну
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow checkWindow = new MainWindow();
            checkWindow.Show();
            this.Close();
        }
    }
}
