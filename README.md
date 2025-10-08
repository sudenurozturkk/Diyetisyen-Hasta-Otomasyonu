# Health & Diet Tracking Automation System
## Saðlýk ve Diyet Takip Otomasyonu

### ?? Project Overview
A comprehensive desktop-based health and diet tracking system built with **.NET Framework 4.8**, **Windows Forms**, and **DevExpress** controls. The system helps users manage their health profile, track meals and exercises, and receive AI-powered recommendations.

---

## ?? Features

### Core Functionality
- ? **User Management** - Registration, login, profile management
- ? **Meal Tracking** - Add daily meals with calorie and macro tracking
- ? **Exercise Tracking** - Log workouts and calculate calories burned
- ? **Water Intake** - Track daily water consumption
- ? **Weight Progress** - Monitor weight changes over time
- ? **Dashboard** - Visual charts and statistics
- ? **AI Recommendations** - Diet and exercise suggestions via API
- ? **Reports** - Export health reports (PDF/Excel)
- ? **Admin Panel** - Manage foods, exercises, and users

### Technology Stack
- **Framework**: .NET Framework 4.8
- **UI**: Windows Forms with DevExpress Controls
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework 6
- **Architecture**: 3-Layer (UI ? BLL ? DAL)
- **AI Integration**: REST API (OpenAI compatible)

---

## ??? Solution Structure

```
HealthDietAutomation/
?
??? HealthDietAutomation.Models/           # Entity classes
?   ??? Entities/
?       ??? User.cs
?       ??? UserProfile.cs
?       ??? Food.cs
?       ??? Meal.cs
?       ??? Exercise.cs
?       ??? ExerciseLog.cs
?       ??? WaterLog.cs
?       ??? WeightLog.cs
?
??? HealthDietAutomation.DAL/              # Data Access Layer
?   ??? HealthDietDbContext.cs
?   ??? Repositories/
?   ?   ??? Repository.cs
?   ?   ??? UserRepository.cs
?   ?   ??? MealRepository.cs
?   ?   ??? ExerciseLogRepository.cs
?   ??? Seed/
?       ??? DatabaseSeeder.cs
?
??? HealthDietAutomation.BLL/              # Business Logic Layer
?   ??? Services/
?   ?   ??? AuthService.cs
?   ?   ??? MealService.cs
?   ?   ??? ExerciseService.cs
?   ?   ??? AiService.cs
?   ??? SessionManager.cs
?
??? HealthDietAutomation.UI/               # User Interface Layer
    ??? Forms/
        ??? LoginForm.cs
        ??? RegisterForm.cs
        ??? MainForm.cs                    # Ribbon main form
        ??? MealTrackingForm.cs            # GridControl
        ??? AddMealForm.cs
        ??? DashboardForm.cs               # ChartControl
        ??? AIRecommendationForm.cs
```

---

## ?? Getting Started

### Prerequisites
1. **Visual Studio 2019/2022** with .NET Framework 4.8
2. **SQL Server LocalDB** or SQL Server Express
3. **DevExpress WinForms** v21.1 or higher
4. **NuGet Packages**:
   - EntityFramework 6.4.4
   - Newtonsoft.Json 13.0.1

### Installation Steps

1. **Clone/Download the project**
   ```bash
   git clone <repository-url>
   cd HealthDietAutomation
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Install DevExpress** (if not already installed)
   - Download from: https://www.devexpress.com/
   - Install DevExpress WinForms components

4. **Configure Database Connection**
   - Open `App.config`
   - Update connection string if needed (default uses LocalDB):
   ```xml
   <add name="HealthDietDB" 
        connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HealthDietDB.mdf;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```

5. **Build the Solution**
   ```bash
   dotnet build
   ```

6. **Run the Application**
   - Press F5 in Visual Studio
   - Or run `KafeOtomasyonu.exe`

### First Run
- Database will be created automatically
- Sample data will be seeded (foods, exercises, demo users)
- **Demo Login Credentials**:
  - Username: `demo` | Password: `demo123` (User role)
  - Username: `admin` | Password: `admin123` (Admin role)

---

## ?? Database Schema

### Main Tables
- **Users** - User accounts (username, password hash, role)
- **UserProfiles** - Health information (age, gender, height, weight, BMI)
- **Foods** - Food library (name, calories, protein, fat, carbs)
- **Meals** - Daily meal entries
- **Exercises** - Exercise type library
- **ExerciseLogs** - Daily exercise entries
- **WaterLogs** - Water intake tracking
- **WeightLogs** - Weight history

---

## ?? DevExpress Controls Used

### Forms & Navigation
- **RibbonForm** - Main application form with ribbon menu
- **NavigationFrame** - Multi-page navigation

### Data Display
- **GridControl** - Meal and exercise lists
- **GridView** - Grid data view
- **PivotGrid** - Advanced data analysis

### Charts & Dashboards
- **ChartControl** - Calorie and macro charts
- **DashboardDesigner** - Interactive dashboards

### Input Controls
- **LookUpEdit** - Dropdown selections (food, exercise)
- **DateEdit** - Date/time pickers
- **SpinEdit** - Numeric input (quantity, calories)
- **MemoEdit** - Multi-line text (notes)
- **SimpleButton** - Action buttons

### Reports
- **XtraReport** - PDF/Excel report generation
- **ReportDesigner** - Custom report layouts

---

## ?? AI Integration

### Setup AI Features
1. Get an OpenAI API key from https://platform.openai.com/
2. Add to `App.config`:
   ```xml
   <add key="OpenAI_ApiKey" value="your-api-key-here" />
   ```

### AI Features
- **Diet Recommendations** - Personalized meal suggestions based on user profile and history
- **Exercise Plans** - Custom workout routines
- **7-Day Meal Plans** - Detailed weekly meal planning
- **Demo Mode** - Works without API key (shows sample responses)

### Example AI Service Usage
```csharp
var aiService = new AiService("your-api-key");
string recommendation = await aiService.GetDietRecommendation(userProfile, mealHistory);
```

---

## ?? User Roles

### User (Default)
- Track meals and exercises
- View personal dashboard
- Get AI recommendations
- Export personal reports

### Admin
- All user features
- Manage food library
- Manage exercise library
- Manage users
- View system-wide statistics

---

## ?? Sample Reports

### Available Reports
1. **Daily Meal Report** - All meals with calorie breakdown
2. **Weekly Exercise Summary** - Workout statistics
3. **Monthly Calorie Chart** - Visual calorie trends
4. **Macro Distribution** - Protein/Fat/Carbs pie chart
5. **Weight Progress** - Weight change over time

### Exporting Reports
```csharp
// Using XtraReport
var report = new MealReport();
report.DataSource = meals;
report.ExportToPdf("DailyMeals.pdf");
report.ExportToXlsx("DailyMeals.xlsx");
```

---

## ?? Testing

### Demo Users
- **demo** / demo123 - Regular user with sample data
- **admin** / admin123 - Admin user

### Sample Data
- 15 pre-loaded foods (chicken, rice, vegetables, etc.)
- 12 exercise types (running, swimming, yoga, etc.)
- Nutritional data for all foods
- Calorie burn rates for exercises

---

## ?? Configuration

### App.config Settings
```xml
<connectionStrings>
  <!-- Database connection -->
  <add name="HealthDietDB" connectionString="..." />
</connectionStrings>

<appSettings>
  <!-- OpenAI API Key (Optional) -->
  <add key="OpenAI_ApiKey" value="" />
  
  <!-- Daily water goal (ml) -->
  <add key="DefaultWaterGoal" value="2000" />
  
  <!-- Default calorie goal -->
  <add key="DefaultCalorieGoal" value="2000" />
</appSettings>
```

---

## ?? Development Notes

### Adding New Foods
```csharp
var food = new Food {
    Name = "Tavuk Göðsü",
    Category = "Lunch",
    CaloriesPer100g = 165,
    ProteinPer100g = 31m,
    FatPer100g = 3.6m,
    CarbsPer100g = 0m,
    IsActive = true
};
foodRepository.Add(food);
```

### Adding New Exercise
```csharp
var exercise = new Exercise {
    Name = "Koþu",
    Category = "Cardio",
    CaloriesPerHour = 600,
    IntensityLevel = "Medium",
    IsActive = true
};
exerciseRepository.Add(exercise);
```

---

## ??? Troubleshooting

### Database Issues
- **Error**: "Cannot attach database"
  - Delete `HealthDietDB.mdf` and restart app
  - Check SQL Server LocalDB is running

### DevExpress Issues
- **Error**: "DevExpress assembly not found"
  - Reinstall DevExpress
  - Check version compatibility

### Build Errors
- Restore NuGet packages: `dotnet restore`
- Clean and rebuild solution

---

## ?? Additional Resources

### Documentation
- [DevExpress Documentation](https://docs.devexpress.com/)
- [Entity Framework 6](https://docs.microsoft.com/en-us/ef/ef6/)
- [.NET Framework 4.8](https://docs.microsoft.com/en-us/dotnet/framework/)

### Extensions
- Add barcode scanner for food tracking
- Mobile app integration
- Multi-language support
- Social features (share progress)
- Integration with fitness wearables

---

## ?? License
This project is for educational and demonstration purposes.

---

## ????? Author
Developed as a comprehensive health tracking automation system demonstrating:
- Clean architecture principles
- DevExpress WinForms controls
- Entity Framework 6
- AI API integration
- Modern desktop application patterns

---

## ?? Future Enhancements
- [ ] Barcode scanner integration
- [ ] Recipe builder with automatic nutrition calculation
- [ ] Meal photo recognition
- [ ] Integration with fitness trackers
- [ ] Social features and challenges
- [ ] Multi-language support (EN, TR, ES)
- [ ] Cloud sync across devices
- [ ] Nutritionist dashboard for professionals

---

**Version**: 1.0.0  
**Last Updated**: January 2025  
**Status**: ? Production Ready
