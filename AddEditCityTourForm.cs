using System;
using System.Drawing;
using System.Windows.Forms;

namespace CityTourApp
{
    public class AddEditCityTourForm : Form
    {
        private TextBox txtName;
        private TextBox txtPrice;
        private TextBox txtDuration;
        private ComboBox cmbTransport;
        private CheckBox chkMeal;
        private CheckBox chkGuide;
        private Label lblResultPrice;
        private Label lblResultDuration;
        private Label lblPriceBreakdown;
        private Button btnOk;
        private Button btnCancel;
        
        public string TourName => txtName.Text;
        public int TourPrice => int.Parse(txtPrice.Text);
        public int TourDuration => int.Parse(txtDuration.Text);
        public string Transport => cmbTransport.SelectedItem?.ToString() ?? "пешая";
        public bool Meal => chkMeal.Checked;
        public bool HasGuide => chkGuide.Checked;
        
        public AddEditCityTourForm(CityTour tour = null)
        {
            InitializeComponents();
            
            if (tour != null)
            {
                txtName.Text = tour.Name;
                txtPrice.Text = tour.BasePrice.ToString();
                txtDuration.Text = tour.BaseDuration.ToString();
                if (cmbTransport.Items.Contains(tour.Transport))
                    cmbTransport.SelectedItem = tour.Transport;
                chkMeal.Checked = tour.Meal;
                chkGuide.Checked = tour.GetHasGuide();
                this.Text = "Редактирование CityTour";
            }
            else
            {
                this.Text = "Добавление CityTour";
                cmbTransport.SelectedIndex = 0;
                txtPrice.Text = "500";
                txtDuration.Text = "3";
            }
            
            UpdatePreview();
            
            cmbTransport.SelectedIndexChanged += (s, e) => UpdatePreview();
            chkMeal.CheckedChanged += (s, e) => UpdatePreview();
            chkGuide.CheckedChanged += (s, e) => UpdatePreview();
            txtPrice.TextChanged += (s, e) => UpdatePreview();
            txtDuration.TextChanged += (s, e) => UpdatePreview();
        }
        
        private void UpdatePreview()
        {
            try
            {
                if (int.TryParse(txtPrice.Text, out int basePrice) && 
                    int.TryParse(txtDuration.Text, out int baseDuration))
                {
                    int tempPrice = basePrice;
                    int finalDuration = baseDuration;
                    string breakdown = $"Базовая цена: {basePrice} руб\n";
                    string transport = cmbTransport.SelectedItem?.ToString() ?? "пешая";
                    
                    // Транспорт
                    if (transport == "автобус")
                    {
                        tempPrice += 100;
                        finalDuration += 1;
                        breakdown += $"Автобус: +100 руб, +1 ч\n";
                    }
                    
                    // Обед
                    if (chkMeal.Checked)
                    {
                        tempPrice += 150;
                        finalDuration += 1;
                        breakdown += $"Обед: +150 руб, +1 ч\n";
                    }
                    
                    int finalPrice = tempPrice;
                    
                    // Гид (процент от цены с учетом автобуса и обеда)
                    if (chkGuide.Checked)
                    {
                        int guideIncrease = tempPrice * 20 / 100;
                        finalPrice = tempPrice + guideIncrease;
                        finalDuration += 2;
                        breakdown += $"Гид: +20% от {tempPrice} = +{guideIncrease} руб, +2 ч\n";
                    }
                    
                    lblResultPrice.Text = $"ИТОГОВАЯ ЦЕНА: {finalPrice} руб/чел";
                    lblResultDuration.Text = $"ИТОГОВАЯ ДЛИТЕЛЬНОСТЬ: {finalDuration} ч";
                    lblPriceBreakdown.Text = breakdown + $"─────────────────────\nИТОГО: {finalPrice} руб/чел";
                }
            }
            catch { }
        }
        
        private void InitializeComponents()
        {
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            
            int y = 20;
            
            var lblName = new Label { Text = "Название:", Location = new Point(20, y), Size = new Size(80, 25) };
            txtName = new TextBox { Location = new Point(110, y), Size = new Size(350, 25) };
            y += 35;
            
            var lblPrice = new Label { Text = "Базовая цена:", Location = new Point(20, y), Size = new Size(80, 25) };
            txtPrice = new TextBox { Location = new Point(110, y), Size = new Size(350, 25) };
            y += 35;
            
            var lblDuration = new Label { Text = "Базовая длит-ть (ч):", Location = new Point(20, y), Size = new Size(100, 25) };
            txtDuration = new TextBox { Location = new Point(120, y), Size = new Size(340, 25) };
            y += 35;
            
            var lblTransport = new Label { Text = "Транспорт:", Location = new Point(20, y), Size = new Size(80, 25) };
            cmbTransport = new ComboBox { Location = new Point(110, y), Size = new Size(350, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTransport.Items.AddRange(new object[] { "пешая", "автобус", "метро" });
            y += 35;
            
            chkMeal = new CheckBox { Text = "Обед (+150 руб/чел, +1 час)", Location = new Point(110, y), Size = new Size(300, 25) };
            y += 30;
            
            chkGuide = new CheckBox { Text = "Гид (+20% к цене, +2 часа)", Location = new Point(110, y), Size = new Size(300, 25) };
            y += 45;
            
            var line = new Label { Text = "══════════════════════════════════════════════════", Location = new Point(20, y), Size = new Size(450, 20), ForeColor = Color.Gray };
            y += 25;
            
            var lblPreview = new Label { Text = "ИТОГОВЫЕ ПАРАМЕТРЫ:", Location = new Point(20, y), Size = new Size(200, 25), Font = new Font("Arial", 10, FontStyle.Bold) };
            y += 30;
            
            lblResultPrice = new Label { Text = "ИТОГОВАЯ ЦЕНА: 0 руб/чел", Location = new Point(30, y), Size = new Size(450, 25), Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkGreen };
            y += 25;
            
            lblResultDuration = new Label { Text = "ИТОГОВАЯ ДЛИТЕЛЬНОСТЬ: 0 ч", Location = new Point(30, y), Size = new Size(450, 25), Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkBlue };
            y += 25;
            
            var lblBreakdownTitle = new Label { Text = "Детали расчета:", Location = new Point(30, y), Size = new Size(450, 20), Font = new Font("Arial", 9, FontStyle.Bold) };
            y += 20;
            
            lblPriceBreakdown = new Label { Text = "", Location = new Point(40, y), Size = new Size(430, 120), Font = new Font("Consolas", 9), ForeColor = Color.Gray };
            y += 130;
            
            btnOk = new Button { Text = "OK", Location = new Point(150, y), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Отмена", Location = new Point(240, y), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            
            this.Controls.AddRange(new Control[] {
                lblName, txtName, lblPrice, txtPrice, lblDuration, txtDuration,
                lblTransport, cmbTransport, chkMeal, chkGuide, line,
                lblPreview, lblResultPrice, lblResultDuration, lblBreakdownTitle, lblPriceBreakdown, btnOk, btnCancel
            });
        }
    }
}