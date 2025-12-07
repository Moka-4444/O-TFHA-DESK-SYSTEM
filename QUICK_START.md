# ⚡ Quick Start - للبدء السريع

## 🎯 للمطور (صاحبك)

### الخطوات الأساسية (3 خطوات فقط!)

---

## 1️⃣ ربط Firebase (5 دقائق)

### أ. احصل على Firebase Credentials:
1. اذهب إلى https://console.firebase.google.com/
2. اختر مشروعك أو أنشئ مشروع جديد
3. Project Settings ⚙️ → Service accounts
4. Generate new private key
5. احفظ الملف في: `D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json`

### ب. حدّث الكود:

**في `Services/FirestoreService.cs` السطر 23:**
```csharp
string projectId = "ضع-project-id-هنا"; // من Firebase Console
```

**في `Services/CreditScoreAIService.cs` السطر 32:**
```csharp
string projectId = "ضع-project-id-هنا"; // نفس الـ ID
```

**في كلا الملفين، قبل `FirestoreDb.Create()`:**
```csharp
Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS", 
    @"D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"
);
```

---

## 2️⃣ تسجيل الخدمات (دقيقة واحدة)

**في `App.xaml.cs`:**
```csharp
using OtfhaLoanSystem.Services;
using OtfhaLoanSystem.Services.Interfaces;
using OtfhaLoanSystem.ViewModels.LoanOfficer;

// في OnStartup:
services.AddSingleton<IFirestoreService, FirestoreService>();
services.AddSingleton<ICreditScoreAIService, CreditScoreAIService>();
services.AddTransient<CreditScoreAIViewModel>();
```

---

## 3️⃣ ربط الـ UI (5 دقائق)

**في `Views/LoanOfficer/CreditScoreAIView.xaml.cs`:**
```csharp
using OtfhaLoanSystem.Services;
using OtfhaLoanSystem.ViewModels.LoanOfficer;

public CreditScoreAIView()
{
    InitializeComponent();
    
    var firestoreService = new FirestoreService();
    var dialogService = new DialogService();
    var aiService = new CreditScoreAIService(firestoreService);
    var viewModel = new CreditScoreAIViewModel(aiService, dialogService);
    
    DataContext = viewModel;
}

private async void Page_Loaded(object sender, RoutedEventArgs e)
{
    // اختبار بمعرف تجريبي
    await ((CreditScoreAIViewModel)DataContext).LoadFarmerAnalysis("farmer123");
}
```

---

## ✅ اختبار

```powershell
cd D:\DEOTFHA\OtfhaLoanSystem
dotnet build
dotnet run
```

---

## 🎉 خلاص!

الكود شغال! إذا ظهرت بيانات في الـ UI، معناها كل حاجة تمام.

---

## 📚 للتفاصيل الكاملة:

- `AI_BACKEND_README.md` - الملخص الكامل
- `FIREBASE_SETUP_GUIDE.md` - دليل Firebase التفصيلي
- `UI_BINDING_GUIDE.md` - دليل ربط الـ UI التفصيلي

---

**بالتوفيق! 🚀**
