using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace overriding_equals_method
{
    public class Customer
    {
        public string FirstName {  get; set; }
        public string LastName { get; set; }

        public override bool Equals(object obj)
        {
            if(obj == null) return false;
            if(!(obj is Customer)) return false;
            return (this.FirstName == ((Customer)obj).FirstName) &&(this.LastName == ((Customer)obj).LastName);
        }

        public override int GetHashCode()
        {
            return FirstName.GetHashCode() ^ LastName.GetHashCode();
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer();
            Customer customer2 = new Customer();
            customer1.FirstName = "Vishali";
            customer1.LastName = "Aravind";
            customer2.FirstName = "Vishali";
            customer2.LastName = "Aravind";

            Console.WriteLine($"customer1 == customer2 :{ customer1 == customer2}");
            Console.WriteLine($"customer1.equals(customer2) : {customer1.Equals(customer2)}");
            Console.WriteLine($"customer1.gethashcode() == customer2.gethashcode() : {customer1.GetHashCode()==customer2.GetHashCode()}");
            Console.ReadKey();

        }
    }
}
