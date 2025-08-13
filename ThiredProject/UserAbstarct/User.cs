using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThiredProject.DiscountAbstract;
namespace ThiredProject.UserAbstarct
{
    public abstract class User
    {
        public string Name { get; set; }
        public abstract Discount GetDiscount();
    }
}
