using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.UI.Forms
{
    public partial class MealTrackingForm : XtraForm
    {
        private GridControl gridMeals;
        private GridView gridViewMeals;
        private SimpleButton btnAddMeal;
        private SimpleButton btnDeleteMeal;
        private SimpleButton btnRefresh;
        private LabelControl lblTotalCalories;
        private LabelControl lblCaloriesValue;
        private DateEdit dateFilter;
        private LookUpEdit cmbMealType;
        private PanelControl panelTop;
        private PanelControl panelBottom;

        private readonly MealService _mealService;

        public MealTrackingForm()
        {
            _mealService = new MealService();
            InitializeComponent();
            LoadMeals();
            UpdateCaloriesSummary();
        }

        private void InitializeComponent()
        {
            this.gridMeals = new DevExpress.XtraGrid.GridControl();
            this.gridViewMeals = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.panelBottom = new DevExpress.XtraEditors.PanelControl();
            this.btnAddMeal = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteMeal = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.lblTotalCalories = new DevExpress.XtraEditors.LabelControl();
            this.lblCaloriesValue = new DevExpress.XtraEditors.LabelControl();
            this.dateFilter = new DevExpress.XtraEditors.DateEdit();
            this.cmbMealType = new DevExpress.XtraEditors.LookUpEdit();
            
            ((System.ComponentModel.ISupportInitialize)(this.gridMeals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMeals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFilter.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFilter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMealType.Properties)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            
            // panelTop
            this.panelTop.Controls.Add(this.cmbMealType);
            this.panelTop.Controls.Add(this.dateFilter);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnDeleteMeal);
            this.panelTop.Controls.Add(this.btnAddMeal);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 60);
            this.panelTop.TabIndex = 0;
            
            // btnAddMeal
            this.btnAddMeal.Location = new System.Drawing.Point(15, 15);
            this.btnAddMeal.Name = "btnAddMeal";
            this.btnAddMeal.Size = new System.Drawing.Size(120, 30);
            this.btnAddMeal.TabIndex = 0;
            this.btnAddMeal.Text = "Yemek Ekle";
            this.btnAddMeal.Click += new System.EventHandler(this.btnAddMeal_Click);
            
            // btnDeleteMeal
            this.btnDeleteMeal.Location = new System.Drawing.Point(145, 15);
            this.btnDeleteMeal.Name = "btnDeleteMeal";
            this.btnDeleteMeal.Size = new System.Drawing.Size(120, 30);
            this.btnDeleteMeal.TabIndex = 1;
            this.btnDeleteMeal.Text = "Sil";
            this.btnDeleteMeal.Click += new System.EventHandler(this.btnDeleteMeal_Click);
            
            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(275, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            
            // dateFilter
            this.dateFilter.EditValue = DateTime.Today;
            this.dateFilter.Location = new System.Drawing.Point(450, 20);
            this.dateFilter.Name = "dateFilter";
            this.dateFilter.Size = new System.Drawing.Size(150, 20);
            this.dateFilter.TabIndex = 3;
            this.dateFilter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.dateFilter.EditValueChanged += new System.EventHandler(this.dateFilter_EditValueChanged);
            
            // cmbMealType
            this.cmbMealType.Location = new System.Drawing.Point(620, 20);
            this.cmbMealType.Name = "cmbMealType";
            this.cmbMealType.Size = new System.Drawing.Size(150, 20);
            this.cmbMealType.TabIndex = 4;
            this.cmbMealType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.cmbMealType.Properties.NullText = "Tüm Öðünler";
            this.cmbMealType.EditValueChanged += new System.EventHandler(this.cmbMealType_EditValueChanged);
            
            // gridMeals
            this.gridMeals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMeals.Location = new System.Drawing.Point(0, 60);
            this.gridMeals.MainView = this.gridViewMeals;
            this.gridMeals.Name = "gridMeals";
            this.gridMeals.Size = new System.Drawing.Size(1000, 440);
            this.gridMeals.TabIndex = 1;
            this.gridMeals.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
                this.gridViewMeals
            });
            
            // gridViewMeals
            this.gridViewMeals.GridControl = this.gridMeals;
            this.gridViewMeals.Name = "gridViewMeals";
            this.gridViewMeals.OptionsBehavior.Editable = false;
            this.gridViewMeals.OptionsView.ShowGroupPanel = false;
            this.gridViewMeals.OptionsView.ShowFooter = true;
            
            // panelBottom
            this.panelBottom.Controls.Add(this.lblCaloriesValue);
            this.panelBottom.Controls.Add(this.lblTotalCalories);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 500);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1000, 50);
            this.panelBottom.TabIndex = 2;
            
            // lblTotalCalories
            this.lblTotalCalories.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalCalories.Appearance.Options.UseFont = true;
            this.lblTotalCalories.Location = new System.Drawing.Point(15, 15);
            this.lblTotalCalories.Name = "lblTotalCalories";
            this.lblTotalCalories.Size = new System.Drawing.Size(150, 21);
            this.lblTotalCalories.TabIndex = 0;
            this.lblTotalCalories.Text = "Günlük Toplam Kalori:";
            
            // lblCaloriesValue
            this.lblCaloriesValue.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCaloriesValue.Appearance.ForeColor = System.Drawing.Color.Green;
            this.lblCaloriesValue.Appearance.Options.UseFont = true;
            this.lblCaloriesValue.Appearance.Options.UseForeColor = true;
            this.lblCaloriesValue.Location = new System.Drawing.Point(200, 15);
            this.lblCaloriesValue.Name = "lblCaloriesValue";
            this.lblCaloriesValue.Size = new System.Drawing.Size(50, 21);
            this.lblCaloriesValue.TabIndex = 1;
            this.lblCaloriesValue.Text = "0 kcal";
            
            // MealTrackingForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.gridMeals);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "MealTrackingForm";
            this.Text = "Yemek Takibi";
            
            ((System.ComponentModel.ISupportInitialize)(this.gridMeals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMeals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFilter.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFilter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMealType.Properties)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        private void LoadMeals()
        {
            try
            {
                var meals = _mealService.GetTodayMeals(SessionManager.CurrentUserId);
                
                var mealData = meals.Select(m => new
                {
                    m.MealId,
                    Tarih = m.MealDate,
                    Öðün = m.MealType,
                    Yiyecek = m.Food?.Name ?? "Bilinmiyor",
                    Miktar = m.Quantity,
                    Birim = m.Unit,
                    Kalori = m.TotalCalories,
                    Protein = m.TotalProtein,
                    Yað = m.TotalFat,
                    Karbonhidrat = m.TotalCarbs,
                    Notlar = m.Notes
                }).ToList();
                
                gridMeals.DataSource = mealData;
                
                // Configure columns
                gridViewMeals.Columns["MealId"].Visible = false;
                gridViewMeals.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                gridViewMeals.Columns["Miktar"].DisplayFormat.FormatString = "N2";
                gridViewMeals.Columns["Protein"].DisplayFormat.FormatString = "N1";
                gridViewMeals.Columns["Yað"].DisplayFormat.FormatString = "N1";
                gridViewMeals.Columns["Karbonhidrat"].DisplayFormat.FormatString = "N1";
                
                // Setup meal type filter
                var mealTypes = new[] { "Breakfast", "Lunch", "Dinner", "Snack" };
                cmbMealType.Properties.DataSource = mealTypes;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Veriler yüklenirken hata oluþtu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCaloriesSummary()
        {
            try
            {
                var totalCalories = _mealService.GetTodayCalories(SessionManager.CurrentUserId);
                lblCaloriesValue.Text = $"{totalCalories} kcal";
            }
            catch (Exception ex)
            {
                lblCaloriesValue.Text = "0 kcal";
            }
        }

        private void btnAddMeal_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddMealForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadMeals();
                    UpdateCaloriesSummary();
                }
            }
        }

        private void btnDeleteMeal_Click(object sender, EventArgs e)
        {
            var selectedRow = gridViewMeals.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen silinecek kaydý seçiniz", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = XtraMessageBox.Show("Seçili kaydý silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                try
                {
                    int mealId = Convert.ToInt32(selectedRow["MealId"]);
                    string errorMessage;
                    
                    if (_mealService.DeleteMeal(mealId, out errorMessage))
                    {
                        XtraMessageBox.Show("Kayýt silindi", "Baþarýlý",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMeals();
                        UpdateCaloriesSummary();
                    }
                    else
                    {
                        XtraMessageBox.Show(errorMessage, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Silme iþlemi baþarýsýz: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMeals();
            UpdateCaloriesSummary();
        }

        private void dateFilter_EditValueChanged(object sender, EventArgs e)
        {
            LoadMeals();
        }

        private void cmbMealType_EditValueChanged(object sender, EventArgs e)
        {
            LoadMeals();
        }
    }
}
