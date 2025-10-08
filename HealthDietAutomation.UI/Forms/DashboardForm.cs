using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class DashboardForm : XtraForm
    {
        private ChartControl chartCalories;
        private ChartControl chartMacros;
        private PanelControl panelStats;
        private LabelControl lblTodayCalories;
        private LabelControl lblWeekCalories;
        private LabelControl lblTodayExercise;
        private LabelControl lblBMI;

        private readonly MealService _mealService;
        private readonly ExerciseService _exerciseService;

        public DashboardForm()
        {
            _mealService = new MealService();
            _exerciseService = new ExerciseService();
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.chartCalories = new DevExpress.XtraCharts.ChartControl();
            this.chartMacros = new DevExpress.XtraCharts.ChartControl();
            this.panelStats = new DevExpress.XtraEditors.PanelControl();
            this.lblTodayCalories = new DevExpress.XtraEditors.LabelControl();
            this.lblWeekCalories = new DevExpress.XtraEditors.LabelControl();
            this.lblTodayExercise = new DevExpress.XtraEditors.LabelControl();
            this.lblBMI = new DevExpress.XtraEditors.LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.chartCalories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMacros)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelStats)).BeginInit();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();
            
            // panelStats
            this.panelStats.Controls.Add(this.lblBMI);
            this.panelStats.Controls.Add(this.lblTodayExercise);
            this.panelStats.Controls.Add(this.lblWeekCalories);
            this.panelStats.Controls.Add(this.lblTodayCalories);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 0);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(1000, 150);
            this.panelStats.TabIndex = 0;
            
            // lblTodayCalories
            this.lblTodayCalories.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTodayCalories.Appearance.Options.UseFont = true;
            this.lblTodayCalories.Location = new System.Drawing.Point(30, 30);
            this.lblTodayCalories.Name = "lblTodayCalories";
            this.lblTodayCalories.Size = new System.Drawing.Size(200, 25);
            this.lblTodayCalories.TabIndex = 0;
            this.lblTodayCalories.Text = "Bugün: 0 kcal";
            
            // lblWeekCalories
            this.lblWeekCalories.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWeekCalories.Appearance.Options.UseFont = true;
            this.lblWeekCalories.Location = new System.Drawing.Point(30, 70);
            this.lblWeekCalories.Name = "lblWeekCalories";
            this.lblWeekCalories.Size = new System.Drawing.Size(250, 25);
            this.lblWeekCalories.TabIndex = 1;
            this.lblWeekCalories.Text = "Bu Hafta Ort: 0 kcal/gün";
            
            // lblTodayExercise
            this.lblTodayExercise.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTodayExercise.Appearance.ForeColor = System.Drawing.Color.Green;
            this.lblTodayExercise.Appearance.Options.UseFont = true;
            this.lblTodayExercise.Appearance.Options.UseForeColor = true;
            this.lblTodayExercise.Location = new System.Drawing.Point(400, 30);
            this.lblTodayExercise.Name = "lblTodayExercise";
            this.lblTodayExercise.Size = new System.Drawing.Size(250, 25);
            this.lblTodayExercise.TabIndex = 2;
            this.lblTodayExercise.Text = "Bugün Yakýlan: 0 kcal";
            
            // lblBMI
            this.lblBMI.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBMI.Appearance.Options.UseFont = true;
            this.lblBMI.Location = new System.Drawing.Point(400, 70);
            this.lblBMI.Name = "lblBMI";
            this.lblBMI.Size = new System.Drawing.Size(150, 25);
            this.lblBMI.TabIndex = 3;
            this.lblBMI.Text = "BMI: -";
            
            // chartCalories
            this.chartCalories.Dock = System.Windows.Forms.DockStyle.Left;
            this.chartCalories.Location = new System.Drawing.Point(0, 150);
            this.chartCalories.Name = "chartCalories";
            this.chartCalories.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartCalories.Size = new System.Drawing.Size(500, 450);
            this.chartCalories.TabIndex = 1;
            
            // chartMacros
            this.chartMacros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartMacros.Location = new System.Drawing.Point(500, 150);
            this.chartMacros.Name = "chartMacros";
            this.chartMacros.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartMacros.Size = new System.Drawing.Size(500, 450);
            this.chartMacros.TabIndex = 2;
            
            // DashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.chartMacros);
            this.Controls.Add(this.chartCalories);
            this.Controls.Add(this.panelStats);
            this.Name = "DashboardForm";
            this.Text = "Dashboard - Ýstatistikler";
            
            ((System.ComponentModel.ISupportInitialize)(this.chartCalories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMacros)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelStats)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.ResumeLayout(false);
        }

        private void LoadDashboard()
        {
            try
            {
                LoadStatistics();
                LoadCaloriesChart();
                LoadMacrosChart();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Dashboard yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatistics()
        {
            // Today's calories
            int todayCalories = _mealService.GetTodayCalories(SessionManager.CurrentUserId);
            lblTodayCalories.Text = $"Bugün: {todayCalories} kcal";
            
            // Week average
            var weekStart = DateTime.Today.AddDays(-7);
            var weekMeals = _mealService.GetMealsByDateRange(SessionManager.CurrentUserId, weekStart, DateTime.Now);
            int weekTotal = weekMeals.Sum(m => m.TotalCalories);
            int weekAvg = weekTotal / 7;
            lblWeekCalories.Text = $"Bu Hafta Ort: {weekAvg} kcal/gün";
            
            // Today's exercise
            int todayExercise = _exerciseService.GetTodayCaloriesBurned(SessionManager.CurrentUserId);
            lblTodayExercise.Text = $"Bugün Yakýlan: {todayExercise} kcal";
            
            // BMI (mock - would come from user profile)
            lblBMI.Text = "BMI: 23.5 (Normal)";
        }

        private void LoadCaloriesChart()
        {
            var series = new Series("Günlük Kalori", ViewType.Bar);
            
            // Last 7 days data
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Today.AddDays(-i);
                var dayMeals = _mealService.GetMealsByDateRange(
                    SessionManager.CurrentUserId, 
                    date, 
                    date.AddDays(1)
                );
                int calories = dayMeals.Sum(m => m.TotalCalories);
                series.Points.Add(new SeriesPoint(date.ToString("dd/MM"), calories));
            }
            
            chartCalories.Series.Clear();
            chartCalories.Series.Add(series);
            
            var diagram = chartCalories.Diagram as XYDiagram;
            if (diagram != null)
            {
                diagram.AxisX.Title.Text = "Tarih";
                diagram.AxisY.Title.Text = "Kalori (kcal)";
            }
            
            chartCalories.Titles.Clear();
            chartCalories.Titles.Add(new ChartTitle { Text = "Son 7 Gün Kalori Alýmý" });
        }

        private void LoadMacrosChart()
        {
            var todayMeals = _mealService.GetTodayMeals(SessionManager.CurrentUserId);
            
            decimal totalProtein = todayMeals.Sum(m => m.TotalProtein);
            decimal totalFat = todayMeals.Sum(m => m.TotalFat);
            decimal totalCarbs = todayMeals.Sum(m => m.TotalCarbs);
            
            var series = new Series("Makro Besinler", ViewType.Pie);
            series.Points.Add(new SeriesPoint("Protein", totalProtein));
            series.Points.Add(new SeriesPoint("Yað", totalFat));
            series.Points.Add(new SeriesPoint("Karbonhidrat", totalCarbs));
            
            chartMacros.Series.Clear();
            chartMacros.Series.Add(series);
            
            chartMacros.Titles.Clear();
            chartMacros.Titles.Add(new ChartTitle { Text = "Bugünkü Makro Besin Daðýlýmý (gram)" });
            
            // Configure pie chart
            if (series.View is PieSeriesView pieView)
            {
                pieView.RuntimeExploding = true;
            }
        }
    }
}
