using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSqlData
{
    public class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Data Source=(local);Initial Catalog=WebAPIData;Integrated Security=True";

            bool flag = true;
            int cId, price, res = 0;
            char answer;
            string pName, desc, url;
            Console.WriteLine("Hi! We're going to fill the table. Are you ready?");
            while (flag)
            {
                Console.WriteLine("Please enter the Id of the Product's category(1-5)");
                cId = int.Parse(Console.ReadLine());
                Console.WriteLine("Please enter the price of the Product");
                price = int.Parse(Console.ReadLine());
                Console.WriteLine("Please enter the name of the Product");
                pName = Console.ReadLine();
                Console.WriteLine("Please describe the Product");
                desc = Console.ReadLine();
                Console.WriteLine("Please give us the product's picture link");
                url = Console.ReadLine();
                res += SqlData.FillTable(cId, pName, desc, price, url, connectionString);
                Console.WriteLine("Thank you! Would you like to continue to the next product? (y/n)");
                answer = Char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine();
                if (answer != 'y')
                    flag = false;
            }
            Console.WriteLine("Wonderfull!" + res + " rows were affected. Let's see our table now!");
            SqlData.Print(connectionString);
        }
    }
}
