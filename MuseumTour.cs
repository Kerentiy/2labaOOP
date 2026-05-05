using System;

namespace CityTourApp
{
    public class MuseumTour : Excursion
    {
        private string museum;
        private string guide;
        private bool audio;
        private bool expertGuide;
        private const int foreignGuide = 80;
        private const int audioPrice = 60;
        private const int expertGuidePrice = 200;

        public string Museum 
        { 
            get { return museum; }
            set { museum = value; }
        }
        
        public string Guide 
        { 
            get { return guide; }
            set 
            { 
                guide = value;
                UpdateDuration();
                UpdatePrice();
            }
        }
        
        public bool Audio 
        { 
            get { return audio; }
            set 
            { 
                audio = value;
                UpdatePrice();
            }
        }
        
        public bool ExpertGuide
        {
            get { return expertGuide; }
            set
            {
                expertGuide = value;
                UpdateDuration();
                UpdatePrice();
            }
        }

        public MuseumTour(string name, int price, int duration, string museum, string guide, bool audio)
            : base(name, price, duration)
        {
            this.museum = museum;
            this.guide = guide;
            this.audio = audio;
            this.expertGuide = false;
            UpdateDuration();
            UpdatePrice();
        }

        public void UpdateDuration()
        {
            duration = baseDuration;
            
            if (expertGuide)
                duration += 2;
            
            if (guide != "русский" && guide != null)
                duration += 1;
        }

        public void UpdatePrice()
        {
            int tempPrice = basePrice;
            
            if (guide != "русский")
                tempPrice += foreignGuide;
            
            if (audio)
                tempPrice += audioPrice;
            
            if (expertGuide)
                tempPrice += expertGuidePrice;
            
            price = tempPrice;
        }

        public override void Show()
        {
            Console.Write($"МУЗЕЙ: {name}, {price} руб, {duration}ч, музей: {museum}, гид: {guide}");
            if (audio) Console.Write(", аудиогид");
            if (expertGuide) Console.Write(", ЭКСПЕРТ-ГИД");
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

        // ==================== ОСНОВНЫЕ МЕТОДЫ MUSEUMTOUR ====================
        
        public bool HasExpertGuide() => expertGuide;
        public string GetGuideLanguage() => guide;
        public string GetMuseumName() => museum;
        public bool HasAudio() => audio;
        public bool RecommendAudio() => audio || guide != "русский";
    }
}