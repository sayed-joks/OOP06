using ThiredProject.DiscountAbstract;
using ThiredProject.UserAbstarct;

namespace ThiredProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter user type (Regular, Premium, Guest): ");
            string userType = Console.ReadLine().Trim().ToLower();
            User user;
            switch (userType)
            {
                case "regular":
                    user = new RegularUser();
                    break;
                case "premium":
                    user = new PremiumUser();
                    break;
                case "guest":
                    user = new GuestUser();
                    break;
                default:
                    Console.WriteLine("Invalid user type.");
                    return;
            }
            Console.Write("Enter product price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Discount discount = user.GetDiscount();
            decimal discountAmount = discount != null ? discount.CalculateDiscount(price, quantity) : 0;
            decimal finalPrice = (price * quantity) - discountAmount;

            Console.WriteLine( userType);
            Console.WriteLine(price * quantity);
            Console.WriteLine((discount != null ? discount.Name : "No Discount"));
            Console.WriteLine(discountAmount);
            Console.WriteLine(finalPrice);
        }
    }
}
