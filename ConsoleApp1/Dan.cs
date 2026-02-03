using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Dan
    {
        public static double xmin = 0.5;
        public static double xmax = 0.6;
        public static double eps = 0.001;
        public static double h = 0.02;
        public static int razm = (int)((xmax - xmin) / h + 1);
        public static double[] A = new double[razm];
        public static int[,] B = new int[razm, razm];
        public static double[] C = new double[razm];
        public static double hinterpol = 0.5;
        public static double[] X = new double[razm];
        public static double[] Y = new double[Convert.ToInt32(Math.Round((X.Length -1) / hinterpol)) + 1];
        public double xStart { get; set; }       // Начало диапазона X
        public double xEnd { get; set; }         // Конец диапазона X
        public double hInter { get; set; }       // Шаг интерполяции
        public double[] y { get; set; }
    }
}
