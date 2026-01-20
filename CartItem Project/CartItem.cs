using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CartItem_Project
{
    class CartItem
    {
        private string productName;
        private int quantity;
        private double unitPrice;

        public CartItem(string productName, int quantity, double uintPrice)
        {
            this.productName = productName;
            this.quantity = quantity;
            this.unitPrice = uintPrice;
        }

        public CartItem(CartItem other)
        {
            this.productName=other.productName;
            this.quantity = other.quantity;
            this.unitPrice = other.unitPrice;
        }

        public double TotalPrice()
        {
            return quantity * unitPrice;
        }

        public override string ToString()
        {
             return this.productName+ " " + this.quantity + " " + this.unitPrice;
        }

        public string GetProductName()
        {
            return this.productName;
        }
        public int GetQuantity()
        {
            return this.quantity;
        }
        public double GetUnitPrice()
        {
            return this.unitPrice;
        }

        public void SetProductName(string productName)
        {
            this.productName = productName;
        }
        public void SetQuantity(int quantity)
        {
            this.quantity = quantity;
        }
        public void SetUnitPrice(double unitPrice)
        {
            this.unitPrice = unitPrice;
        }
    }
}
