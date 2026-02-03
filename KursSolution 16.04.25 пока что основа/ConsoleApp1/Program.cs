using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KursLibrary;


namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            //double[] A;
            //double xmin = 0.5;
            //double xmax = 0.6;
            //double eps = 0.001;
            //double h = 0.01;
            //int razm = (int)((xmax - xmin) / h - 1);
            //A = new double[razm];

            //Формирование и вывод массива А
            Console.WriteLine("массив А");
            MyMath.CreateArrayA(Dan.xmin, Dan.xmax, Dan.h, Dan.eps, Dan.A);
            MyMath.PrintOdnomer(Dan.A);
            Console.WriteLine();
            Console.WriteLine("Контрольная формула");
            double x = Dan.xmin;
            for(int i = 0; i < Dan.A.Length; i++) 
            {
                Console.WriteLine($"{MyMath.CalculationControlFormula(x):f3}");

                x += Dan.h;
            }
            //Формирование и вывод массива В
            Console.WriteLine("массив В");
            MyMath.CreateArrayB(-40, 41, Dan.B, Dan.razm);
            MyMath.PrintDvumer(Dan.B);
            //Транспонирование массива В
            MyMath.TransMatrix(Dan.B);
            Console.WriteLine("Массив В транспонированный");
            MyMath.PrintDvumer(Dan.B);
            
            ///Формирование и вывод массива C
            Console.WriteLine("Массив С");
            Dan.C = MyMath.CreateArrayC(Dan.A, Dan.B);
            MyMath.PrintOdnomer(Dan.C);

            //Формирование массива Y
            Console.WriteLine("Массив Y");

            Dan.Y = MyMath.MassivY(Dan.C, Dan.X, Dan.hinterpol);
            MyMath.PrintOdnomer(Dan.Y);
            //Сортировка массива Y
            //Dan.YSort = MyMath.BubbleSort;

            Console.ReadKey();

        }
    }
}
