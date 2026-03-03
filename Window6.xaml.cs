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
    public partial class Window6 : Window
    {
        public int columns;
        public int rows;
        public int[][] dinamicMatrix;
        Random random = new Random();
        public Window6()
        {
            InitializeComponent();
        }

        private void Creare_Matrix(object sender, RoutedEventArgs e)
        {
            TextBlock_Answer.Text = "";
            if (Height_Box.Text == "" || Width_Box.Text == "")
            {
                MessageBox.Show("Введите значение!");
            }
            else
            {
                try
                {
                    rows = int.Parse(Width_Box.Text);
                    columns = int.Parse(Height_Box.Text);

                    dinamicMatrix = new int[rows][];
                    for (int i = 0; i < rows; i++)
                    {
                        dinamicMatrix[i] = new int[columns];
                        for (int j = 0; j < columns; j++)
                        {
                            dinamicMatrix[i][j] = random.Next(0, 51);
                        }
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            TextBlock_Answer.Text += dinamicMatrix[i][j].ToString("D2") + " ";
                        }
                        TextBlock_Answer.Text += Environment.NewLine;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Введите целые числа!");
                }
            }
        }

        private void Rotate_Matrix(object sender, RoutedEventArgs e)
        {
            if (TextBlock_Answer.Text == "")
            {
                Creare_Matrix(sender, e);
            }
            else
            {
                int[][] rotatedMatrix = new int[columns][];
                for (int i = 0; i < columns; i++)
                {
                    rotatedMatrix[i] = new int[rows];
                }

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        rotatedMatrix[j][rows - 1 - i] = dinamicMatrix[i][j];
                    }
                }

                TextBlock_Answer.Text = "";

                for (int i = 0; i < columns; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        TextBlock_Answer.Text += rotatedMatrix[i][j].ToString("D2") + " ";
                    }
                    TextBlock_Answer.Text += Environment.NewLine;
                }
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
