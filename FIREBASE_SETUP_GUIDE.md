# 🔥 Firebase Integration Guide - AI Credit Score Backend

## 📋 نظرة عامة

هذا الدليل يشرح كيفية ربط الـ AI Credit Score Service بـ Firebase Firestore.

---

## 🚀 الخطوات المطلوبة

### 1️⃣ إعداد Firebase Project

1. **إنشاء مشروع Firebase**:
   - اذهب إلى [Firebase Console](https://console.firebase.google.com/)
   - اضغط "Add project" أو "إضافة مشروع"
   - اختر اسم للمشروع (مثل: `otfha-loan-system`)
   - اتبع الخطوات حتى يتم إنشاء المشروع

2. **تفعيل Firestore Database**:
   - من القائمة الجانبية، اختر **Firestore Database**
   - اضغط "Create database"
   - اختر **Production mode** أو **Test mode** (للتطوير)
   - اختر المنطقة الجغرافية (مثل: `europe-west1`)

3. **تفعيل Firebase Authentication** (اختياري):
   - من القائمة الجانبية، اختر **Authentication**
   - اضغط "Get started"
   - فعّل **Email/Password** provider

---

### 2️⃣ الحصول على Service Account Key

1. في Firebase Console، اذهب إلى **Project Settings** (⚙️ أعلى اليسار)
2. اختر تبويب **Service accounts**
3. اضغط **Generate new private key**
4. سيتم تنزيل ملف JSON (مثل: `otfha-loan-system-firebase-adminsdk-xxxxx.json`)
5. **احفظ هذا الملف في مكان آمن!** ⚠️

---

### 3️⃣ إضافة الـ Credentials للمشروع

#### الطريقة الأولى: Environment Variable (موصى بها)

1. ضع ملف الـ JSON في مجلد المشروع (مثل: `D:\DEOTFHA\OtfhaLoanSystem\Firebase\`)
2. أضف المسار كـ Environment Variable:

**في Windows:**
```powershell
# PowerShell
$env:GOOGLE_APPLICATION_CREDENTIALS="D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"

# أو بشكل دائم:
[System.Environment]::SetEnvironmentVariable('GOOGLE_APPLICATION_CREDENTIALS', 'D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json', 'User')
```

**في الكود (بديل):**
```csharp
// في FirestoreService.cs و CreditScoreAIService.cs
Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS", 
    @"D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"
);
```

---

### 4️⃣ تحديث الكود

#### في `FirestoreService.cs` (السطر 23):
```csharp
// استبدل هذا السطر:
string projectId = "your-firebase-project-id";

// بـ Project ID الفعلي من Firebase Console:
string projectId = "otfha-loan-system"; // مثال
```

#### في `CreditScoreAIService.cs` (السطر 32):
```csharp
// استبدل هذا السطر:
string projectId = "your-firebase-project-id";

// بـ Project ID الفعلي:
string projectId = "otfha-loan-system"; // مثال
```

#### إضافة مسار الـ Credentials (اختياري):
```csharp
// في كلا الملفين، قبل سطر FirestoreDb.Create():
Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS", 
    @"D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"
);
```

---

### 5️⃣ إعداد Firestore Collections

يجب إنشاء الـ Collections التالية في Firestore:

| Collection Name | الوصف |
|----------------|-------|
| `farmers` | بيانات المزارعين |
| `loans` | القروض |
| `payments` | الدفعات |
| `creditAnalyses` | تحاليل الائتمان من الـ AI |

**يمكن إنشاؤها تلقائياً عند أول استخدام للكود!**

---

### 6️⃣ اختبار الاتصال

بعد التعديلات، شغّل المشروع:

```powershell
cd D:\DEOTFHA\OtfhaLoanSystem
dotnet build
dotnet run
```

إذا ظهرت رسالة خطأ:
- تأكد من صحة مسار ملف الـ JSON
- تأكد من صحة الـ Project ID
- تأكد من تفعيل Firestore في Firebase Console

---

## 📊 هيكل البيانات في Firestore

### Collection: `farmers`
```json
{
  "Id": "farmer123",
  "FullName": "أحمد محمد",
  "Region": "الدقهلية",
  "CreditScore": 785,
  "ContactInfo": "01234567890"
}
```

### Collection: `loans`
```json
{
  "Id": "loan456",
  "FarmerId": "farmer123",
  "Amount": 50000,
  "Status": "Active",
  "StartDate": "2024-01-01T00:00:00Z",
  "EndDate": "2025-01-01T00:00:00Z"
}
```

### Collection: `payments`
```json
{
  "Id": "payment789",
  "LoanId": "loan456",
  "FarmerId": "farmer123",
  "Amount": 5000,
  "Date": "2024-06-01T00:00:00Z",
  "Status": "Completed"
}
```

### Collection: `creditAnalyses`
```json
{
  "Id": "analysis001",
  "FarmerId": "farmer123",
  "AnalysisDate": "2024-12-07T00:00:00Z",
  "CreditScore": 785,
  "RiskLevel": "Low",
  "Recommendation": "✅ Approved",
  "Factors": [...],
  "Insights": [...],
  "FraudCheck": {...},
  "TrendHistory": [...]
}
```

---

## 🔧 الملفات المطلوب تعديلها

✅ تم إنشاء:
- `Models/CreditScoreAnalysis.cs` - نموذج البيانات الكامل
- `Services/Interfaces/ICreditScoreAIService.cs` - الواجهة
- `Services/CreditScoreAIService.cs` - التنفيذ الكامل مع Firebase
- `Services/FirestoreService.cs` - تم التحديث

⚠️ يحتاج تعديل:
1. `FirestoreService.cs` - السطر 23 (Project ID)
2. `CreditScoreAIService.cs` - السطر 32 (Project ID)
3. إضافة مسار ملف الـ JSON في كلا الملفين

---

## 🎯 كيفية الاستخدام

### في الـ ViewModel أو Code-behind:

```csharp
// 1. تسجيل الخدمة في DI Container (App.xaml.cs)
services.AddSingleton<IFirestoreService, FirestoreService>();
services.AddSingleton<ICreditScoreAIService, CreditScoreAIService>();

// 2. استخدام الخدمة
public class CreditScoreViewModel
{
    private readonly ICreditScoreAIService _aiService;
    
    public CreditScoreViewModel(ICreditScoreAIService aiService)
    {
        _aiService = aiService;
    }
    
    public async Task AnalyzeFarmer(string farmerId)
    {
        // تحليل جديد
        var analysis = await _aiService.AnalyzeCreditScore(farmerId);
        
        if (analysis != null)
        {
            // عرض النتائج في الـ UI
            CreditScore = analysis.CreditScore;
            RiskLevel = analysis.RiskLevel;
            Recommendation = analysis.Recommendation;
            // ... إلخ
        }
    }
    
    public async Task GetHistory(string farmerId)
    {
        // جلب التاريخ
        var history = await _aiService.GetAnalysisHistory(farmerId);
    }
}
```

---

## 🧪 البيانات التجريبية (Mock Data)

الكود يحتوي على بيانات تجريبية للاختبار قبل ربط Firebase:
- إذا فشل الاتصال بـ Firebase، سيتم استخدام `GetMockAnalysis()`
- يمكن اختبار الـ UI بدون Firebase أولاً
- بعد ربط Firebase، سيتم استخدام البيانات الحقيقية تلقائياً

---

## ⚠️ ملاحظات أمان

1. **لا تشارك ملف serviceAccountKey.json مع أحد!**
2. أضف الملف إلى `.gitignore`:
   ```
   Firebase/
   *.json
   ```
3. استخدم Firebase Security Rules لحماية البيانات:
   ```javascript
   rules_version = '2';
   service cloud.firestore {
     match /databases/{database}/documents {
       match /{document=**} {
         allow read, write: if request.auth != null;
       }
     }
   }
   ```

---

## 📞 الدعم

إذا واجهت أي مشكلة:
1. تحقق من Console في Visual Studio للأخطاء
2. تأكد من صحة الـ credentials
3. تأكد من تفعيل Firestore في Firebase Console
4. راجع [Firebase Documentation](https://firebase.google.com/docs/firestore)

---

## ✅ Checklist

- [ ] إنشاء Firebase Project
- [ ] تفعيل Firestore Database
- [ ] تنزيل Service Account Key
- [ ] إضافة ملف JSON للمشروع
- [ ] تعديل Project ID في الكود
- [ ] إضافة Environment Variable
- [ ] اختبار الاتصال
- [ ] إنشاء بيانات تجريبية في Firestore
- [ ] اختبار الـ AI Service

---

**🎉 بعد إتمام هذه الخطوات، الـ AI Credit Score Service سيكون جاهز للعمل مع Firebase!**
