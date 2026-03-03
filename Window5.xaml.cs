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
    public partial class Window5 : Window
    {
        public Window5()
        {
            InitializeComponent();
        }

        private void Solve_Uranification(object sender, RoutedEventArgs e)
        {
            // Очищаем текст ответа
            TextBlock_Answer.Text = "";

            // Проверяем, заполнены ли все поля
            if (first_Box.Text == "" || second_Box.Text == "" || X_Box.Text == "")
            {
                MessageBox.Show("Введите числа!");
                return;
            }

            try
            {
                // Получаем значения из текстовых полей
                double a = double.Parse(first_Box.Text);    // коэффициент a
                double b = double.Parse(second_Box.Text);   // коэффициент b
                double x = double.Parse(X_Box.Text);       // значение x

                // Вычисляем значение y по формуле y = ax + b
                double y = a * x + b;

                // Выводим результат
                TextBlock_Answer.Text = y.ToString();
            }
            catch (FormatException)
            {
                // Обработка ошибки при неверном формате чисел
                MessageBox.Show("Введите корректные числа!");
            }
        }
        //Переход в главное меню
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow checkWindow = new MainWindow();
            checkWindow.Show();
            this.Close();
        }
    }
}
