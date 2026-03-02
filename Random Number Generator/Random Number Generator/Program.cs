using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Random_Number_Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int otp;
            Random random = new Random();
            otp = random.Next(100000, 999999);
            Console.WriteLine(otp);
        }
    }
}
