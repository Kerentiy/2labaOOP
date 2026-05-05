using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CityTourApp
{
    public class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private ListBox listBoxTours;
        private Button btnLoadData;
        private Button btnAddCityTour;
        private Button btnAddMuseumTour;
        private Button btnDeleteTour;
        private Button btnEditTour;
        private Button btnCalculatePrice;
        private Button btnShowDetails;
        private TextBox txtPeopleCount;
        private RichTextBox rtbResult;
        private ComboBox cmbFilter;
        
        // Кнопки для CityTour
        private Button btnCityRoute;
        private Button btnCityTransport;
        private Button btnCityMeal;
        private Button btnCityBus;
        private Button btnCityGuide;
        
        // Кнопки для MuseumTour (только существующие методы)
        private Button btnMuseumName;
        private Button btnMuseumGuideLang;
        private Button btnMuseumAudio;
        private Button btnMuseumExpert;
        private Button btnMuseumRecommend;
        
        public MainForm()
        {
            dbHelper = new DatabaseHelper();
            InitializeComponents();
            LoadTours();
        }
        
        private void InitializeComponents()
        {
            this.Text = "City Tour Manager";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            
            // Заголовок
            var lblTitle = new Label
            {
                Text = "Управление экскурсиями",
                Location = new Point(20, 10),
                Size = new Size(300, 30),
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            
            // ListBox
            listBoxTours = new ListBox
            {
                Location = new Point(20, 50),
                Size = new Size(550, 450),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            listBoxTours.SelectedIndexChanged += ListBoxTours_SelectedIndexChanged;
            
            // Фильтр
            var lblFilter = new Label { Text = "Фильтр:", Location = new Point(20, 510), Size = new Size(50, 25) };
            cmbFilter = new ComboBox
            {
                Location = new Point(80, 510),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilter.Items.AddRange(new object[] { "Все", "CityTour", "MuseumTour" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadTours();
            
            // ==================== ПЕРВАЯ КОЛОНКА КНОПОК (600) ====================
            
            btnLoadData = CreateButton("Обновить", 600, 50);
            btnLoadData.Click += BtnLoadData_Click;
            
            btnAddCityTour = CreateButton("Добавить CityTour", 600, 90);
            btnAddCityTour.Click += BtnAddCityTour_Click;
            
            btnAddMuseumTour = CreateButton("Добавить MuseumTour", 600, 130);
            btnAddMuseumTour.Click += BtnAddMuseumTour_Click;
            
            btnEditTour = CreateButton("Редактировать", 600, 170);
            btnEditTour.Click += BtnEditTour_Click;
            
            btnDeleteTour = CreateButton("Удалить", 600, 210);
            btnDeleteTour.Click += BtnDeleteTour_Click;
            
            // Расчет цены
            var lblPeople = new Label { Text = "Кол-во человек:", Location = new Point(600, 260), Size = new Size(100, 25) };
            txtPeopleCount = new TextBox { Location = new Point(710, 260), Size = new Size(60, 25), Text = "2" };
            
            btnCalculatePrice = CreateButton("Рассчитать цену", 600, 300);
            btnCalculatePrice.Click += BtnCalculatePrice_Click;
            
            btnShowDetails = CreateButton("Детали экскурсии", 600, 340);
            btnShowDetails.Click += BtnShowDetails_Click;
            
            // ==================== ВТОРАЯ КОЛОНКА КНОПОК (780) - CITY TOUR ====================
            
            var lblCityTitle = new Label
            {
                Text = "═══ МЕТОДЫ CITY TOUR ═══",
                Location = new Point(780, 50),
                Size = new Size(180, 25),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            
            btnCityRoute = CreateButton("Маршрут", 780, 90);
            btnCityRoute.Click += BtnCityRoute_Click;
            
            btnCityTransport = CreateButton("Тип транспорта", 780, 130);
            btnCityTransport.Click += BtnCityTransport_Click;
            
            btnCityMeal = CreateButton("Наличие обеда", 780, 170);
            btnCityMeal.Click += BtnCityMeal_Click;
            
            btnCityBus = CreateButton("Нужен автобус?", 780, 210);
            btnCityBus.Click += BtnCityBus_Click;
            
            btnCityGuide = CreateButton("Наличие гида", 780, 250);
            btnCityGuide.Click += BtnCityGuide_Click;
            
            // ==================== ТРЕТЬЯ КОЛОНКА КНОПОК (960) - MUSEUM TOUR ====================
            
            var lblMuseumTitle = new Label
            {
                Text = "═══ МЕТОДЫ MUSEUM TOUR ═══",
                Location = new Point(960, 50),
                Size = new Size(190, 25),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };
            
            btnMuseumName = CreateButton("Название музея", 960, 90);
            btnMuseumName.Click += BtnMuseumName_Click;
            
            btnMuseumGuideLang = CreateButton("Язык гида", 960, 130);
            btnMuseumGuideLang.Click += BtnMuseumGuideLang_Click;
            
            btnMuseumAudio = CreateButton("Наличие аудиогида", 960, 170);
            btnMuseumAudio.Click += BtnMuseumAudio_Click;
            
            btnMuseumExpert = CreateButton("Эксперт-гид", 960, 210);
            btnMuseumExpert.Click += BtnMuseumExpert_Click;
            
            btnMuseumRecommend = CreateButton("Рекомендация аудио", 960, 250);
            btnMuseumRecommend.Click += BtnMuseumRecommend_Click;
            
            // Область результатов
            var lblResultTitle = new Label 
            { 
                Text = "Результат:", 
                Location = new Point(20, 550), 
                Size = new Size(100, 25), 
                Font = new Font("Arial", 10, FontStyle.Bold) 
            };
            
            rtbResult = new RichTextBox
            {
                Location = new Point(20, 580),
                Size = new Size(560, 130),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightCyan,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            
            // Добавляем все контролы
            this.Controls.Add(lblTitle);
            this.Controls.Add(listBoxTours);
            this.Controls.Add(lblFilter);
            this.Controls.Add(cmbFilter);
            
            // Первая колонка
            this.Controls.Add(btnLoadData);
            this.Controls.Add(btnAddCityTour);
            this.Controls.Add(btnAddMuseumTour);
            this.Controls.Add(btnEditTour);
            this.Controls.Add(btnDeleteTour);
            this.Controls.Add(lblPeople);
            this.Controls.Add(txtPeopleCount);
            this.Controls.Add(btnCalculatePrice);
            this.Controls.Add(btnShowDetails);
            
            // Вторая колонка - CityTour
            this.Controls.Add(lblCityTitle);
            this.Controls.Add(btnCityRoute);
            this.Controls.Add(btnCityTransport);
            this.Controls.Add(btnCityMeal);
            this.Controls.Add(btnCityBus);
            this.Controls.Add(btnCityGuide);
            
            // Третья колонка - MuseumTour
            this.Controls.Add(lblMuseumTitle);
            this.Controls.Add(btnMuseumName);
            this.Controls.Add(btnMuseumGuideLang);
            this.Controls.Add(btnMuseumAudio);
            this.Controls.Add(btnMuseumExpert);
            this.Controls.Add(btnMuseumRecommend);
            
            // Результаты
            this.Controls.Add(lblResultTitle);
            this.Controls.Add(rtbResult);
        }
        
        private Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9)
            };
        }
        
        private void LoadTours()
        {
            listBoxTours.Items.Clear();
            var tours = dbHelper.GetAllExcursions();
            
            if (cmbFilter.SelectedItem.ToString() != "Все")
            {
                string selectedType = cmbFilter.SelectedItem.ToString();
                tours = tours.Where(t =>
                    (selectedType == "CityTour" && t is CityTour) ||
                    (selectedType == "MuseumTour" && t is MuseumTour)
                ).ToList();
            }
            
            foreach (var tour in tours)
            {
                string displayText = "";
                if (tour is CityTour ct)
                {
                    displayText = $"[ГОРОД] {ct.Name} | {ct.Price} руб | {ct.Duration}ч | Транспорт: {ct.Transport} | Обед: {(ct.Meal ? "да" : "нет")} | Гид: {(ct.HasGuide ? "да" : "нет")}";
                }
                else if (tour is MuseumTour mt)
                {
                    displayText = $"[МУЗЕЙ] {mt.Name} | {mt.Price} руб | {mt.Duration}ч | Музей: {mt.Museum} | Гид: {mt.Guide} | Аудио: {(mt.Audio ? "да" : "нет")} | Эксперт: {(mt.ExpertGuide ? "да" : "нет")}";
                }
                listBoxTours.Items.Add(displayText);
            }
            
            if (listBoxTours.Items.Count > 0)
                listBoxTours.SelectedIndex = 0;
        }
        
        private Excursion GetSelectedTour()
        {
            if (listBoxTours.SelectedItem == null)
                return null;
            
            string selectedText = listBoxTours.SelectedItem.ToString();
            string tourName = "";
            if (selectedText.Contains("[ГОРОД]"))
            {
                tourName = selectedText.Split('|')[0].Replace("[ГОРОД]", "").Trim();
            }
            else if (selectedText.Contains("[МУЗЕЙ]"))
            {
                tourName = selectedText.Split('|')[0].Replace("[МУЗЕЙ]", "").Trim();
            }
            
            var tours = dbHelper.GetAllExcursions();
            return tours.FirstOrDefault(t => t.Name == tourName);
        }
        
        private CityTour GetSelectedCityTour()
        {
            var tour = GetSelectedTour();
            if (tour is CityTour cityTour)
                return cityTour;
            return null;
        }
        
        private MuseumTour GetSelectedMuseumTour()
        {
            var tour = GetSelectedTour();
            if (tour is MuseumTour museumTour)
                return museumTour;
            return null;
        }
        
        // ==================== ОСНОВНЫЕ МЕТОДЫ ====================
        
        private void BtnLoadData_Click(object sender, EventArgs e)
        {
            LoadTours();
            rtbResult.Text = "Список экскурсий обновлен";
        }
        
        private void BtnAddCityTour_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new AddEditCityTourForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var tour = new CityTour(form.TourName, form.TourPrice, form.TourDuration, 
                        form.Transport, form.Meal);
                    tour.HasGuide = form.HasGuide;
                    dbHelper.AddCityTour(tour);
                    LoadTours();
                    rtbResult.Text = $"CityTour '{tour.Name}' добавлен! Цена: {tour.Price} руб/чел, Длит: {tour.Duration} ч";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
        
        private void BtnAddMuseumTour_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new AddEditMuseumTourForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var tour = new MuseumTour(form.TourName, form.TourPrice, form.TourDuration,
                        form.Museum, form.Guide, form.Audio);
                    tour.ExpertGuide = form.ExpertGuide;
                    dbHelper.AddMuseumTour(tour);
                    LoadTours();
                    rtbResult.Text = $"MuseumTour '{tour.Name}' добавлен! Цена: {tour.Price} руб/чел, Длит: {tour.Duration} ч";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
        
        private void BtnEditTour_Click(object sender, EventArgs e)
        {
            var tour = GetSelectedTour();
            if (tour is CityTour cityTour)
            {
                var form = new AddEditCityTourForm(cityTour);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var updatedTour = new CityTour(form.TourName, form.TourPrice, form.TourDuration, 
                        form.Transport, form.Meal);
                    updatedTour.HasGuide = form.HasGuide;
                    dbHelper.UpdateCityTour(cityTour.Name, updatedTour);
                    LoadTours();
                    rtbResult.Text = $"CityTour обновлен! Новое название: {updatedTour.Name}";
                }
            }
            else if (tour is MuseumTour museumTour)
            {
                var form = new AddEditMuseumTourForm(museumTour);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var updatedTour = new MuseumTour(form.TourName, form.TourPrice, form.TourDuration,
                        form.Museum, form.Guide, form.Audio);
                    updatedTour.ExpertGuide = form.ExpertGuide;
                    dbHelper.UpdateMuseumTour(museumTour.Name, updatedTour);
                    LoadTours();
                    rtbResult.Text = $"MuseumTour обновлен! Новое название: {updatedTour.Name}";
                }
            }
        }
        
        private void BtnDeleteTour_Click(object sender, EventArgs e)
        {
            var tour = GetSelectedTour();
            if (tour != null)
            {
                var result = MessageBox.Show($"Удалить '{tour.Name}'?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    dbHelper.DeleteExcursion(tour.Name);
                    LoadTours();
                    rtbResult.Text = $"Экскурсия '{tour.Name}' удалена";
                }
            }
        }
        
        private void BtnCalculatePrice_Click(object sender, EventArgs e)
        {
            var tour = GetSelectedTour();
            if (tour != null && int.TryParse(txtPeopleCount.Text, out int people) && people > 0)
            {
                int price = tour.GetPrice(people);
                rtbResult.Text = $"РАСЧЕТ СТОИМОСТИ:\n\n" +
                                $"Экскурсия: {tour.Name}\n" +
                                $"Количество: {people} чел\n" +
                                $"Цена за чел: {tour.Price} руб\n" +
                                $"ИТОГО: {price} руб\n" +
                                $"Длительность: {tour.Duration} ч";
            }
        }
        
        private void BtnShowDetails_Click(object sender, EventArgs e)
        {
            var tour = GetSelectedTour();
            if (tour is CityTour ct)
            {
                rtbResult.Text = $"ДЕТАЛИ CITYTOUR:\n\n" +
                                $"Название: {ct.Name}\n" +
                                $"Маршрут: {ct.GetRoute()}\n" +
                                $"Транспорт: {ct.GetTransportType()}\n" +
                                $"Обед: {(ct.HasMeal() ? "да" : "нет")}\n" +
                                $"Гид: {(ct.GetHasGuide() ? "да" : "нет")}\n" +
                                $"Цена: {ct.Price} руб\n" +
                                $"Длительность: {ct.Duration} ч";
            }
            else if (tour is MuseumTour mt)
            {
                rtbResult.Text = $"ДЕТАЛИ MUSEUMTOUR:\n\n" +
                                $"Название: {mt.Name}\n" +
                                $"Музей: {mt.GetMuseumName()}\n" +
                                $"Язык гида: {mt.GetGuideLanguage()}\n" +
                                $"Аудиогид: {(mt.HasAudio() ? "да" : "нет")}\n" +
                                $"Эксперт-гид: {(mt.HasExpertGuide() ? "да" : "нет")}\n" +
                                $"Рекомендация аудио: {(mt.RecommendAudio() ? "да" : "нет")}\n" +
                                $"Цена: {mt.Price} руб\n" +
                                $"Длительность: {mt.Duration} ч";
            }
        }
        
        // ==================== CITYTOUR МЕТОДЫ ====================
        
        private void BtnCityRoute_Click(object sender, EventArgs e)
        {
            var ct = GetSelectedCityTour();
            if (ct != null)
                rtbResult.Text = $"МАРШРУТ:\n\n{ct.GetRoute()}";
            else
                MessageBox.Show("Выберите CityTour!");
        }
        
        private void BtnCityTransport_Click(object sender, EventArgs e)
        {
            var ct = GetSelectedCityTour();
            if (ct != null)
                rtbResult.Text = $"ТИП ТРАНСПОРТА:\n\n{ct.GetTransportType()}";
            else
                MessageBox.Show("Выберите CityTour!");
        }
        
        private void BtnCityMeal_Click(object sender, EventArgs e)
        {
            var ct = GetSelectedCityTour();
            if (ct != null)
                rtbResult.Text = $"НАЛИЧИЕ ОБЕДА:\n\n{(ct.HasMeal() ? "Обед включен" : "Обед не включен")}";
            else
                MessageBox.Show("Выберите CityTour!");
        }
        
        private void BtnCityBus_Click(object sender, EventArgs e)
        {
            var ct = GetSelectedCityTour();
            if (ct != null)
                rtbResult.Text = $"НУЖЕН АВТОБУС:\n\n{(ct.NeedsBus() ? "Да, нужен автобус" : "Нет, автобус не нужен")}";
            else
                MessageBox.Show("Выберите CityTour!");
        }
        
        private void BtnCityGuide_Click(object sender, EventArgs e)
        {
            var ct = GetSelectedCityTour();
            if (ct != null)
                rtbResult.Text = $"НАЛИЧИЕ ГИДА:\n\n{(ct.GetHasGuide() ? "Гид включен (+2 часа)" : "Гид не включен")}";
            else
                MessageBox.Show("Выберите CityTour!");
        }
        
        // ==================== MUSEUMTOUR МЕТОДЫ (ТОЛЬКО СУЩЕСТВУЮЩИЕ) ====================
        
        private void BtnMuseumName_Click(object sender, EventArgs e)
        {
            var mt = GetSelectedMuseumTour();
            if (mt != null)
                rtbResult.Text = $"НАЗВАНИЕ МУЗЕЯ:\n\n{mt.GetMuseumName()}";
            else
                MessageBox.Show("Выберите MuseumTour!");
        }
        
        private void BtnMuseumGuideLang_Click(object sender, EventArgs e)
        {
            var mt = GetSelectedMuseumTour();
            if (mt != null)
                rtbResult.Text = $"ЯЗЫК ГИДА:\n\n{mt.GetGuideLanguage()}";
            else
                MessageBox.Show("Выберите MuseumTour!");
        }
        
        private void BtnMuseumAudio_Click(object sender, EventArgs e)
        {
            var mt = GetSelectedMuseumTour();
            if (mt != null)
                rtbResult.Text = $"НАЛИЧИЕ АУДИОГИДА:\n\n{(mt.HasAudio() ? "Аудиогид есть" : "Аудиогида нет")}";
            else
                MessageBox.Show("Выберите MuseumTour!");
        }
        
        private void BtnMuseumExpert_Click(object sender, EventArgs e)
        {
            var mt = GetSelectedMuseumTour();
            if (mt != null)
                rtbResult.Text = $"ЭКСПЕРТ-ГИД:\n\n{(mt.HasExpertGuide() ? "Эксперт-гид включен" : "Эксперт-гид не включен")}";
            else
                MessageBox.Show("Выберите MuseumTour!");
        }
        
        private void BtnMuseumRecommend_Click(object sender, EventArgs e)
        {
            var mt = GetSelectedMuseumTour();
            if (mt != null)
                rtbResult.Text = $"РЕКОМЕНДАЦИЯ АУДИОГИДА:\n\n{(mt.RecommendAudio() ? "Рекомендуем взять аудиогид" : "Аудиогид не обязателен")}";
            else
                MessageBox.Show("Выберите MuseumTour!");
        }
        
        private void ListBoxTours_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTours.SelectedItem != null)
            {
                rtbResult.Text = "Выберите действие из кнопок справа";
            }
        }
    }
}