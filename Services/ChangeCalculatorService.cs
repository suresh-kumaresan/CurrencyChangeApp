using CurrencyChangeApp.Models;


namespace CurrencyChangeApp.Services
{
    public class ChangeCalculatorService
    {
        private readonly Dictionary<int, string> denominations =
            new Dictionary<int, string>
        {
            {2000, "£20"},
            {1000, "£10"},
            {500,  "£5"},
            {200,  "£2"},
            {100,  "£1"},
            {50,   "50p"},
            {20,   "20p"},
            {10,   "10p"},
            {5,    "5p"},
            {2,    "2p"},
            {1,    "1p"}
        };

        public List<CurrencyChange> CalculateChange(
            int paidAmount,
            int productPrice)
        {
            List<CurrencyChange> result =
                new List<CurrencyChange>();

            int change =
                paidAmount - productPrice;

            if (change <= 0)
                return result;

            foreach (var item in denominations)
            {
                int count =
                    change / item.Key;

                if (count > 0)
                {
                    result.Add(
                        new CurrencyChange
                        {
                            Denomination = item.Value,

                            Quantity = count,

                            ValueInPence =
                                item.Key * count
                        });

                    change =
                        change % item.Key;
                }
            }

            return result;
        }

    }
}