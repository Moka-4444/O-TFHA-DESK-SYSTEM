# 🎨 دليل ربط الـ UI بالـ AI Service

## 📋 نظرة عامة

هذا الدليل يشرح كيفية ربط واجهة المستخدم الموجودة (`CreditScoreAIView.xaml`) بالـ AI Service.

---

## 🔧 الخطوات المطلوبة

### 1️⃣ تسجيل الخدمات في DI Container

في ملف `App.xaml.cs`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using OtfhaLoanSystem.Services;
using OtfhaLoanSystem.Services.Interfaces;
using OtfhaLoanSystem.ViewModels.LoanOfficer;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // إعداد DI Container
        var services = new ServiceCollection();

        // تسجيل الخدمات
        services.AddSingleton<IFirestoreService, FirestoreService>();
        services.AddSingleton<ICreditScoreAIService, CreditScoreAIService>();
        services.AddSingleton<IDialogService, DialogService>();

        // تسجيل ViewModels
        services.AddTransient<CreditScoreAIViewModel>();

        // بناء ServiceProvider
        _serviceProvider = services.BuildServiceProvider();

        // فتح النافذة الرئيسية
        var mainWindow = new MainWindow();
        mainWindow.Show();
    }
}
```

---

### 2️⃣ ربط ViewModel بالـ View

#### الطريقة الأولى: في Code-behind

في ملف `CreditScoreAIView.xaml.cs`:

```csharp
using OtfhaLoanSystem.ViewModels.LoanOfficer;

public partial class CreditScoreAIView : Page
{
    private readonly CreditScoreAIViewModel _viewModel;

    public CreditScoreAIView(CreditScoreAIViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
    }

    // أو إذا لم يكن DI متاح:
    public CreditScoreAIView()
    {
        InitializeComponent();
        
        // إنشاء الخدمات يدوياً
        var firestoreService = new FirestoreService();
        var dialogService = new DialogService();
        var aiService = new CreditScoreAIService(firestoreService);
        
        _viewModel = new CreditScoreAIViewModel(aiService, dialogService);
        DataContext = _viewModel;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // تحميل بيانات تجريبية أو آخر تحليل
        await _viewModel.LoadLatestAnalysis("farmer123");
    }
}
```

---

### 3️⃣ تحديث الـ XAML للربط بالبيانات

في ملف `CreditScoreAIView.xaml`، استبدل القيم الثابتة بـ Bindings:

#### مثال 1: النتيجة الرئيسية

```xml
<!-- قبل -->
<TextBlock Text="785" FontSize="64" FontWeight="Bold" Foreground="White"/>

<!-- بعد -->
<TextBlock Text="{Binding CreditScore}" FontSize="64" FontWeight="Bold" Foreground="White"/>
```

#### مثال 2: مستوى المخاطر

```xml
<!-- قبل -->
<TextBlock Text="Low Risk" Foreground="White"/>

<!-- بعد -->
<TextBlock Text="{Binding RiskLevel}" Foreground="White"/>
```

#### مثال 3: العوامل (Factors)

```xml
<!-- قبل: عوامل ثابتة -->
<Grid Margin="0,0,0,15">
    <TextBlock Text="Payment History" Foreground="White" FontSize="14"/>
    <ProgressBar Value="95" Height="10"/>
    <TextBlock Text="95% Excellent" Foreground="#81C784"/>
</Grid>

<!-- بعد: ItemsControl مع Binding -->
<ItemsControl ItemsSource="{Binding Factors}">
    <ItemsControl.ItemTemplate>
        <DataTemplate>
            <Grid Margin="0,0,0,15">
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="150"/>
                    <ColumnDefinition Width="*"/>
                    <ColumnDefinition Width="120"/>
                </Grid.ColumnDefinitions>
                
                <TextBlock Text="{Binding Name}" Foreground="White" FontSize="14"/>
                
                <ProgressBar Grid.Column="1" 
                             Value="{Binding Score}" 
                             Height="10" 
                             Background="#33FFFFFF" 
                             Foreground="{Binding Color}" 
                             Margin="10,0">
                    <ProgressBar.Resources>
                        <Style TargetType="Border">
                            <Setter Property="CornerRadius" Value="5"/>
                        </Style>
                    </ProgressBar.Resources>
                </ProgressBar>
                
                <TextBlock Grid.Column="2" 
                           Foreground="#81C784" 
                           FontWeight="Bold" 
                           HorizontalAlignment="Right">
                    <Run Text="{Binding Score}"/>
                    <Run Text="% "/>
                    <Run Text="{Binding Rating}"/>
                </TextBlock>
            </Grid>
        </DataTemplate>
    </ItemsControl.ItemTemplate>
</ItemsControl>
```

#### مثال 4: الرؤى التنبؤية (Insights)

```xml
<ItemsControl ItemsSource="{Binding Insights}" Grid.Row="1">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <UniformGrid Columns="4"/>
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
    
    <ItemsControl.ItemTemplate>
        <DataTemplate>
            <Border Background="{Binding BackgroundColor}" 
                    CornerRadius="8" 
                    Padding="15" 
                    Margin="0,0,10,0">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <!-- Icon here -->
                        <TextBlock Text="{Binding Title}" 
                                   Foreground="{Binding Color}" 
                                   FontWeight="Bold" 
                                   FontSize="14" 
                                   Margin="10,0,0,0"/>
                    </StackPanel>
                    <TextBlock Text="{Binding Description}" 
                               Foreground="{Binding Color}" 
                               FontSize="12" 
                               TextWrapping="Wrap"/>
                </StackPanel>
            </Border>
        </DataTemplate>
    </ItemsControl.ItemTemplate>
</ItemsControl>
```

#### مثال 5: الأزرار

```xml
<!-- قبل -->
<Button Content="Generate Full Report" Background="#16A34A"/>

<!-- بعد -->
<Button Content="Generate Full Report" 
        Background="#16A34A"
        Command="{Binding GenerateFullReportCommand}"
        IsEnabled="{Binding HasAnalysis}"/>

<Button Content="Export as PDF" 
        Background="#2563EB"
        Command="{Binding ExportAsPdfCommand}"
        IsEnabled="{Binding HasAnalysis}"/>

<Button Content="View History" 
        Background="#F3F4F6"
        Command="{Binding ViewHistoryCommand}"/>
```

#### مثال 6: Loading Indicator

```xml
<!-- إضافة في أعلى الصفحة -->
<Grid Visibility="{Binding IsLoading, Converter={StaticResource BoolToVisibilityConverter}}">
    <Border Background="#80000000"/>
    <StackPanel VerticalAlignment="Center" HorizontalAlignment="Center">
        <ProgressBar IsIndeterminate="True" Width="200" Height="20"/>
        <TextBlock Text="جاري التحليل..." 
                   Foreground="White" 
                   FontSize="16" 
                   Margin="0,10,0,0"
                   HorizontalAlignment="Center"/>
    </StackPanel>
</Grid>
```

---

### 4️⃣ إضافة Converters (إذا لزم الأمر)

في `App.xaml` أو في Resources الخاصة بالصفحة:

```xml
<Application.Resources>
    <BooleanToVisibilityConverter x:Key="BoolToVisibilityConverter"/>
    
    <!-- Converter للألوان -->
    <local:RiskLevelToColorConverter x:Key="RiskLevelToColorConverter"/>
</Application.Resources>
```

وإنشاء الـ Converter:

```csharp
public class RiskLevelToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string riskLevel)
        {
            return riskLevel switch
            {
                "Low" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A")),
                "Medium" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B")),
                "High" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626")),
                _ => new SolidColorBrush(Colors.Gray)
            };
        }
        return new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
```

---

### 5️⃣ إضافة حقل إدخال لمعرف المزارع

في أعلى الصفحة، أضف:

```xml
<StackPanel Orientation="Horizontal" Margin="0,0,0,20">
    <TextBlock Text="معرف المزارع:" 
               VerticalAlignment="Center" 
               Margin="0,0,10,0"
               FontSize="14"
               FontWeight="SemiBold"/>
    
    <TextBox Text="{Binding FarmerId, UpdateSourceTrigger=PropertyChanged}" 
             Width="200" 
             Padding="8"
             FontSize="14"/>
    
    <Button Content="تحليل" 
            Command="{Binding AnalyzeCreditScoreCommand}"
            Background="#16A34A"
            Foreground="White"
            Padding="15,8"
            Margin="10,0,0,0"
            FontWeight="SemiBold">
        <Button.Resources>
            <Style TargetType="Border">
                <Setter Property="CornerRadius" Value="6"/>
            </Style>
        </Button.Resources>
    </Button>
    
    <Button Content="إعادة الحساب" 
            Command="{Binding RecalculateScoreCommand}"
            Background="#2563EB"
            Foreground="White"
            Padding="15,8"
            Margin="10,0,0,0"
            FontWeight="SemiBold">
        <Button.Resources>
            <Style TargetType="Border">
                <Setter Property="CornerRadius" Value="6"/>
            </Style>
        </Button.Resources>
    </Button>
</StackPanel>
```

---

## 🎯 مثال كامل للاستخدام

### في Code-behind:

```csharp
public partial class CreditScoreAIView : Page
{
    private readonly CreditScoreAIViewModel _viewModel;

    public CreditScoreAIView()
    {
        InitializeComponent();
        
        // إعداد الخدمات
        var firestoreService = new FirestoreService();
        var dialogService = new DialogService();
        var aiService = new CreditScoreAIService(firestoreService);
        
        // إعداد ViewModel
        _viewModel = new CreditScoreAIViewModel(aiService, dialogService);
        DataContext = _viewModel;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // تحميل تحليل تجريبي
        await _viewModel.LoadFarmerAnalysis("farmer123");
    }
}
```

---

## 🧪 اختبار الربط

1. **بدون Firebase** (بيانات تجريبية):
   - شغّل المشروع
   - ادخل أي معرف مزارع
   - اضغط "تحليل"
   - سيظهر التحليل التجريبي

2. **مع Firebase**:
   - اتبع خطوات `FIREBASE_SETUP_GUIDE.md`
   - أضف بيانات حقيقية في Firestore
   - شغّل المشروع
   - ادخل معرف مزارع حقيقي
   - اضغط "تحليل"
   - سيظهر التحليل الحقيقي من Firebase

---

## 📊 هيكل الملفات

```
OtfhaLoanSystem/
├── Models/
│   ├── CreditScoreAnalysis.cs ✅
│   ├── Farmer.cs ✅
│   ├── Loan.cs ✅
│   └── Payment.cs ✅
├── Services/
│   ├── Interfaces/
│   │   ├── ICreditScoreAIService.cs ✅
│   │   └── IFirestoreService.cs ✅
│   ├── CreditScoreAIService.cs ✅
│   └── FirestoreService.cs ✅
├── ViewModels/
│   └── LoanOfficer/
│       └── CreditScoreAIViewModel.cs ✅
├── Views/
│   └── LoanOfficer/
│       ├── CreditScoreAIView.xaml ✅
│       └── CreditScoreAIView.xaml.cs (يحتاج تحديث)
└── FIREBASE_SETUP_GUIDE.md ✅
```

---

## ✅ Checklist

- [ ] تسجيل الخدمات في DI Container
- [ ] إنشاء ViewModel
- [ ] ربط ViewModel بالـ View
- [ ] تحديث XAML بـ Bindings
- [ ] إضافة حقل إدخال معرف المزارع
- [ ] إضافة أزرار التحكم
- [ ] إضافة Loading Indicator
- [ ] اختبار مع بيانات تجريبية
- [ ] اختبار مع Firebase

---

**🎉 بعد إتمام هذه الخطوات، الـ UI سيكون مربوط بالكامل مع الـ AI Service!**
