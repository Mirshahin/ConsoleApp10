using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class Order
    {
        public istifadechi Customer { get; set; }
        public Product Product { get; set; }

        // Quantity > 0 olmalıdır qaydası
        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Quantity > 0 olmalıdır");
                }
                _quantity = value;
            }
        }

      
        public decimal TotalPrice { get; private set; }
        public Order(istifadechi customer, Product product, int quantity)
        {
            Customer = customer;
            Product = product;
            Quantity = quantity;
            // Qayda: Əgər kifayət qədər stock yoxdursa
            if (Quantity > Product.Stock)
            {
                throw new Exception("Not enough stock");
            }
            Product.Stock -= Quantity;
            TotalPrice = Product.Price * Quantity;
        }
    }
}
