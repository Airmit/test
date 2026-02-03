using ConsoleApp1;
using OxyPlot;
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
using OxyPlot.Series;
using KursLibrary;
using OxyPlot.Wpf;
using OxyPlot.Axes;
using OxyPlot.Legends;

namespace KursWpfApp
{
    /// <summary>
    /// Логика взаимодействия для MassivY.xaml
    /// </summary>
    public partial class MassivY : Window
    {
        private void BackToMainWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow == null)
            {
                mainWindow = new MainWindow();
            }
            mainWindow.Show();
            this.Close();
        }
        public Dan d;
        private PlotModel _plotModel;

        public MassivY(Dan d)
        {
            InitializeComponent();
            this.d = d;
            _plotModel = new PlotModel { Title = "Графики значений Y" };
            Func.Model = _plotModel;
        }
        private void UpdateGraphs()
        {
            if (d.y == null) return;

            double[] sortedY = MyMath.BubbleSort((double[])d.y.Clone());

            _plotModel.Series.Clear();

            // Несортированный график
            var originalSeries = new LineSeries
            {
                Title = "Несортированный",
                Color = OxyColors.Blue,
                MarkerType = MarkerType.Circle
            };

            // Сортированный график
            var sortedSeries = new LineSeries
            {
                Title = "Сортированный",
                Color = OxyColors.Red,
                MarkerType = MarkerType.Square
            };

            for (int i = 0; i < d.y.Length; i++)
            {
                originalSeries.Points.Add(new DataPoint(i, d.y[i]));
                sortedSeries.Points.Add(new DataPoint(i, sortedY[i]));
            }

            _plotModel.Series.Add(originalSeries);
            _plotModel.Series.Add(sortedSeries);
            _plotModel.InvalidatePlot(true);

            var data = new List<dynamic>();
            double xMin = d.xStart;

            for (int i = 0; i < d.y.Length && xMin <= d.xEnd; i++, xMin += d.hInter)
            {
                data.Add(new
                {
                    X = Math.Round(xMin, 3),
                    Y = Math.Round(d.y[i], 3)
                });
            }

            dataGrid.ItemsSource = data;
        }

        private void Enter(object sender, RoutedEventArgs e)
        {
            try
            {
                // Используем ваш метод для генерации массива Y
                d.y = MyMath.GenerateArrY(Dan.C, xMin: d.xStart, xMax: d.xEnd, step: d.hInter);
                UpdateGraphs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }

}
