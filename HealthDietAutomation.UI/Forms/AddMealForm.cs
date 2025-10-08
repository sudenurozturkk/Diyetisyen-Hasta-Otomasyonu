using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class AddMealForm : XtraForm
    {
        private LookUpEdit cmbFood;
        private LookUpEdit cmbMealType;
        private DateEdit dateMeal;
        private SpinEdit spinQuantity;
        private MemoEdit txtNotes;
        private SimpleButton btnSave;
        private SimpleButton btnCancel;
        private LabelControl lblFood;
        private LabelControl lblMealType;
        private LabelControl lblDate;
        private LabelControl lblQuantity;
        private LabelControl lblNotes;
        private LabelControl lblNutritionInfo;

        private readonly MealService _mealService;
        
        public DateTime PresetDate { get; set; } = DateTime.Now;

        public AddMealForm()
        {
            _mealService = new MealService();
            InitializeComponent();
            LoadFoods();
            LoadMealTypes();
        }

        private void InitializeComponent()
        {
            this.lblFood = new DevExpress.XtraEditors.LabelControl();
            this.cmbFood = new DevExpress.XtraEditors.LookUpEdit();
            this.lblMealType = new DevExpress.XtraEditors.LabelControl();
            this.cmbMealType = new DevExpress.XtraEditors.LookUpEdit();
            this.lblDate = new DevExpress.XtraEditors.LabelControl();
            this.dateMeal = new DevExpress.XtraEditors.DateEdit();
            this.lblQuantity = new DevExpress.XtraEditors.LabelControl();
            this.spinQuantity = new DevExpress.XtraEditors.SpinEdit();
            this.lblNotes = new DevExpress.XtraEditors.LabelControl();
            this.txtNotes = new DevExpress.XtraEditors.MemoEdit();
            this.lblNutritionInfo = new DevExpress.XtraEditors.LabelControl();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            
            ((System.ComponentModel.ISupportInitialize)(this.cmbFood.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMealType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateMeal.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateMeal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinQuantity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNotes.Properties)).BeginInit();
            this.SuspendLayout();
            
            // lblFood
            this.lblFood.Location = new System.Drawing.Point(30, 30);
            this.lblFood.Name = "lblFood";
            this.lblFood.Size = new System.Drawing.Size(40, 13);
            this.lblFood.TabIndex = 0;
            this.lblFood.Text = "Yiyecek:";
            
            // cmbFood
            this.cmbFood.Location = new System.Drawing.Point(30, 50);
            this.cmbFood.Name = "cmbFood";
            this.cmbFood.Size = new System.Drawing.Size(400, 20);
            this.cmbFood.TabIndex = 1;
            this.cmbFood.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.cmbFood.Properties.DisplayMember = "Name";
            this.cmbFood.Properties.ValueMember = "FoodId";
            this.cmbFood.Properties.NullText = "Yiyecek seçiniz...";
            this.cmbFood.EditValueChanged += new System.EventHandler(this.cmbFood_EditValueChanged);
            
            // lblMealType
            this.lblMealType.Location = new System.Drawing.Point(30, 90);
            this.lblMealType.Name = "lblMealType";
            this.lblMealType.Size = new System.Drawing.Size(30, 13);
            this.lblMealType.TabIndex = 2;
            this.lblMealType.Text = "Öðün:";
            
            // cmbMealType
            this.cmbMealType.Location = new System.Drawing.Point(30, 110);
            this.cmbMealType.Name = "cmbMealType";
            this.cmbMealType.Size = new System.Drawing.Size(200, 20);
            this.cmbMealType.TabIndex = 3;
            this.cmbMealType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            
            // lblDate
            this.lblDate.Location = new System.Drawing.Point(250, 90);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(28, 13);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Tarih:";
            
            // dateMeal
            this.dateMeal.Location = new System.Drawing.Point(250, 110);
            this.dateMeal.Name = "dateMeal";
            this.dateMeal.Size = new System.Drawing.Size(180, 20);
            this.dateMeal.TabIndex = 5;
            this.dateMeal.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.dateMeal.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dateMeal.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dateMeal.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            
            // lblQuantity
            this.lblQuantity.Location = new System.Drawing.Point(30, 150);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(78, 13);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Miktar (gram):";
            
            // spinQuantity
            this.spinQuantity.EditValue = new decimal(new int[] { 100, 0, 0, 0 });
            this.spinQuantity.Location = new System.Drawing.Point(30, 170);
            this.spinQuantity.Name = "spinQuantity";
            this.spinQuantity.Size = new System.Drawing.Size(200, 20);
            this.spinQuantity.TabIndex = 7;
            this.spinQuantity.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.spinQuantity.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            this.spinQuantity.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spinQuantity.EditValueChanged += new System.EventHandler(this.spinQuantity_EditValueChanged);
            
            // lblNutritionInfo
            this.lblNutritionInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNutritionInfo.Appearance.Options.UseFont = true;
            this.lblNutritionInfo.Location = new System.Drawing.Point(250, 150);
            this.lblNutritionInfo.Name = "lblNutritionInfo";
            this.lblNutritionInfo.Size = new System.Drawing.Size(180, 40);
            this.lblNutritionInfo.TabIndex = 8;
            this.lblNutritionInfo.Text = "Besin Deðerleri:\nKalori: 0 kcal\nProtein: 0g | Yað: 0g | Karb: 0g";
            
            // lblNotes
            this.lblNotes.Location = new System.Drawing.Point(30, 210);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(31, 13);
            this.lblNotes.TabIndex = 9;
            this.lblNotes.Text = "Notlar:";
            
            // txtNotes
            this.txtNotes.Location = new System.Drawing.Point(30, 230);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(400, 80);
            this.txtNotes.TabIndex = 10;
            
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(230, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Kaydet";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(340, 330);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // AddMealForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 380);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lblNutritionInfo);
            this.Controls.Add(this.spinQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.dateMeal);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbMealType);
            this.Controls.Add(this.lblMealType);
            this.Controls.Add(this.cmbFood);
            this.Controls.Add(this.lblFood);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddMealForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yemek Ekle";
            this.Load += new System.EventHandler(this.AddMealForm_Load);
            
            ((System.ComponentModel.ISupportInitialize)(this.cmbFood.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMealType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateMeal.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateMeal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinQuantity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNotes.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void AddMealForm_Load(object sender, EventArgs e)
        {
            // Set preset date if provided
            dateMeal.EditValue = PresetDate;
        }

        private void LoadFoods()
        {
            try
            {
                var foods = _mealService.GetAllFoods();
                cmbFood.Properties.DataSource = foods;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Yiyecekler yüklenemedi: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMealTypes()
        {
            var mealTypes = new[]
            {
                new { Value = "Breakfast", Display = "Kahvaltý" },
                new { Value = "Lunch", Display = "Öðle Yemeði" },
                new { Value = "Dinner", Display = "Akþam Yemeði" },
                new { Value = "Snack", Display = "Atýþtýrmalýk" }
            };
            
            cmbMealType.Properties.DataSource = mealTypes;
            cmbMealType.Properties.DisplayMember = "Display";
            cmbMealType.Properties.ValueMember = "Value";
            cmbMealType.EditValue = "Lunch";
        }

        private void cmbFood_EditValueChanged(object sender, EventArgs e)
        {
            UpdateNutritionInfo();
        }

        private void spinQuantity_EditValueChanged(object sender, EventArgs e)
        {
            UpdateNutritionInfo();
        }

        private void UpdateNutritionInfo()
        {
            if (cmbFood.EditValue == null) return;

            try
            {
                int foodId = Convert.ToInt32(cmbFood.EditValue);
                var foods = _mealService.GetAllFoods();
                var food = foods.FirstOrDefault(f => f.FoodId == foodId);
                
                if (food != null)
                {
                    decimal quantity = Convert.ToDecimal(spinQuantity.Value);
                    decimal factor = quantity / 100m;
                    
                    int calories = (int)(food.CaloriesPer100g * factor);
                    decimal protein = food.ProteinPer100g * factor;
                    decimal fat = food.FatPer100g * factor;
                    decimal carbs = food.CarbsPer100g * factor;
                    
                    lblNutritionInfo.Text = $"Besin Deðerleri:\n" +
                        $"Kalori: {calories} kcal\n" +
                        $"Protein: {protein:F1}g | Yað: {fat:F1}g | Karb: {carbs:F1}g";
                }
            }
            catch
            {
                lblNutritionInfo.Text = "Besin Deðerleri:\nKalori: 0 kcal\nProtein: 0g | Yað: 0g | Karb: 0g";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbFood.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen yiyecek seçiniz", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMealType.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen öðün tipi seçiniz", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int foodId = Convert.ToInt32(cmbFood.EditValue);
                string mealType = cmbMealType.EditValue.ToString();
                DateTime mealDate = Convert.ToDateTime(dateMeal.EditValue);
                decimal quantity = Convert.ToDecimal(spinQuantity.Value);
                string notes = txtNotes.Text;

                string errorMessage;
                bool success = _mealService.AddMeal(
                    SessionManager.CurrentUserId,
                    foodId,
                    mealDate,
                    mealType,
                    quantity,
                    notes,
                    out errorMessage
                );

                if (success)
                {
                    XtraMessageBox.Show("Yemek baþarýyla eklendi", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(errorMessage, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kayýt sýrasýnda hata oluþtu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
