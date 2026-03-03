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
    public partial class Window4 : Window
    {
        // Создаем генератор случайных чисел
        private Random random = new Random();

        // Константы для размеров матрицы
        private const int rows = 18;  // количество строк
        private const int columns = 24;  // количество столбцов

        // Сама матрица
        private int[,] matrix;

        public Window4()
        {
            InitializeComponent();
        }

        // Метод создания матрицы
        private void Create_Matrix(object sender, RoutedEventArgs e)
        {
            // Инициализируем матрицу заданного размера
            matrix = new int[rows, columns];
            matrixTextBlock.Text = "";  // очищаем текстовое поле

            // Заполняем матрицу случайными числами и отображаем
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    // Генерируем случайное число от 0 до 99
                    matrix[i, j] = random.Next(0, 100);
                    // Форматируем число до двух знаков и добавляем в текст
                    matrixTextBlock.Text += matrix[i, j].ToString("D2") + " ";
                }
                // Переходим на новую строку после каждой строки матрицы
                matrixTextBlock.Text += Environment.NewLine;
            }
        }

        // Метод для обмена столбцами
        private void Swap_Columns(object sender, RoutedEventArgs e)
        {
            // Проверяем, создана ли матрица
            if (matrixTextBlock.Text == "")
            {
                MessageBox.Show("Сначала создайте саму матрицу!");
                return;
            }

            try
            {
                // Получаем номера столбцов из текстовых полей
                int column1 = int.Parse(TextBox1.Text) - 1;
                int column2 = int.Parse(TextBox2.Text) - 1;

                // Проверяем корректность введенных номеров
                if (column1 < 0 || column1 >= columns || column2 < 0 || column2 >= columns)
                {
                    MessageBox.Show("Неверный номер столбца!");
                    return;
                }

                // Меняем столбцы местами
                for (int i = 0; i < rows; i++)
                {
                    // Сохраняем значение первого столбца
                    int temp = matrix[i, column1];
                    // Присваиваем значение второго столбца первому
                    matrix[i, column1] = matrix[i, column2];
                    // Присваиваем сохраненное значение второму столбцу
                    matrix[i, column2] = temp;
                }

                // Обновляем отображение матрицы
                matrixTextBlock.Text = "";
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        matrixTextBlock.Text += matrix[i, j].ToString("D2") + " ";
                    }
                    matrixTextBlock.Text += Environment.NewLine;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите целые числа!");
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
