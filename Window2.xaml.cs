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
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string result = TextBox.Text.Trim();
            //Проверка на пустое поле
            if (string.IsNullOrEmpty(result))
            {
                TextBlock.Text = "Ошибка: поле ввода пустое!";
                return;
            }
            //Пытаемся из строки получить вещественное число, чтобы потом его сравнить
            if (double.TryParse(result, out double number))
            {
                if (number > 0)
                {
                    TextBlock.Text = $"{number} - положительное число";
                    TextBox.Text = "";
                }
                else if (number < 0)
                {
                    TextBlock.Text = $"{number} - отрицательное число";
                    TextBox.Text = "";
                }
                else
                {
                    TextBlock.Text = "Это число является нулем";
                    TextBox.Text = "";
                }
            }
            else
            {
                // Если преобразование не удалось
                TextBlock.Text = "Введите корректное число!";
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
