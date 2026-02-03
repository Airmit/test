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
        static public double[] /*void*/ CreateArrayA(double xmin, double xmax, double h, double eps, double[] X)
                      //double[]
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
                      //int[,]
        {
            //int[,] result = new int [x.GetLength(0), x.GetLength(1)];
            Random rnd = new Random();

            for(int i = 0; i < n; i++)
            {
                for(int j = 0; j < n; j++)
                X[i,j] = rnd.Next(left, right + 1);
            }

            //return X;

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
                      //int[,]
        {
            //int[,] result = new int[X.GetLength(0), X.GetLength(1)];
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
            //return result;
        }

        //формирование массива С
        /*static public double [] CreateArrayC(double[] X, int[,] XX)
        {
            double[] result = new double[X.Length];//Резутирующий вектор

            for(int i = 0; i < X.Length;++i)
            {
                //Вычисляем произведение i-й строки матрицы на вектор
                for (int j = 0; j < X.Length; ++j)
                    result[i] += XX[i, j] * X[j];
            } 
            return result;
        }*/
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
        
        public static double Lagranj(double[] X, double[] Y, double xreal)
        {
            double fxreal = 0;
            int n = X.Length;
            double p;

            for(int i = 0; i < n; i++)
            {
                p = 1;
                for (int j = 0; j < i; j++)
                {
                    p = p * (xreal - X[j]) / (X[i] - X[j]);
                }
                fxreal += Y[i] + p;
            }
            return fxreal;
        }

        public static double[] MassivY(double[] C, double[] X, double g)
        {
            double[] M = new double[Convert.ToInt32(Math.Round((X.Length - 1) / g)) +1];
            //Console.Writeline(Convert.ToInt32(Math.Round((X.Length - 1) / g)) + 1);
            double[] Y = new double[C.Length];
            for (int i = 0; i < C.Length; i++)
            {
                Y[i] = C[i];
                X[i] = i;
            }
            //int j = 0;
            //for(double xreal = X[0]; xreal < X[X.Length -1]; xreal += g)
            //{
            //  M[j++] = Lagranj(X,Y,xreal);
            //}
            int j = 0;
            for(double xreal = X[0]; xreal < X[X.Length - 1] + g; xreal += g) 
            {
                M[j++] = Lagranj(X, Y, xreal);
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
    }
}
