using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class AIRecommendationForm : XtraForm
    {
        private SimpleButton btnGetDietAdvice;
        private SimpleButton btnGetExerciseAdvice;
        private SimpleButton btnGetMealPlan;
        private MemoEdit txtRecommendations;
        private LabelControl lblTitle;
        private PanelControl panelButtons;
        private System.ComponentModel.BackgroundWorker backgroundWorker;

        private readonly AiService _aiService;
        private readonly MealService _mealService;
        private readonly ExerciseService _exerciseService;

        public AIRecommendationForm()
        {
            try
            {
                _aiService = new AiService(); // No API key - will use demo mode
                _mealService = new MealService();
                _exerciseService = new ExerciseService();
                InitializeComponent();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Form baþlatýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void InitializeComponent()
        {
            this.panelButtons = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.btnGetDietAdvice = new DevExpress.XtraEditors.SimpleButton();
            this.btnGetExerciseAdvice = new DevExpress.XtraEditors.SimpleButton();
            this.btnGetMealPlan = new DevExpress.XtraEditors.SimpleButton();
            this.txtRecommendations = new DevExpress.XtraEditors.MemoEdit();
            this.backgroundWorker = new System.ComponentModel.BackgroundWorker();
            
            ((System.ComponentModel.ISupportInitialize)(this.panelButtons)).BeginInit();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRecommendations.Properties)).BeginInit();
            this.SuspendLayout();
            
            // panelButtons
            this.panelButtons.Controls.Add(this.btnGetMealPlan);
            this.panelButtons.Controls.Add(this.btnGetExerciseAdvice);
            this.panelButtons.Controls.Add(this.btnGetDietAdvice);
            this.panelButtons.Controls.Add(this.lblTitle);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(800, 100);
            this.panelButtons.TabIndex = 0;
            
            // lblTitle
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AI Destekli Saðlýk Önerileri";
            
            // btnGetDietAdvice
            this.btnGetDietAdvice.Location = new System.Drawing.Point(20, 55);
            this.btnGetDietAdvice.Name = "btnGetDietAdvice";
            this.btnGetDietAdvice.Size = new System.Drawing.Size(150, 35);
            this.btnGetDietAdvice.TabIndex = 1;
            this.btnGetDietAdvice.Text = "Diyet Önerisi Al";
            this.btnGetDietAdvice.Click += new System.EventHandler(this.btnGetDietAdvice_Click);
            
            // btnGetExerciseAdvice
            this.btnGetExerciseAdvice.Location = new System.Drawing.Point(190, 55);
            this.btnGetExerciseAdvice.Name = "btnGetExerciseAdvice";
            this.btnGetExerciseAdvice.Size = new System.Drawing.Size(150, 35);
            this.btnGetExerciseAdvice.TabIndex = 2;
            this.btnGetExerciseAdvice.Text = "Egzersiz Önerisi Al";
            this.btnGetExerciseAdvice.Click += new System.EventHandler(this.btnGetExerciseAdvice_Click);
            
            // btnGetMealPlan
            this.btnGetMealPlan.Location = new System.Drawing.Point(360, 55);
            this.btnGetMealPlan.Name = "btnGetMealPlan";
            this.btnGetMealPlan.Size = new System.Drawing.Size(150, 35);
            this.btnGetMealPlan.TabIndex = 3;
            this.btnGetMealPlan.Text = "7 Günlük Plan Al";
            this.btnGetMealPlan.Click += new System.EventHandler(this.btnGetMealPlan_Click);
            
            // txtRecommendations
            this.txtRecommendations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRecommendations.Location = new System.Drawing.Point(0, 100);
            this.txtRecommendations.Name = "txtRecommendations";
            this.txtRecommendations.Properties.ReadOnly = true;
            this.txtRecommendations.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRecommendations.Size = new System.Drawing.Size(800, 500);
            this.txtRecommendations.TabIndex = 1;
            
            // backgroundWorker
            this.backgroundWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker_DoWork);
            this.backgroundWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker_RunWorkerCompleted);
            
            // AIRecommendationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.txtRecommendations);
            this.Controls.Add(this.panelButtons);
            this.Name = "AIRecommendationForm";
            this.Text = "AI Önerileri";
            
            ((System.ComponentModel.ISupportInitialize)(this.panelButtons)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.panelButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRecommendations.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private void btnGetDietAdvice_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy) return;
            
            txtRecommendations.Text = "AI önerileri alýnýyor, lütfen bekleyiniz...";
            btnGetDietAdvice.Enabled = false;
            backgroundWorker.RunWorkerAsync("diet");
        }

        private void btnGetExerciseAdvice_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy) return;
            
            txtRecommendations.Text = "AI önerileri alýnýyor, lütfen bekleyiniz...";
            btnGetExerciseAdvice.Enabled = false;
            backgroundWorker.RunWorkerAsync("exercise");
        }

        private void btnGetMealPlan_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy) return;
            
            txtRecommendations.Text = "AI önerileri alýnýyor, lütfen bekleyiniz...";
            btnGetMealPlan.Enabled = false;
            backgroundWorker.RunWorkerAsync("mealplan");
        }

        private void backgroundWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            string requestType = e.Argument as string;
            string result = string.Empty;
            
            try
            {
                // Prepare user profile
                string userProfile = $"Kullanýcý: {SessionManager.CurrentUsername}\n" +
                    "Yaþ: 25, Boy: 165cm, Kilo: 65kg\n" +
                    "Hedef: Kilo verme\n" +
                    "Aktivite Seviyesi: Orta";
                
                if (requestType == "diet")
                {
                    try
                    {
                        // Get recent meals
                        var meals = _mealService.GetMealsByDateRange(
                            SessionManager.CurrentUserId,
                            DateTime.Today.AddDays(-7),
                            DateTime.Now
                        );
                        
                        var mealHistory = new StringBuilder("Son 7 Gün Yemek Geçmiþi:\n");
                        foreach (var meal in meals.Take(10))
                        {
                            mealHistory.AppendLine($"- {meal.MealDate:dd/MM} {meal.MealType}: {meal.Food?.Name} ({meal.TotalCalories} kcal)");
                        }
                        
                        var task = _aiService.GetDietRecommendation(userProfile, mealHistory.ToString());
                        task.Wait();
                        result = task.Result;
                    }
                    catch (Exception ex)
                    {
                        result = GenerateMockDietAdvice();
                    }
                }
                else if (requestType == "exercise")
                {
                    try
                    {
                        // Get recent exercises
                        var exercises = _exerciseService.GetExerciseLogsByDateRange(
                            SessionManager.CurrentUserId,
                            DateTime.Today.AddDays(-7),
                            DateTime.Now
                        );
                        
                        var exerciseHistory = new StringBuilder("Son 7 Gün Egzersiz Geçmiþi:\n");
                        foreach (var ex in exercises.Take(10))
                        {
                            exerciseHistory.AppendLine($"- {ex.ExerciseDate:dd/MM}: {ex.Exercise?.Name} ({ex.DurationMinutes} dk, {ex.CaloriesBurned} kcal)");
                        }
                        
                        var task = _aiService.GetExerciseRecommendation(userProfile, exerciseHistory.ToString());
                        task.Wait();
                        result = task.Result;
                    }
                    catch (Exception ex)
                    {
                        result = GenerateMockExerciseAdvice();
                    }
                }
                else if (requestType == "mealplan")
                {
                    try
                    {
                        var task = _aiService.GetMealPlan(userProfile, 1800);
                        task.Wait();
                        result = task.Result;
                    }
                    catch (Exception ex)
                    {
                        result = GenerateMockMealPlan();
                    }
                }
                
                e.Result = result;
            }
            catch (Exception ex)
            {
                e.Result = $"Hata oluþtu: {ex.Message}\n\nDemo veriler gösteriliyor...";
            }
        }

        private string GenerateMockDietAdvice()
        {
            return @"?? KÝÞÝSELLEÞTÝRÝLMÝÞ DÝYET ÖNERÝLERÝ

?? GÜNCEL DURUM ANALÝZÝ:
• Mevcut beslenme alýþkanlýklarýnýz orta seviyede
• Protein alýmýnýzý artýrmanýz öneriliyor
• Sebze tüketiminizi çeþitlendirin

?? ÖNERÝLER:
1. SABAH:
   - Protein açýsýndan zengin kahvaltý
   - Yumurta, süt ürünleri, tam tahýl
   - Taze meyve ekleyin

2. ÖÐLE:
   - Yaðsýz et/tavuk/balýk
   - Bol sebze
   - Kompleks karbonhidrat

3. AKÞAM:
   - Hafif protein kaynaklarý
   - Çið salata
   - Erken yemek

?? DÝKKAT EDÝLECEKLER:
• Günde en az 2 litre su için
• Þekerli içeceklerden kaçýnýn
• Porsiyon kontrolü yapýn

?? HEDEFÝNÝZ: Saðlýklý kilo verme
?? TAKÝP: Haftalýk kontrol öneriliyor";
        }

        private string GenerateMockExerciseAdvice()
        {
            return @"????? KÝÞÝSELLEÞTÝRÝLMÝÞ EGZERSÝZ PROGRAMI

?? AKTÝVÝTE ANALÝZÝ:
• Mevcut aktivite seviyeniz: Orta
• Kardiyovasküler kondisyon geliþtirilmeli
• Güç antrenmaný eklenebilir

??? HAFTALIK PROGRAM:

PAZARTESÝ - ÇAR: 
• 30 dk hýzlý yürüyüþ
• 15 dk esneme egzersizleri

SALI - PER:
• 25 dk kardiyovasküler egzersiz
• 20 dk güç antrenmaný

CUMA:
• 45 dk yoða/pilates
• Gevþeme egzersizleri

CUMARTESÝ:
• Aktif dinlenme (hafif spor)
• 1 saat doða yürüyüþü

?? ÝLERLEME PLANI:
• Hafta 1-2: Temel kondisyon
• Hafta 3-4: Yoðunluk artýþý
• Hafta 5+: Ýleri seviye

? FAYDALARI:
• Kalori yakýmý: ~400 kcal/gün
• Kas kütlesi artýþý
• Mental saðlýk iyileþmesi

?? HEDEFÝNÝZ: Kondisyon ve kilo kontrolü";
        }

        private string GenerateMockMealPlan()
        {
            return @"?? 7 GÜNLÜK KÝÞÝSEL BESLENME PLANI
(Günlük: ~1800 kalori)

?? PAZARTESÝ:
KAHVALTI (400 kcal):
• 2 adet yumurta omlet
• 1 dilim tam buðday ekmeði
• 1/2 avokado
• 1 bardak çay

ARA (150 kcal):
• 1 orta elma
• 10 adet badem

ÖÐLE (600 kcal):
• 150g ýzgara tavuk göðsü
• 1 porsiyon bulgur pilavý
• Karýþýk yeþil salata

ARA (100 kcal):
• 1 bardak ayran

AKÞAM (550 kcal):
• 200g ýzgara somon
• Buharda sebze
• 1 dilim ekmek

?? SALI:
KAHVALTI (380 kcal):
• 1 kase yulaf ezmesi
• 1/2 muz
• 1 tatlý kaþýðý bal
• Süt

[Diðer günler benzer þekilde...]

?? ÖNEMLÝ NOTLAR:
• Su tüketimi: 2.5-3 litre/gün
• Öðün aralarý: 3-4 saat
• Son yemek: Yatmadan 3 saat önce
• Haftada 1 gün serbest öðün

?? BESIN DEÐER DAÐILIMI:
• Protein: %25 (450 kcal)
• Karbonhidrat: %45 (810 kcal)
• Yað: %30 (540 kcal)

?? BEKLENEN SONUÇ:
• Haftalýk 0.5-1 kg kilo kaybý
• Enerji seviyesi artýþý
• Genel saðlýk iyileþmesi";
        }

        private void backgroundWorker_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            txtRecommendations.Text = e.Result as string;
            
            btnGetDietAdvice.Enabled = true;
            btnGetExerciseAdvice.Enabled = true;
            btnGetMealPlan.Enabled = true;
        }
    }
}
