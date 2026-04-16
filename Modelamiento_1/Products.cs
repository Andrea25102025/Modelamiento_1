using Modelamiento_1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelamiento_1
{
    internal class Products
    {
        private int id;
        private string name;
        private double price;
        private int amount;

        public Products(int id, string name, double precio, int amount)
        {
            this.id = id;
            this.name = name;
            this.price = precio;
            this.amount = amount;
        }
        public Products()
        {
            this.id = 0;
            this.name = "A";
            this.price = 0;
           
            this.amount = 0;
        }
        public int Id
        {
            get {
                if(this.id> 0)
                    return this.id;
                return 0;
            }
                
            set { if(value>0 )this.id = value; }
        } 
        public string Name
        {
            get { return this.name; }
            set { this.name=value;}
        }
        public double Price
        {
            get {
                if (this.price > 0) return price;
                return 0;
            }
            set { 
                if(value > 0) this.price = value;
            }
        }
        public int Amount
        {
            get { 
                if (this.amount > 0) 
                    return amount;
                        return 0;
            }
            set { 
                if(value>0) this.amount= value;
            }
        }
        public double CalculatePrice()
        {
            return this.price * this.amount;

        }
        public double CalculateIva()
        {
            return this.CalculatePrice() * 0.15;
        }
        public double CalculatePriceFinal()
        {
            return this.CalculatePrice() + this.CalculateIva();
        }
    }
}
//internal class Products
