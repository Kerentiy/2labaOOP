using System;

namespace CityTourApp
{
    public abstract class Excursion
    {
        protected string name;
        protected int price;
        protected int duration;
        protected int baseDuration;
        protected int basePrice;

        public string Name 
        { 
            get { return name; }
            set { name = value; }
        }
        
        public int Price 
        { 
            get { return price; }
            set 
            { 
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: отрицательная цена заменена на 0");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }
        
        public int Duration 
        { 
            get { return duration; }
            set { duration = value; }
        }
        
        public int BaseDuration
        {
            get { return baseDuration; }
            set { baseDuration = value; }
        }
        
        public int BasePrice
        {
            get { return basePrice; }
            set { basePrice = value; }
        }

        public Excursion(string name, int price, int duration)
        {
            this.name = name;
            this.duration = duration;
            this.baseDuration = duration;
            
            if (price < 0)
            {
                Console.WriteLine("Ошибка: отрицательная цена заменена на 0");
                this.price = 0;
                this.basePrice = 0;
            }
            else
            {
                this.price = price;
                this.basePrice = price;
            }
        }

        public abstract void Show();
        public abstract int GetPrice(int people);

        public virtual bool CanBook(int people)
        {
            return people > 0 && people <= 50;
        }

        public int GetBasePrice()
        {
            return basePrice;
        }
    }
}