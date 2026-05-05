using System;
using System.Drawing;
using System.Windows.Forms;

namespace CityTourApp
{
    public class AddEditMuseumTourForm : Form
    {
        private TextBox txtName;
        private TextBox txtPrice;
        private TextBox txtDuration;
        private TextBox txtMuseum;
        private ComboBox cmbGuide;
        private CheckBox chkAudio;
        private CheckBox chkExpertGuide;
        private Label lblResultPrice;
        private Label lblResultDuration;
        private Button btnOk;
        private Button btnCancel;
        
        private MuseumTour previewTour;
        
        public string TourName => txtName.Text;
        public int TourPrice => int.Parse(txtPrice.Text);
        public int TourDuration => int.Parse(txtDuration.Text);
        public string Museum => txtMuseum.Text;
        public string Guide => cmbGuide.SelectedItem?.ToString() ?? "русский";
        public bool Audio => chkAudio.Checked;
        public bool ExpertGuide => chkExpertGuide.Checked;
        
        public AddEditMuseumTourForm(MuseumTour tour = null)
        {
            InitializeComponents();
            
            if (tour != null)
            {
                txtName.Text = tour.Name;
                txtPrice.Text = tour.BasePrice.ToString();
                txtDuration.Text = tour.BaseDuration.ToString();
                txtMuseum.Text = tour.Museum;
                if (cmbGuide.Items.Contains(tour.Guide))
                    cmbGuide.SelectedItem = tour.Guide;
                chkAudio.Checked = tour.Audio;
                chkExpertGuide.Checked = tour.HasExpertGuide();
                this.Text = "Редактирование MuseumTour";
            }
            else
            {
                this.Text = "Добавление MuseumTour";
                cmbGuide.SelectedIndex = 0;
                txtMuseum.Text = "Эрмитаж";
                txtPrice.Text = "400";
                txtDuration.Text = "2";
            }
            
            UpdatePreview();
            
            cmbGuide.SelectedIndexChanged += (s, e) => UpdatePreview();
            chkAudio.CheckedChanged += (s, e) => UpdatePreview();
            chkExpertGuide.CheckedChanged += (s, e) => UpdatePreview();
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
                    previewTour = new MuseumTour("Предпросмотр", basePrice, baseDuration, Museum, Guide, Audio);
                    previewTour.ExpertGuide = ExpertGuide;
                    
                    lblResultPrice.Text = $"Итоговая цена: {previewTour.Price} руб";
                    lblResultDuration.Text = $"Итоговая длительность: {previewTour.Duration} ч";
                    
                    string bonuses = "";
                    if (ExpertGuide) bonuses += "Эксперт-гид (+2 ч, +30%) ";
                    if (Guide != "русский") bonuses += "Иностранный гид (+1 ч) ";
                    if (Audio) bonuses += "Аудиогид ";
                    
                    if (bonuses == "")
                        bonuses = "Без дополнительных опций";
                    
                    var lblBonuses = Controls.Find("lblBonuses", true)[0] as Label;
                    if (lblBonuses != null)
                        lblBonuses.Text = bonuses;
                }
            }
            catch { }
        }
        
        private void InitializeComponents()
        {
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            
            int y = 20;
            
            var lblName = new Label { Text = "Название:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtName = new TextBox { Location = new Point(130, y), Size = new Size(330, 25) };
            y += 35;
            
            var lblPrice = new Label { Text = "Базовая цена:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtPrice = new TextBox { Location = new Point(130, y), Size = new Size(330, 25) };
            y += 35;
            
            var lblDuration = new Label { Text = "Базовая длит-ть (ч):", Location = new Point(20, y), Size = new Size(100, 25) };
            txtDuration = new TextBox { Location = new Point(130, y), Size = new Size(330, 25) };
            y += 35;
            
            var lblMuseum = new Label { Text = "Музей:", Location = new Point(20, y), Size = new Size(100, 25) };
            txtMuseum = new TextBox { Location = new Point(130, y), Size = new Size(330, 25) };
            y += 35;
            
            var lblGuide = new Label { Text = "Язык гида:", Location = new Point(20, y), Size = new Size(100, 25) };
            cmbGuide = new ComboBox { Location = new Point(130, y), Size = new Size(330, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGuide.Items.AddRange(new object[] { "русский", "английский", "немецкий", "французский", "испанский" });
            y += 35;
            
            chkAudio = new CheckBox { Text = "Аудиогид (+60 руб/чел)", Location = new Point(130, y), Size = new Size(250, 25) };
            y += 30;
            
            chkExpertGuide = new CheckBox { Text = "Эксперт-гид (+2 часа, +30% к цене)", Location = new Point(130, y), Size = new Size(300, 25) };
            y += 45;
            
            var line = new Label { Text = "══════════════════════════════════════════════════", Location = new Point(20, y), Size = new Size(450, 20), ForeColor = Color.Gray };
            y += 25;
            
            var lblPreview = new Label { Text = "ИТОГОВЫЕ ПАРАМЕТРЫ:", Location = new Point(20, y), Size = new Size(200, 25), Font = new Font("Arial", 10, FontStyle.Bold) };
            y += 30;
            
            lblResultPrice = new Label { Text = "Итоговая цена: 0 руб", Location = new Point(30, y), Size = new Size(400, 25), Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkGreen };
            y += 25;
            
            lblResultDuration = new Label { Text = "Итоговая длительность: 0 ч", Location = new Point(30, y), Size = new Size(400, 25), Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkBlue };
            y += 25;
            
            var lblBonuses = new Label { Text = "", Location = new Point(30, y), Size = new Size(450, 25), ForeColor = Color.Gray };
            lblBonuses.Name = "lblBonuses";
            y += 40;
            
            btnOk = new Button { Text = "OK", Location = new Point(150, y), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Отмена", Location = new Point(240, y), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            
            this.Controls.AddRange(new Control[] {
                lblName, txtName, lblPrice, txtPrice, lblDuration, txtDuration,
                lblMuseum, txtMuseum, lblGuide, cmbGuide, chkAudio, chkExpertGuide, line,
                lblPreview, lblResultPrice, lblResultDuration, lblBonuses, btnOk, btnCancel
            });
        }
    }
}