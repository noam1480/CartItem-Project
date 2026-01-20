using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CartItem_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CartItem c1 = new CartItem("pencil", 2, 3);
            CartItem c2 = new CartItem("pen", 3, 10);
            CartItem c3 = new CartItem("tabel", 1, 100);
            CartItem c4 = new CartItem("chair", 1, 50);
            CartItem c5 = new CartItem("pc", 1, 1000);
            CartItem c6 = new CartItem("tie", 3, 30);
            CartItem c7 = new CartItem("shirt", 5, 20);
            CartItem c8 = new CartItem("pants", 3, 15);
            CartItem c9 = new CartItem("tipecks", 1, 10);

            Console.WriteLine("=========");

            ShoppingCart cart1 = new ShoppingCart();
            cart1.insert(c1);
            cart1.insert(c2);
            cart1.insert(c3);

            Console.WriteLine(cart1);
            Console.WriteLine(cart1.Average());
            Console.WriteLine(cart1.Total());

            ShoppingCart cart2 = new ShoppingCart();
            cart2.insert(c4);
            cart2.insert(c5);
            cart2.insert(c6);

            ShoppingCart cart3 = new ShoppingCart();
            cart3.insert(c7);
            cart3.insert(c8);
            cart3.insert(c9);

            ShoppingCart[] carts = new ShoppingCart[3];
            carts[0] = cart1;
            carts[1] = cart2;
            carts[2] = cart3;

            Console.WriteLine("========");

            PrintExpensive(carts, 100);


        }
        public static void PrintExpensive(ShoppingCart[] carts, double sum)
        {
            for (int i = 0; i < carts.Length; i++)
            {
                if (carts[i].Total() > sum)
                    Console.WriteLine(carts[i]);
            }
        }
    }
}
