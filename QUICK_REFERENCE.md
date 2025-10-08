# Quick Reference Guide - Health & Diet Tracking System

## ?? Quick Start (5 Minutes)

1. **Install NuGet Packages** (Package Manager Console)
   ```powershell
   Install-Package EntityFramework -Version 6.4.4
   Install-Package Newtonsoft.Json -Version 13.0.3
   ```

2. **Build & Run**
   - Press `Ctrl+Shift+B` to build
   - Press `F5` to run
   - Login: `demo` / `demo123`

3. **Database is auto-created** on first run with sample data

---

## ?? Main Menu Navigation

### Ribbon Pages
- **Ana Sayfa** ? Profile, Logout
- **Beslenme** ? Add Meal, View Meals
- **Egzersiz** ? Add Exercise, View Exercises
- **Raporlar** ? Dashboard, AI Recommendations
- **Yönetim** (Admin only) ? Manage Foods, Exercises, Users

---

## ?? Common Tasks

### Add a Meal
1. Click **Beslenme ? Yemek Ekle**
2. Select food from dropdown
3. Enter quantity (default 100g)
4. Choose meal type (Breakfast/Lunch/Dinner/Snack)
5. Add notes (optional)
6. Click **Kaydet**

### View Dashboard
1. Click **Raporlar ? Dashboard**
2. See today's calories
3. View 7-day chart
4. Check macro distribution

### Get AI Recommendations
1. Click **Raporlar ? AI Önerileri**
2. Choose:
   - **Diyet Önerisi** - Diet advice based on meals
   - **Egzersiz Önerisi** - Exercise plan
   - **7 Günlük Plan** - Weekly meal plan
3. Wait for AI response (or see demo mode)

---

## ?? Demo Accounts

| Username | Password | Role | Description |
|----------|----------|------|-------------|
| demo | demo123 | User | Regular user with full access |
| admin | admin123 | Admin | Admin with management features |

---

## ??? Sample Data Available

### Foods (15)
Yulaf, Tavuk, Somon, Brokoli, Pirinç, Yumurta, Yoðurt, Badem, Elma, Muz, Ispanak, Kinoa, Avokado, Süt, Ekmek

### Exercises (12)
Koþu, Yürüyüþ, Bisiklet, Yüzme, Aðýrlýk, Yoga, Pilates, HIIT, Dans, Futbol, Basketbol, Tenis

---

## ??? DevExpress Controls Quick Reference

### Forms
```csharp
// Main Form (Ribbon)
RibbonForm mainForm = new MainForm();

// Standard Form
XtraForm form = new XtraForm();
```

### Grid
```csharp
// Bind data
gridControl.DataSource = meals;

// Configure columns
gridView.Columns["Id"].Visible = false;
gridView.Columns["Date"].DisplayFormat.FormatString = "dd.MM.yyyy";
```

### Chart
```csharp
// Create series
var series = new Series("Calories", ViewType.Bar);
series.Points.Add(new SeriesPoint("Monday", 2000));
chartControl.Series.Add(series);
```

### LookUpEdit
```csharp
// Setup dropdown
lookUpEdit.Properties.DataSource = foods;
lookUpEdit.Properties.DisplayMember = "Name";
lookUpEdit.Properties.ValueMember = "Id";
```

---

## ?? Configuration Quick Tips

### Change Database Connection
Edit `App.config`:
```xml
<add name="HealthDietDB" 
     connectionString="Server=localhost;Database=HealthDietDB;Integrated Security=True;"
     providerName="System.Data.SqlClient" />
```

### Add AI API Key
Edit `App.config`:
```xml
<add key="OpenAI_ApiKey" value="sk-your-key-here" />
```

---

## ?? Troubleshooting Quick Fixes

### Database Error
```powershell
# Delete database and restart
Remove-Item "HealthDietDB.mdf"
Remove-Item "HealthDietDB_log.ldf"
# Run app again (will recreate)
```

### Missing References
```powershell
# Restore packages
Update-Package -Reinstall
```

### Build Errors
1. Clean solution: `Build ? Clean Solution`
2. Restore NuGet: `Tools ? NuGet ? Restore`
3. Rebuild: `Build ? Rebuild Solution`

---

## ?? Database Quick Schema

```
Users (UserId, Username, PasswordHash, Role)
  ?
UserProfiles (UserId, FullName, Age, Height, Weight, BMI)
  ?
Meals (MealId, UserId, FoodId, Date, Calories, Macros)
ExerciseLogs (LogId, UserId, ExerciseId, Duration, CaloriesBurned)
WaterLogs (LogId, UserId, AmountML, Date)
WeightLogs (LogId, UserId, Weight, Date)
```

---

## ?? Code Snippets

### Add New Food (Admin)
```csharp
var food = new Food {
    Name = "Chicken Breast",
    CaloriesPer100g = 165,
    ProteinPer100g = 31,
    FatPer100g = 3.6m,
    CarbsPer100g = 0,
    IsActive = true
};
foodRepository.Add(food);
foodRepository.SaveChanges();
```

### Get Today's Calories
```csharp
var mealService = new MealService();
int calories = mealService.GetTodayCalories(userId);
```

### Add Meal Entry
```csharp
var mealService = new MealService();
string error;
bool success = mealService.AddMeal(
    userId: 1,
    foodId: 5,
    mealDate: DateTime.Now,
    mealType: "Lunch",
    quantity: 150,
    notes: "Delicious!",
    out error
);
```

---

## ?? UI Customization

### Change Theme (DevExpress)
```csharp
// In Program.cs before Application.Run
DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
```

### Common Themes
- Office 2019 Colorful
- Visual Studio 2013
- The Bezier
- Office 2016 Black

---

## ?? Performance Tips

1. **Grid Optimization**
   ```csharp
   gridView.OptionsView.ShowFooter = true;
   gridView.OptionsBehavior.Editable = false;
   ```

2. **Async Loading**
   ```csharp
   await Task.Run(() => LoadData());
   ```

3. **Lazy Loading**
   ```csharp
   context.Configuration.LazyLoadingEnabled = true;
   ```

---

## ?? Extension Ideas

- [ ] Add barcode scanner
- [ ] Photo meal recognition
- [ ] Export to PDF report
- [ ] Email weekly summary
- [ ] Integration with MyFitnessPal
- [ ] Wearable device sync
- [ ] Social sharing
- [ ] Recipe builder

---

## ?? Useful Links

- [DevExpress Docs](https://docs.devexpress.com/)
- [Entity Framework](https://docs.microsoft.com/en-us/ef/ef6/)
- [.NET Framework](https://docs.microsoft.com/en-us/dotnet/framework/)
- [SQL Server](https://docs.microsoft.com/en-us/sql/)

---

## ?? Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| F5 | Run application |
| Ctrl+Shift+B | Build solution |
| Ctrl+K, Ctrl+D | Format document |
| Ctrl+. | Quick actions |
| F12 | Go to definition |

---

## ?? Support Checklist

Before asking for help:
- [ ] Check error message in Output window
- [ ] Verify NuGet packages installed
- [ ] Ensure database connection string is correct
- [ ] Check DevExpress is installed
- [ ] Try Clean ? Rebuild
- [ ] Review README.md

---

**Remember**: Login with `demo` / `demo123` to explore all features!

Happy Coding! ??
