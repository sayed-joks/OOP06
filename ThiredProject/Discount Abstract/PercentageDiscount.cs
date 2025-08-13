using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThiredProject.DiscountAbstract
{
    internal class PercentageDiscount : Discount
    {
        private decimal percentage;
        public PercentageDiscount(decimal percentage)
        {
            Name = "Percentage Discount";
            this.percentage = percentage;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (percentage / 100);
        }
    }
}
