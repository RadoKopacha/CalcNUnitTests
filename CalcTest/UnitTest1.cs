using CalcUnitTest;

namespace CalcTest
{
    public class Tests
    {
        private Calculator calculator;

        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [TestCase(1, 2, ExpectedResult = 3)]
        [TestCase(-1, -2, ExpectedResult = -3)]
        [TestCase(0, 0, ExpectedResult = 0)]
        [TestCase(1.5, 2.5, ExpectedResult = 4)]
        public double Sum_Test(double a, double b)
        {
            return calculator.Sum(a, b);
        }

 
        [TestCase(5, 3, ExpectedResult = 2)]
        [TestCase(-1, -2, ExpectedResult = 1)]
        [TestCase(0, 0, ExpectedResult = 0)]
        [TestCase(2.5, 1.5, ExpectedResult = 1)]
        public double Subtract_Test(double a, double b)
        {
            return calculator.Subtract(a, b);
        }

        [TestCase(2, 3, ExpectedResult = 6)]
        [TestCase(-2, 3, ExpectedResult = -6)]
        [TestCase(0, 5, ExpectedResult = 0)]
        [TestCase(1.5, 2, ExpectedResult = 3)]
        public double Multiply_Test(double a, double b)
        {
            return calculator.Multiply(a, b);
        }


        [TestCase(6, 3, ExpectedResult = 2)]
        [TestCase(-6, 3, ExpectedResult = -2)]
        [TestCase(5, 2, ExpectedResult = 2.5)]
        [TestCase(0, 1, ExpectedResult = 0)]
        public double Divide_Test(double a, double b)
        {
            return calculator.Divide(a, b);
        }

        [Test]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(1, 0));
        }

        [TestCase(2, 3, ExpectedResult = 8)]
        [TestCase(4, 0.5, ExpectedResult = 2)]
        [TestCase(5, 0, ExpectedResult = 1)]
        [TestCase(2, -2, ExpectedResult = 0.25)]
        public double Power_Test(double a, double b)
        {
            return calculator.Power(a, b);
        }
    }
}