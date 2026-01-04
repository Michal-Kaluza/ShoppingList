using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public double Quantity { get; set; } = 1;
        public string Unit { get; set; } = "szt.";
        public bool IsBought { get; set; } = false;
    }
}
