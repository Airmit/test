using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using ConsoleApp1;
using KursLibrary;

namespace KursWpfApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Парсим параметры массива A
                double xmin = double.Parse(XminTextBox.Text);
                double xmax = double.Parse(XmaxTextBox.Text);
                double h = double.Parse(HTextBox.Text);
                double eps = double.Parse(EpsTextBox.Text);

                // Парсим параметры массива B
                int bMin = int.Parse(BminTextBox.Text);
                int bMax = int.Parse(BmaxTextBox.Text);
                int sizeB = int.Parse(SizeBTextBox.Text);

                // Проверка корректности ввода
                if (xmin >= xmax || h <= 0 || bMin >= bMax || sizeB <= 0)
                {
                    MessageBox.Show("Некорректные параметры!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // --- Генерация и вывод массивов ---
                // Массив A
                int razmA = (int)((xmax - xmin) / h) + 1;
                Dan.A = new double[razmA];
                Dan.X = new double[razmA];
                MyMath.CreateArrayA(xmin, xmax, h, eps, Dan.A);
                DisplayArrayInListBox(Dan.A, ArrayAListBox, "Массив A:");

                // Массив B
                Dan.razm = sizeB;
                Dan.B = new int[sizeB, sizeB];
                MyMath.CreateArrayB(bMin, bMax, Dan.B, sizeB);
                DisplayMatrixInDataGrid(Dan.B, ArrayBDataGrid);

                // Транспонированный B
                int[,] transposedB = (int[,])Dan.B.Clone();
                MyMath.TransMatrix(transposedB);
                DisplayMatrixInDataGrid(transposedB, TransposedBDataGrid);

                // Массив C
                Dan.C = MyMath.CreateArrayC(Dan.A, transposedB);
                DisplayArrayInListBox(Dan.C, ArrayCListBox, "Массив C:");
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите числовые значения!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для вывода одномерного массива в ListBox
        private void DisplayArrayInListBox(double[] array, ListBox listBox, string header)
        {
            listBox.Items.Clear();
            listBox.Items.Add(header);
            foreach (var item in array)
            {
                listBox.Items.Add(item.ToString("F3"));
            }
        }

        // Метод для вывода матрицы в DataGrid
        private void DisplayMatrixInDataGrid(int[,] matrix, DataGrid dataGrid)
        {
            DataTable dt = new DataTable();
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                dt.Columns.Add($"Col {j + 1}", typeof(int));
            }
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j];
                }
                dt.Rows.Add(row);
            }
            dataGrid.ItemsSource = dt.DefaultView;
        }
    }
}

