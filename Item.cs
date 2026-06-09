using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targil6._1_GayaAndElla_
{
    internal class Item
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }

        public Item(int code, string nameItem, string description, int price)
        {
            Code = code;
            Name = nameItem;
            Description = description;
            Price = price;
        }

        public override string ToString()
        {
            return $"Code: {Code}, Name: {Name}, Description: {Description}, Price: {Price}";
        }
    }
}