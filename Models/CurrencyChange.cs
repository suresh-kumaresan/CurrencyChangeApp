using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyChangeApp.Models
{
    public class CurrencyChange
    {
        public string Denomination { get; set; }

        public int Quantity { get; set; }

        public int ValueInPence { get; set; }
    }
}
