using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targil6._1_GayaAndElla_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DBConnection DB = new DBConnection();
            Console.WriteLine(DB.ReadItemsTable());
            

            

        }
    }
}
