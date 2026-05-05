using System;

namespace CityTourApp
{
    public class CityTour : Excursion
    {
        private string transport;
        private bool meal;
        private bool hasGuide;
        private const int busPrice = 100;
        private const int mealPrice = 150;
        private const int guidePricePercent = 20; // 20%

        public string Transport 
        { 
            get { return transport; }
            set 
            { 
                transport = value;
                UpdateDuration();
                UpdatePrice();
            }
        }
        
        public bool Meal 
        { 
            get { return meal; }
            set 
            { 
                meal = value;
                UpdateDuration();
                UpdatePrice();
            }
        }
        
        public bool HasGuide
        {
            get { return hasGuide; }
            set
            {
                hasGuide = value;
                UpdateDuration();
                UpdatePrice();
            }
        }

        public CityTour(string name, int price, int duration, string transport, bool meal)
            : base(name, price, duration)
        {
            this.transport = transport;
            this.meal = meal;
            this.hasGuide = false;
            UpdateDuration();
            UpdatePrice();
        }

        public CityTour(string name, int price)
            : base(name, price, 2)
        {
            this.transport = "пешая";
            this.meal = false;
            this.hasGuide = false;
            UpdateDuration();
            UpdatePrice();
        }

        public CityTour(CityTour other, string newTransport)
            : base(other.name + " (копия)", other.price, other.duration)
        {
            this.transport = newTransport;
            this.meal = other.meal;
            this.hasGuide = other.hasGuide;
            UpdateDuration();
            UpdatePrice();
        }

        public void UpdateDuration()
        {
            duration = baseDuration;
            
            if (hasGuide)
                duration += 2;
            
            if (transport == "автобус")
                duration += 1;
            
            if (meal)
                duration += 1;
        }

        public void UpdatePrice()
        {
            // Начинаем с базовой цены
            int tempPrice = basePrice;
            
            // Сначала добавляем фиксированные наценки (автобус, обед)
            if (transport == "автобус")
                tempPrice += busPrice;
            
            if (meal)
                tempPrice += mealPrice;
            
            // Затем применяем процентную наценку (гид) к уже увеличенной цене
            if (hasGuide)
            {
                price = tempPrice + (tempPrice * guidePricePercent / 100);
            }
            else
            {
                price = tempPrice;
            }
        }

        public override void Show()
        {
            Console.Write($"ГОРОД: {name}, {price} руб, {duration}ч, транспорт: {transport}");
            if (meal) Console.Write(", обед");
            if (hasGuide) Console.Write(", ГИД");
            Console.WriteLine();
        }

        public override int GetPrice(int people)
        {
            if (!CanBook(people))
            {
                Console.WriteLine($"Ошибка: нельзя забронировать на {people} человек");
                return 0;
            }
            
            return price * people;
        }

        public string GetRoute()
        {
            if (name.Contains("Москва"))
                return "Красная площадь - Кремль - Арбат";
            else if (name.Contains("Питер") || name.Contains("Санкт-Петербург"))
                return "Дворцовая площадь - Эрмитаж - Невский проспект";
            return "Стандартный маршрут";
        }

        public bool NeedsBus() => transport == "автобус";
        public string GetTransportType() => transport;
        public bool HasMeal() => meal;
        public bool GetHasGuide() => hasGuide;
    }
}