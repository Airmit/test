using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace KursLibrary
{
    public class MyMath
    {
        //вычисление сумма ряда
        static public double CalculationSumSeries(double x, double e)
        {
            int i = 1;
            double temp = x / 24;
            double Sum = temp * (4 - x);
            do
            {
                i++;
                temp *= -Math.Pow(x, 4) / (4 * i * (4 * i - 1) * (4 * i - 2) * (4 * i - 3));
                Sum += temp * (4 * i - x);
            } while (Math.Abs(temp) > e);
            return Sum;
        }
        //вычисление контольной формулы
        static public double CalculationControlFormula(double x)
        {
            return (2 - Math.Sin(x) - Math.Cos(x) - Math.Exp(-x)) / (2 * Math.Pow(x, 2));
        }

        //формирование массива А
        static public double[]  CreateArrayA(double xmin, double xmax, double h, double eps, double[] X)
        {
            double[] result = new double[X.Length];
            double x = xmin;
            int i = 0;
            while (x <= xmax)
            {
                X[i] = CalculationSumSeries(x, eps);
                x += h;
                i++;
            }
            return X;
        }

        //формирование массива В
        static public void CreateArrayB(int left, int right, int[,] X, int n)
        {
            Random rnd = new Random();

            for(int i = 0; i < n; i++)
            {
                for(int j = 0; j < n; j++)
                X[i,j] = rnd.Next(left, right + 1);
            }


        }
        //печать одномерного массива
        static public void PrintOdnomer(double[] x)
        {
            for(int i = 0; i <  x.Length; i++)
            {
                Console.WriteLine($"{x[i]:f3}");
            }
        }

        //печать двумерного массива
        static public void PrintDvumer(int[,] x)
        {
            for (int i = 0; i < x.GetLength(0); i++)
            {
                for(int j = 0; j < x.GetLength(1); j++)
                {
                    Console.Write($"{x[i,j], 5}");
                }
            }
            Console.WriteLine();
        }

        //// Метод транспонирования двемуного метода
        static public void TransMatrix(int[,] X)
        {
            for (int i = 0; i < X.GetLength(0); i++)
            {
                for (int j = i + 1; j < X.GetLength(1); j++)//начиная с i+1, чтобы избежать дублилорования операции
                {
                    //меняем местами (i,j) и (j,i)
                    int temp = X[i, j];
                    X[i, j] = X[j, i];
                    X[j, i] = temp; 
                }
            }
        }
        static public double[] CreateArrayC(double[] X, int[,] XX)
        {
            if (XX.GetLength(1) != X.Length)
            {
                throw new ArgumentException("Число столбцов матрицы XX должно быть равно длине вектора X.");
            }

            double[] result = new double[X.Length];
            for (int i = 0; i < XX.GetLength(0); ++i)
            {
                for (int j = 0; j < X.Length; ++j)
                {
                    result[i] += XX[i, j] * X[j];
                }
            }
            return result;
        }
        public static double Lagranj(double[] X, double[] Y, double x)
        {
            double result = 0;
            int n = X.Length;
            for (int i = 0; i < n; i++)
            {
                double term = Y[i];
                for (int j = 0; j < n; j++)
                {
                    if (j != i)
                        term *= (x - X[j]) / (X[i] - X[j]);
                }
                result += term;
            }
            return result;
        }
        public static double[] MassivY(double[] C, double[] X, double g)
        {
            // Создаём массив для результатов интерполяции
            int pointsCount = (int)((X.Last() - X.First()) / g) + 1;
            double[] M = new double[pointsCount];

            // Копируем C в Y (исходные точки)
            double[] Y = C.ToArray();

            // Интерполяция
            int j = 0;
            for (double x = X[0]; x <= X.Last(); x += g)
            {
                M[j++] = Lagranj(X, Y, x);
            }

            return M;
        }

        public static double[] BubbleSort(double[] mas)
        {
            double temp;
            for(int i = 0; i < mas.Length; i++)
            {
                for(int j = i + 1; j < mas.Length; j++)
                {
                    if (mas[i] > mas[j])
                    {
                        temp = mas[i];
                        mas[i] = mas[j];
                        mas[j] = temp;
                    }
                }
            }
            return mas;
        }
        public static double[] GenerateArrY(double[] C, double xMin, double xMax, double step)
        {

            double[] xPoints = new double[C.Length];
            for (int i = 0; i < C.Length; i++)
                xPoints[i] = xMin + i * (xMax - xMin) / (C.Length - 1);

            double[] coefficients = BuildCanonicalPolynomial(xPoints, C);

            int size = Convert.ToInt32(((xMax - xMin) / step) + 1);
            double[] Y = new double[size];

            for (int i = 0; i < size; i++)
            {
                double x = xMin + i * step;
                Y[i] = 0;

                for (int j = 0; j < coefficients.Length; j++)
                    Y[i] += coefficients[j] * Math.Pow(x, j);
            }

            return Y;
        }
        private static double[] SolveSystem(double[,] matrix, double[] vector)
        {
            int n = vector.Length;


            for (int i = 0; i < n; i++)
            {

                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                    if (Math.Abs(matrix[k, i]) > Math.Abs(matrix[maxRow, i]))
                        maxRow = k;

                for (int k = i; k < n; k++)
                {
                    double temp = matrix[maxRow, k];
                    matrix[maxRow, k] = matrix[i, k];
                    matrix[i, k] = temp;
                }

                double temp2 = vector[maxRow];
                vector[maxRow] = vector[i];
                vector[i] = temp2;

                for (int k = i + 1; k < n; k++)
                {
                    double factor = matrix[k, i] / matrix[i, i];
                    vector[k] -= factor * vector[i];
                    for (int j = i; j < n; j++)
                        matrix[k, j] -= factor * matrix[i, j];
                }
            }

            double[] solution = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                solution[i] = vector[i];
                for (int j = i + 1; j < n; j++)
                    solution[i] -= matrix[i, j] * solution[j];
                solution[i] /= matrix[i, i];
            }

            return solution;
        }

        public static double[] BuildCanonicalPolynomial(double[] xValues, double[] yValues)
        {
            int n = xValues.Length;
            double[,] matrix = new double[n, n];
            double[] vector = new double[n];

            for (int i = 0; i < n; i++)
            {
                double x = xValues[i];
                vector[i] = yValues[i];

                for (int j = 0; j < n; j++)
                    matrix[i, j] = Math.Pow(x, j);
            }
            return SolveSystem(matrix, vector);
        }
    }
}
