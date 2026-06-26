using CurrencyChangeApp.Services;


namespace CurrencyChangeApp.Tests
{
    public class ChangeCalculatorTests
    {
        private readonly ChangeCalculatorService calculator;

        public ChangeCalculatorTests()
        {
            calculator =
                new ChangeCalculatorService();
        }

        public void RunAllTests()
        {
            Test_Normal_Change();

            Test_Exact_Payment();

            Test_Insufficient_Payment();

            Test_Large_Denomination();

            Test_Small_Coins();

            Console.WriteLine();

            Console.WriteLine(
                "All tests completed.");
        }

        private void Test_Normal_Change()
        {
            // £20 paid
            // Product £5.50
            // Change = £14.50

            var result =
                calculator.CalculateChange(
                    2000,
                    550);

            AssertEqual(
                "£10",
                result[0].Denomination,
                "Normal change denomination");

            AssertEqual(
                1,
                result[0].Quantity,
                "£10 count");

            AssertEqual(
                "£2",
                result[1].Denomination,
                "Second denomination");

            AssertEqual(
                2,
                result[1].Quantity,
                "£2 count");

            AssertEqual(
                "50p",
                result[2].Denomination,
                "Pence denomination");

            AssertEqual(
                1,
                result[2].Quantity,
                "50p count");
        }

        private void Test_Exact_Payment()
        {
            var result =
                calculator.CalculateChange(
                    1000,
                    1000);

            AssertEqual(
                0,
                result.Count,
                "Product Amount and Paid Amount is same, so it should return no change");
        }

        private void Test_Insufficient_Payment()
        {
            var result =
                calculator.CalculateChange(
                    500,
                    700);

            AssertEqual(
                0,
                result.Count,
                "Insufficient payment due to Amount paid is lesser than product price");
        }

        private void Test_Large_Denomination()
        {
            // £50 paid
            // £23.45 product
            // Change = £26.55

            var result =
                calculator.CalculateChange(
                    5000,
                    2345);

            AssertEqual(
                "£20",
                result[0].Denomination,
                "Largest denomination");

            AssertEqual(
                1,
                result[0].Quantity,
                "£20 count");
        }

        private void Test_Small_Coins()
        {
            // £1 paid
            // 41p product
            // Change = 59p

            var result =
                calculator.CalculateChange(
                    100,
                    41);

            AssertEqual(
                "50p",
                result[0].Denomination,
                "50p denomination");

            AssertEqual(
                1,
                result[0].Quantity,
                "50p count");

            AssertEqual(
                "5p",
                result[1].Denomination,
                "5p denomination");
        }

        private void AssertEqual<T>(
            T expected,
            T actual,
            string testName)
        {
            if (!Equals(expected, actual))
            {

                Console.WriteLine(
                    $"FAILED : {testName} " +
                    $"Expected={expected}, Actual={actual}");
            }
            else
            {
                Console.WriteLine(
                    $"PASSED : {testName}" +
                    $"Expected={expected}, Actual={actual}");

            }
        }

    }
}