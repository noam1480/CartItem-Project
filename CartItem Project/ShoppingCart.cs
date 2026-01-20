using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CartItem_Project
{
    class ShoppingCart
    {
        private CartItem[] itemArr;
        private int count;

        public ShoppingCart()
        {
            this.itemArr = new CartItem[100];
            this.count = 0;
        }
        public double Average()
        {
            double total = 0;
            for (int i = 0; i< count; i++)
            {
                total += this.itemArr[i].TotalPrice();
            }
            return total/count;
        }
        public double Total()
        {
            double sum = 0;
            for(int i = 0;i<this.count;i++)
            {
                sum+=itemArr[i].TotalPrice();
            }
            return sum;
        }
        public CartItem[] ItemsAboveAvg()
        {
            double avg = this.Average();
            CartItem[] itemsAboveAvg =new CartItem[this.count];
            int idx =0;
            for (int i = 0; i<avg; i++)
            {
                if (this.itemArr[i].TotalPrice() > avg)
                {
                    itemsAboveAvg[idx] = new CartItem(this.itemArr[i]);
                    idx++;
                }
            }
            return itemsAboveAvg;
        }

        public bool insert (CartItem cartitem)
        {

            if (this.count == 100)
                return false;
            CartItem cartFonud = FindByName(cartitem);
            if (FindByName(cartitem) == null)
            {
                this.itemArr[count] = cartitem;
                count++;
            }
            else
            {
                cartitem.SetQuantity(cartFonud.GetQuantity() +cartitem.GetQuantity());
            }
            return true;

        }
        public CartItem FindByName (CartItem cartitem)
        {
           for (int i = 0; i < count; i++)
            {
                if(this.itemArr[i].GetProductName() == cartitem.GetProductName())
                    return this.itemArr[i];
                
            }
           return null;
        }
        public override string ToString()
        {
            string str="";
            for(int i = 0; i < this.count;i++)
            {
                str+=this.itemArr[i].ToString()+"\n";
            }
            return str;
        }
    }
}
