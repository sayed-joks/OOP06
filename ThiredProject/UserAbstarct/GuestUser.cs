using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThiredProject.DiscountAbstract;

namespace ThiredProject.UserAbstarct
{
    internal class GuestUser : User
    {
        public override Discount GetDiscount()
        {
            return null; 
        }
    }
}
