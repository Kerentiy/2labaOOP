using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;

namespace CityTourApp
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=CityTourDB.sqlite";

        public DatabaseHelper()
        {
            try
            {
                InitializeDatabase();
            }
            catch (Exception ex)
            {
                File.WriteAllText("error.txt", ex.Message);
            }
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                // Таблица 1: CityTours
                string createCityToursTable = @"
                    CREATE TABLE IF NOT EXISTS CityTours (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        Price INTEGER NOT NULL,
                        Duration INTEGER NOT NULL,
                        BasePrice INTEGER NOT NULL,
                        BaseDuration INTEGER NOT NULL,
                        Transport TEXT NOT NULL,
                        Meal INTEGER NOT NULL,
                        HasGuide INTEGER NOT NULL
                    );";
                
                using (var command = new SqliteCommand(createCityToursTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                
                // Таблица 2: MuseumTours
                string createMuseumToursTable = @"
                    CREATE TABLE IF NOT EXISTS MuseumTours (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        Price INTEGER NOT NULL,
                        Duration INTEGER NOT NULL,
                        BasePrice INTEGER NOT NULL,
                        BaseDuration INTEGER NOT NULL,
                        Museum TEXT NOT NULL,
                        GuideLang TEXT NOT NULL,
                        Audio INTEGER NOT NULL,
                        ExpertGuide INTEGER NOT NULL
                    );";
                
                using (var command = new SqliteCommand(createMuseumToursTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                
                // Таблица 3: MealTours (те, кто взял обед)
                string createMealToursTable = @"
                    CREATE TABLE IF NOT EXISTS MealTours (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        Price INTEGER NOT NULL,
                        Duration INTEGER NOT NULL,
                        BasePrice INTEGER NOT NULL,
                        BaseDuration INTEGER NOT NULL,
                        Transport TEXT NOT NULL,
                        HasGuide INTEGER NOT NULL
                    );";
                
                using (var command = new SqliteCommand(createMealToursTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // ==================== CityTour METHODS ====================
        
        public List<CityTour> GetAllCityTours()
        {
            var tours = new List<CityTour>();
            
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string select = "SELECT * FROM CityTours";
                using (var command = new SqliteCommand(select, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader.GetString(reader.GetOrdinal("Name"));
                        int price = reader.GetInt32(reader.GetOrdinal("Price"));
                        int duration = reader.GetInt32(reader.GetOrdinal("Duration"));
                        int basePrice = reader.GetInt32(reader.GetOrdinal("BasePrice"));
                        int baseDuration = reader.GetInt32(reader.GetOrdinal("BaseDuration"));
                        string transport = reader.GetString(reader.GetOrdinal("Transport"));
                        bool meal = reader.GetInt32(reader.GetOrdinal("Meal")) == 1;
                        bool hasGuide = reader.GetInt32(reader.GetOrdinal("HasGuide")) == 1;
                        
                        var tour = new CityTour(name, price, duration, transport, meal);
                        tour.BasePrice = basePrice;
                        tour.BaseDuration = baseDuration;
                        tour.HasGuide = hasGuide;
                        tours.Add(tour);
                    }
                }
            }
            
            return tours;
        }
        
        public void AddCityTour(CityTour tour)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string insert = @"
                    INSERT INTO CityTours (Name, Price, Duration, BasePrice, BaseDuration, Transport, Meal, HasGuide)
                    VALUES (@name, @price, @duration, @basePrice, @baseDuration, @transport, @meal, @hasGuide)";
                
                using (var command = new SqliteCommand(insert, connection))
                {
                    command.Parameters.AddWithValue("@name", tour.Name);
                    command.Parameters.AddWithValue("@price", tour.Price);
                    command.Parameters.AddWithValue("@duration", tour.Duration);
                    command.Parameters.AddWithValue("@basePrice", tour.BasePrice);
                    command.Parameters.AddWithValue("@baseDuration", tour.BaseDuration);
                    command.Parameters.AddWithValue("@transport", tour.Transport);
                    command.Parameters.AddWithValue("@meal", tour.Meal ? 1 : 0);
                    command.Parameters.AddWithValue("@hasGuide", tour.HasGuide ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
            
            // Если есть обед, добавляем также в таблицу MealTours
            if (tour.Meal)
            {
                AddMealTour(tour);
            }
        }
        
        public void UpdateCityTour(string oldName, CityTour updatedTour)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string update = @"
                    UPDATE CityTours 
                    SET Name = @name, Price = @price, Duration = @duration, 
                        BasePrice = @basePrice, BaseDuration = @baseDuration,
                        Transport = @transport, Meal = @meal, HasGuide = @hasGuide
                    WHERE Name = @oldName";
                
                using (var command = new SqliteCommand(update, connection))
                {
                    command.Parameters.AddWithValue("@name", updatedTour.Name);
                    command.Parameters.AddWithValue("@price", updatedTour.Price);
                    command.Parameters.AddWithValue("@duration", updatedTour.Duration);
                    command.Parameters.AddWithValue("@basePrice", updatedTour.BasePrice);
                    command.Parameters.AddWithValue("@baseDuration", updatedTour.BaseDuration);
                    command.Parameters.AddWithValue("@transport", updatedTour.Transport);
                    command.Parameters.AddWithValue("@meal", updatedTour.Meal ? 1 : 0);
                    command.Parameters.AddWithValue("@hasGuide", updatedTour.HasGuide ? 1 : 0);
                    command.Parameters.AddWithValue("@oldName", oldName);
                    command.ExecuteNonQuery();
                }
            }
            
            // Обновляем в таблице MealTours
            if (updatedTour.Meal)
            {
                AddMealTour(updatedTour);
            }
            else
            {
                DeleteMealTour(updatedTour.Name);
            }
        }
        
        public void DeleteCityTour(string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string delete = "DELETE FROM CityTours WHERE Name = @name";
                using (var command = new SqliteCommand(delete, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.ExecuteNonQuery();
                }
            }
            
            // Удаляем из MealTours если есть
            DeleteMealTour(name);
        }
        
        public List<MuseumTour> GetAllMuseumTours()
        {
            var tours = new List<MuseumTour>();
            
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string select = "SELECT * FROM MuseumTours";
                using (var command = new SqliteCommand(select, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader.GetString(reader.GetOrdinal("Name"));
                        int price = reader.GetInt32(reader.GetOrdinal("Price"));
                        int duration = reader.GetInt32(reader.GetOrdinal("Duration"));
                        int basePrice = reader.GetInt32(reader.GetOrdinal("BasePrice"));
                        int baseDuration = reader.GetInt32(reader.GetOrdinal("BaseDuration"));
                        string museum = reader.GetString(reader.GetOrdinal("Museum"));
                        string guide = reader.GetString(reader.GetOrdinal("GuideLang"));
                        bool audio = reader.GetInt32(reader.GetOrdinal("Audio")) == 1;
                        bool expertGuide = reader.GetInt32(reader.GetOrdinal("ExpertGuide")) == 1;
                        
                        var tour = new MuseumTour(name, price, duration, museum, guide, audio);
                        tour.BasePrice = basePrice;
                        tour.BaseDuration = baseDuration;
                        tour.ExpertGuide = expertGuide;
                        tours.Add(tour);
                    }
                }
            }
            
            return tours;
        }
        
        public void AddMuseumTour(MuseumTour tour)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string insert = @"
                    INSERT INTO MuseumTours (Name, Price, Duration, BasePrice, BaseDuration, Museum, GuideLang, Audio, ExpertGuide)
                    VALUES (@name, @price, @duration, @basePrice, @baseDuration, @museum, @guide, @audio, @expertGuide)";
                
                using (var command = new SqliteCommand(insert, connection))
                {
                    command.Parameters.AddWithValue("@name", tour.Name);
                    command.Parameters.AddWithValue("@price", tour.Price);
                    command.Parameters.AddWithValue("@duration", tour.Duration);
                    command.Parameters.AddWithValue("@basePrice", tour.BasePrice);
                    command.Parameters.AddWithValue("@baseDuration", tour.BaseDuration);
                    command.Parameters.AddWithValue("@museum", tour.Museum);
                    command.Parameters.AddWithValue("@guide", tour.Guide);
                    command.Parameters.AddWithValue("@audio", tour.Audio ? 1 : 0);
                    command.Parameters.AddWithValue("@expertGuide", tour.ExpertGuide ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }
        
        public void UpdateMuseumTour(string oldName, MuseumTour updatedTour)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string update = @"
                    UPDATE MuseumTours 
                    SET Name = @name, Price = @price, Duration = @duration, 
                        BasePrice = @basePrice, BaseDuration = @baseDuration,
                        Museum = @museum, GuideLang = @guide, Audio = @audio, ExpertGuide = @expertGuide
                    WHERE Name = @oldName";
                
                using (var command = new SqliteCommand(update, connection))
                {
                    command.Parameters.AddWithValue("@name", updatedTour.Name);
                    command.Parameters.AddWithValue("@price", updatedTour.Price);
                    command.Parameters.AddWithValue("@duration", updatedTour.Duration);
                    command.Parameters.AddWithValue("@basePrice", updatedTour.BasePrice);
                    command.Parameters.AddWithValue("@baseDuration", updatedTour.BaseDuration);
                    command.Parameters.AddWithValue("@museum", updatedTour.Museum);
                    command.Parameters.AddWithValue("@guide", updatedTour.Guide);
                    command.Parameters.AddWithValue("@audio", updatedTour.Audio ? 1 : 0);
                    command.Parameters.AddWithValue("@expertGuide", updatedTour.ExpertGuide ? 1 : 0);
                    command.Parameters.AddWithValue("@oldName", oldName);
                    command.ExecuteNonQuery();
                }
            }
        }
        
        public void DeleteMuseumTour(string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string delete = "DELETE FROM MuseumTours WHERE Name = @name";
                using (var command = new SqliteCommand(delete, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.ExecuteNonQuery();
                }
            }
        }
        
        public List<CityTour> GetAllMealTours()
        {
            var tours = new List<CityTour>();
            
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string select = "SELECT * FROM MealTours";
                using (var command = new SqliteCommand(select, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader.GetString(reader.GetOrdinal("Name"));
                        int price = reader.GetInt32(reader.GetOrdinal("Price"));
                        int duration = reader.GetInt32(reader.GetOrdinal("Duration"));
                        int basePrice = reader.GetInt32(reader.GetOrdinal("BasePrice"));
                        int baseDuration = reader.GetInt32(reader.GetOrdinal("BaseDuration"));
                        string transport = reader.GetString(reader.GetOrdinal("Transport"));
                        bool hasGuide = reader.GetInt32(reader.GetOrdinal("HasGuide")) == 1;
                        
                        // Для MealTours обед всегда true
                        var tour = new CityTour(name, price, duration, transport, true);
                        tour.BasePrice = basePrice;
                        tour.BaseDuration = baseDuration;
                        tour.HasGuide = hasGuide;
                        tours.Add(tour);
                    }
                }
            }
            
            return tours;
        }
        
        private void AddMealTour(CityTour tour)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                string insert = @"
                    INSERT OR REPLACE INTO MealTours (Name, Price, Duration, BasePrice, BaseDuration, Transport, HasGuide)
                    VALUES (@name, @price, @duration, @basePrice, @baseDuration, @transport, @hasGuide)";
                
                using (var command = new SqliteCommand(insert, connection))
                {
                    command.Parameters.AddWithValue("@name", tour.Name);
                    command.Parameters.AddWithValue("@price", tour.Price);
                    command.Parameters.AddWithValue("@duration", tour.Duration);
                    command.Parameters.AddWithValue("@basePrice", tour.BasePrice);
                    command.Parameters.AddWithValue("@baseDuration", tour.BaseDuration);
                    command.Parameters.AddWithValue("@transport", tour.Transport);
                    command.Parameters.AddWithValue("@hasGuide", tour.HasGuide ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }
        
        private void DeleteMealTour(string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string delete = "DELETE FROM MealTours WHERE Name = @name";
                using (var command = new SqliteCommand(delete, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.ExecuteNonQuery();
                }
            }
        }

        
        public List<Excursion> GetAllExcursions()
        {
            var excursions = new List<Excursion>();
            excursions.AddRange(GetAllCityTours());
            excursions.AddRange(GetAllMuseumTours());
            return excursions;
        }
        
        public void DeleteExcursion(string name)
        {
            DeleteCityTour(name);
            DeleteMuseumTour(name);
            DeleteMealTour(name);
        }
        
        // Получить все экскурсии с обедом
        public List<CityTour> GetToursWithMeal()
        {
            return GetAllMealTours();
        }
    }
}