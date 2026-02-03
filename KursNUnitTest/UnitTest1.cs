using KursLibrary;

namespace KursNUnitTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CalculationControlFormula_0_5_return0_0_75()
        {
            double x = 0.5;
            double result = MyMath.CalculationControlFormula(x);
            double expected = 0.073;
            Assert.That(result, Is.EqualTo(expected).Within(0.001));
        }
        [Test]
        public void CalculateSumSeries_0_5return_0_0_75()
        {
            double x = 0.5;
            double eps = 0.001;
            double result = MyMath.CalculationSumSeries(x, eps);
            double expected = 0.073;
            Assert.That(result, Is.EqualTo(expected).Within(0.001));
        }
        [Test]
        public void TestCreateArrayA()
        {
            double xmin = 0.5;
            double xmax = 0.6;
            double h = 0.2;
            double eps = 0.001;
            int razm = (int)((xmax - xmin) / h + 1);
            double[] X = new double[razm];
            MyMath.CreateArrayA(xmin, xmax, h, eps, X);
            int count = 0;
            for (double x = xmin; x <= xmax; x += h)
            {
                double expected = MyMath.CalculationControlFormula(x);
                //Assert.That(X[count], Is.EqualTo);
            }

        }
        [Test]
        public void CalculateSumSeries_0_return()
        {
            double x = 0;
            double eps = 0.001;
            double result = MyMath.CalculationSumSeries(x, eps);
            double expected = 0.085;
            Assert.That(result, Is.EqualTo(expected).Within(0.001));
        }
    }
}