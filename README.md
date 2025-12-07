# 🌾 O'TFha Loan Management System - Desktop Application

**WPF Desktop Application with Firebase Backend for Agricultural Loan Management**

![C#](https://img.shields.io/badge/C%23-10.0-239120?logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-Windows-0078D4?logo=windows&logoColor=white)
![Firebase](https://img.shields.io/badge/Firebase-Firestore-FFCA28?logo=firebase&logoColor=black)

---

## 📋 Table of Contents

- [🌟 Overview](#-overview)
- [🚀 Quick Start](#-quick-start)
- [📁 Project Structure](#-project-structure)
- [🔧 Features](#-features)
- [🔐 Firebase Setup](#-firebase-setup)
- [🛠️ Development](#️-development)
- [🚨 Troubleshooting](#-troubleshooting)
- [🔄 Deployment](#-deployment)
- [🤝 Contributing](#-contributing)

---

## 🌟 Overview

**O'TFha Loan Management System** is a comprehensive desktop application designed for agricultural financial institutions to manage farmer loans, credit scoring, and financial operations. Built with modern WPF and MVVM architecture, it provides seamless loan processing, AI-powered credit analysis, and multi-role dashboards.

### Tech Stack

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Framework** | WPF (.NET 8.0) | Desktop UI framework |
| **Architecture** | MVVM + DI | Clean separation of concerns |
| **Database** | Firebase Firestore | Cloud NoSQL database |
| **Authentication** | Firebase Auth | User management |
| **Storage** | Firebase Storage | Document storage |
| **UI Toolkit** | CommunityToolkit.Mvvm | MVVM helpers |
| **DI Container** | Microsoft.Extensions.DependencyInjection | Dependency injection |

### Key Features

✅ **Multi-Role System**: Admin, Loan Officer, and Farmer roles  
✅ **AI Credit Scoring**: Intelligent credit analysis with 6 evaluation factors  
✅ **Loan Management**: Complete loan lifecycle from application to repayment  
✅ **Real-time Sync**: Firebase Firestore real-time updates  
✅ **Document Management**: Upload and manage loan documents  
✅ **Analytics Dashboard**: Comprehensive financial analytics  
✅ **Audit Logging**: Complete system activity tracking  

---

## 🚀 Quick Start

### Prerequisites

- **Windows 10/11** (64-bit)
- **.NET 8.0 SDK** or higher ([Download](https://dotnet.microsoft.com/download))
- **Visual Studio 2022** (Community or higher) with WPF workload
- **Firebase Account** with configured project
- **Git** for version control

### 1. Clone & Install

```powershell
# Clone the repository
git clone https://github.com/yourusername/otfha-loan-system.git
cd otfha-loan-system

# Restore NuGet packages
dotnet restore

# Or open in Visual Studio and restore packages
```

### 2. Firebase Configuration

#### Create Firebase Project

1. Go to [Firebase Console](https://console.firebase.google.com/)
2. Create new project: `otfha-loan-system`
3. Enable services:
   - ✅ **Authentication** (Email/Password)
   - ✅ **Firestore Database** (Production mode)
   - ✅ **Storage**

#### Get Service Account Key

1. Go to **Project Settings** → **Service Accounts**
2. Click **"Generate New Private Key"**
3. Save the JSON file as `serviceAccountKey.json`
4. Place it in: `D:\DEOTFHA\OtfhaLoanSystem\Firebase\`

#### Update Configuration

**In `Services/FirestoreService.cs` (Line 25):**
```csharp
// Replace with your Firebase Project ID
string projectId = "otfha-loan-system"; // Your actual project ID
```

**In `Services/CreditScoreAIService.cs` (Line 34):**
```csharp
// Replace with your Firebase Project ID
string projectId = "otfha-loan-system"; // Your actual project ID
```

**Add credentials path in both files (before `FirestoreDb.Create()`):**
```csharp
Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS", 
    @"D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"
);
```

### 3. Build & Run

```powershell
# Build the project
dotnet build

# Run the application
dotnet run

# Or press F5 in Visual Studio
```

**Default Login:**
- Email: `admin@otfha.com`
- Password: `admin123`

---

## 📁 Project Structure

```
OtfhaLoanSystem/
├── Models/                          # Data models
│   ├── User.cs                     # User entity
│   ├── Farmer.cs                   # Farmer profile
│   ├── Loan.cs                     # Loan entity
│   ├── Payment.cs                  # Payment records
│   ├── LogEntry.cs                 # Audit logs
│   ├── Notification.cs             # System notifications
│   └── CreditScoreAnalysis.cs      # AI credit analysis model
│
├── Services/                        # Business logic layer
│   ├── Interfaces/
│   │   ├── IAuthenticationService.cs
│   │   ├── IFirestoreService.cs
│   │   ├── INavigationService.cs
│   │   ├── IDialogService.cs
│   │   └── ICreditScoreAIService.cs
│   │
│   ├── AuthenticationService.cs     # User authentication
│   ├── FirestoreService.cs          # Firestore operations
│   ├── NavigationService.cs         # Page navigation
│   ├── DialogService.cs             # Dialog management
│   └── CreditScoreAIService.cs      # AI credit scoring
│
├── ViewModels/                      # MVVM ViewModels
│   ├── ViewModelBase.cs            # Base ViewModel
│   ├── MainViewModel.cs            # Main window VM
│   ├── LoginViewModel.cs           # Login page VM
│   │
│   ├── Admin/
│   │   └── AdminDashboardViewModel.cs
│   │
│   ├── LoanOfficer/
│   │   ├── LoanManagementViewModel.cs
│   │   ├── NewLoanApplicationViewModel.cs
│   │   ├── CreditScoreAIViewModel.cs
│   │   ├── PaymentsViewModel.cs
│   │   ├── AnalyticsViewModel.cs
│   │   ├── NotificationsViewModel.cs
│   │   ├── SystemLogsViewModel.cs
│   │   └── UsersRolesViewModel.cs
│   │
│   └── Shared/
│       └── SidebarViewModel.cs
│
├── Views/                           # WPF Views (XAML)
│   ├── MainWindow.xaml             # Main application window
│   ├── LoginView.xaml              # Login page
│   │
│   ├── Admin/
│   │   └── DashboardHome.xaml      # Admin dashboard
│   │
│   └── LoanOfficer/
│       ├── LoanManagementView.xaml
│       ├── NewLoanApplication.xaml
│       ├── CreditScoreAIView.xaml  # AI Credit Analysis
│       ├── FarmerProfileView.xaml
│       ├── PaymentsView.xaml
│       ├── AnalyticsRiskView.xaml
│       ├── NotificationsView.xaml
│       ├── SystemLogsView.xaml
│       └── UsersRolesView.xaml
│
├── Stores/                          # State management
│   └── UserStore.cs                # Current user state
│
├── Helpers/                         # Utility classes
│   └── (Helper classes)
│
├── Resources/                       # Application resources
│   └── Styles.xaml                 # Shared styles
│
├── Firebase/                        # Firebase credentials
│   └── serviceAccountKey.json      # ⚠️ NOT in Git
│
├── App.xaml                        # Application definition
├── App.xaml.cs                     # App startup & DI config
│
├── OtfhaLoanSystem.csproj          # Project file
├── README.md                       # This file
├── FIREBASE_SETUP_GUIDE.md         # Firebase setup guide
├── UI_BINDING_GUIDE.md             # UI binding guide
├── AI_BACKEND_README.md            # AI service documentation
└── QUICK_START.md                  # Quick start guide

NOT IN GIT:
├── bin/                            # Build output
├── obj/                            # Build cache
├── Firebase/serviceAccountKey.json # Firebase credentials
└── .vs/                            # Visual Studio cache
```

---

## 🔧 Features

### ✅ Implemented Features

#### 🔐 Authentication & Authorization

- **Multi-role system**: Admin, Loan Officer, Farmer
- **Firebase Authentication** integration
- **Role-based access control** (RBAC)
- **Secure login/logout**
- **Session management**

#### 💰 Loan Management

- **New loan applications** with complete farmer information
- **Loan approval workflow**
- **Loan tracking** and status updates
- **Payment scheduling**
- **Loan history** and reporting
- **Document upload** and management

#### 🤖 AI Credit Scoring

**Intelligent credit analysis with 6 evaluation factors:**

| Factor | Weight | Description |
|--------|--------|-------------|
| **Payment History** | 35% | On-time payment record |
| **Farm Performance** | 25% | Productivity and yield |
| **O'tFha Data** | 15% | Platform engagement |
| **Debt to Income** | 15% | Financial capacity |
| **Credit Age** | 5% | Credit history length |
| **Crop Diversity** | 5% | Risk diversification |

**Features:**
- ✅ Real-time credit score calculation (300-900 scale)
- ✅ Risk level assessment (Low/Medium/High)
- ✅ Predictive insights and recommendations
- ✅ Fraud detection system
- ✅ Historical trend analysis
- ✅ Automated report generation

#### 👥 Farmer Management

- **Farmer profiles** with complete information
- **Farm details** and crop information
- **Contact management**
- **Credit history** tracking
- **Document repository**

#### 💳 Payment Processing

- **Payment recording** and tracking
- **Payment schedules**
- **Late payment alerts**
- **Payment history** reports
- **Outstanding balance** tracking

#### 📊 Analytics & Reporting

- **Loan portfolio** overview
- **Default rate** analysis
- **Revenue tracking**
- **Disbursement vs. collection** charts
- **Branch performance** metrics
- **Custom date range** filtering

#### 🔔 Notifications System

- **Real-time notifications**
- **Loan status updates**
- **Payment reminders**
- **System alerts**
- **Notification history**

#### 📝 Audit Logging

- **Complete activity tracking**
- **User action logs**
- **System event logs**
- **Searchable log history**
- **Export capabilities**

#### 👤 User Management

- **User creation** and management
- **Role assignment**
- **Permission management**
- **User activity** monitoring

---

## 🔐 Firebase Setup

### Firestore Database Structure

```
users/
  {userId}/
    - email: string
    - name: string
    - role: "admin" | "loanOfficer" | "farmer"
    - createdAt: timestamp
    - phone?: string
    - branch?: string

farmers/
  {farmerId}/
    - id: string
    - fullName: string
    - region: string
    - creditScore: number
    - contactInfo: string
    - farmSize?: number
    - crops?: string[]
    - createdAt: timestamp

loans/
  {loanId}/
    - id: string
    - farmerId: string
    - amount: number
    - status: "pending" | "approved" | "active" | "completed" | "rejected"
    - startDate: timestamp
    - endDate: timestamp
    - interestRate: number
    - purpose: string
    - createdAt: timestamp

payments/
  {paymentId}/
    - id: string
    - loanId: string
    - farmerId: string
    - amount: number
    - date: timestamp
    - status: "completed" | "pending" | "failed"
    - method: string

creditAnalyses/
  {analysisId}/
    - id: string
    - farmerId: string
    - analysisDate: timestamp
    - creditScore: number (300-900)
    - riskLevel: "Low" | "Medium" | "High"
    - recommendation: string
    - factors: array
    - insights: array
    - fraudCheck: object
    - trendHistory: array

notifications/
  {notificationId}/
    - userId: string
    - title: string
    - message: string
    - type: "info" | "warning" | "success" | "error"
    - read: boolean
    - createdAt: timestamp

logs/
  {logId}/
    - userId: string
    - action: string
    - module: string
    - timestamp: timestamp
    - details?: string
```

### Firestore Security Rules

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    
    // Helper functions
    function isAuthenticated() {
      return request.auth != null;
    }
    
    function hasRole(role) {
      return isAuthenticated() && 
             get(/databases/$(database)/documents/users/$(request.auth.uid)).data.role == role;
    }
    
    function isOwner(userId) {
      return isAuthenticated() && request.auth.uid == userId;
    }
    
    // Users collection
    match /users/{userId} {
      allow read: if isAuthenticated();
      allow create: if isAuthenticated() && request.auth.uid == userId;
      allow update: if isOwner(userId) || hasRole('admin');
      allow delete: if hasRole('admin');
    }
    
    // Farmers collection
    match /farmers/{farmerId} {
      allow read: if isAuthenticated();
      allow create, update: if hasRole('admin') || hasRole('loanOfficer');
      allow delete: if hasRole('admin');
    }
    
    // Loans collection
    match /loans/{loanId} {
      allow read: if isAuthenticated();
      allow create, update: if hasRole('admin') || hasRole('loanOfficer');
      allow delete: if hasRole('admin');
    }
    
    // Payments collection
    match /payments/{paymentId} {
      allow read: if isAuthenticated();
      allow create, update: if hasRole('admin') || hasRole('loanOfficer');
      allow delete: if hasRole('admin');
    }
    
    // Credit Analyses collection
    match /creditAnalyses/{analysisId} {
      allow read: if isAuthenticated();
      allow create, update: if hasRole('admin') || hasRole('loanOfficer');
      allow delete: if hasRole('admin');
    }
    
    // Notifications collection
    match /notifications/{notificationId} {
      allow read: if isAuthenticated() && 
                     resource.data.userId == request.auth.uid;
      allow create: if hasRole('admin') || hasRole('loanOfficer');
      allow update: if isAuthenticated() && 
                       resource.data.userId == request.auth.uid;
      allow delete: if hasRole('admin');
    }
    
    // Logs collection
    match /logs/{logId} {
      allow read: if hasRole('admin');
      allow create: if isAuthenticated();
      allow update, delete: if false; // Logs are immutable
    }
  }
}
```

### Deploy Firestore Rules

```powershell
# Install Firebase CLI
npm install -g firebase-tools

# Login to Firebase
firebase login

# Initialize Firebase in project
firebase init firestore

# Deploy rules
firebase deploy --only firestore:rules

# Deploy indexes
firebase deploy --only firestore:indexes
```

---

## 🛠️ Development

### Development Environment Setup

#### Required Tools

1. **Visual Studio 2022** (Community or higher)
   - Workloads: .NET Desktop Development
   - Individual components: .NET 8.0 SDK

2. **Git** for version control

3. **Firebase CLI** (optional, for rules deployment)

### Building the Project

```powershell
# Clean solution
dotnet clean

# Restore packages
dotnet restore

# Build in Debug mode
dotnet build --configuration Debug

# Build in Release mode
dotnet build --configuration Release

# Run the application
dotnet run
```

### Code Quality

```powershell
# Format code (if using dotnet-format)
dotnet format

# Analyze code
dotnet build /p:TreatWarningsAsErrors=true

# Run in Debug mode with detailed output
dotnet run --configuration Debug --verbosity detailed
```

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `CommunityToolkit.Mvvm` | 8.4.0 | MVVM helpers |
| `Microsoft.Extensions.DependencyInjection` | 10.0.0 | DI container |
| `Google.Cloud.Firestore` | 4.0.0 | Firestore SDK |
| `FirebaseAuthentication.net` | 3.6.0 | Firebase Auth |

### Adding New Features

1. **Create Model** in `Models/`
2. **Create Service Interface** in `Services/Interfaces/`
3. **Implement Service** in `Services/`
4. **Create ViewModel** in `ViewModels/`
5. **Create View** in `Views/`
6. **Register in DI** in `App.xaml.cs`

**Example:**

```csharp
// In App.xaml.cs - ConfigureServices()
services.AddSingleton<IMyNewService, MyNewService>();
services.AddTransient<MyNewViewModel>();
```

---

## 🚨 Troubleshooting

### Build Issues

#### ❌ Build fails with Firebase errors

**Problem:** Firebase SDK not initialized

**Solution:**
```powershell
# 1. Check serviceAccountKey.json exists
Test-Path "D:\DEOTFHA\OtfhaLoanSystem\Firebase\serviceAccountKey.json"

# 2. Verify Project ID in code
# Check Services/FirestoreService.cs line 25
# Check Services/CreditScoreAIService.cs line 34

# 3. Rebuild
dotnet clean
dotnet build
```

#### ❌ NuGet package restore fails

**Problem:** Package source issues

**Solution:**
```powershell
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Or in Visual Studio: Tools → NuGet Package Manager → Package Manager Console
Update-Package -reinstall
```

#### ❌ XAML errors: "Property 'Padding' does not exist"

**Problem:** `StackPanel` doesn't support `Padding`

**Solution:** Already fixed in the codebase. If you encounter this:
```xml
<!-- ❌ Wrong -->
<StackPanel Padding="20">
    <TextBlock Text="Content"/>
</StackPanel>

<!-- ✅ Correct -->
<Border Padding="20">
    <StackPanel>
        <TextBlock Text="Content"/>
    </StackPanel>
</Border>
```

### Runtime Issues

#### ❌ Application crashes on startup

**Problem:** DI configuration error

**Solution:**
```csharp
// Check App.xaml.cs - ConfigureServices()
// Ensure all services are registered:
services.AddSingleton<IFirestoreService, FirestoreService>();
services.AddSingleton<ICreditScoreAIService, CreditScoreAIService>();
services.AddSingleton<IAuthenticationService, AuthenticationService>();
services.AddSingleton<INavigationService, NavigationService>();
services.AddSingleton<IDialogService, DialogService>();
```

#### ❌ Firebase connection fails

**Problem:** Credentials or network issue

**Solution:**
```powershell
# 1. Check internet connection
Test-NetConnection -ComputerName firestore.googleapis.com -Port 443

# 2. Verify credentials path
$env:GOOGLE_APPLICATION_CREDENTIALS

# 3. Test Firebase connection
# Add this temporarily in FirestoreService constructor:
try {
    _db = FirestoreDb.Create(projectId);
    Console.WriteLine("✅ Firebase connected successfully!");
} catch (Exception ex) {
    Console.WriteLine($"❌ Firebase error: {ex.Message}");
}
```

#### ❌ Login fails with "User not found"

**Problem:** User doesn't exist in Firestore

**Solution:**
```powershell
# Create test user in Firebase Console:
# 1. Go to Firestore Database
# 2. Create collection: users
# 3. Add document with ID: (auto-generated)
# 4. Fields:
#    - email: "admin@otfha.com"
#    - name: "Admin User"
#    - role: "admin"
#    - createdAt: (timestamp)
```

### Performance Issues

#### ❌ Slow application startup

**Problem:** Too many Firestore queries on startup

**Solution:**
```csharp
// Use lazy loading in ViewModels
private ObservableCollection<Loan>? _loans;
public ObservableCollection<Loan> Loans
{
    get
    {
        if (_loans == null)
        {
            LoadLoansAsync(); // Load only when needed
        }
        return _loans ?? new();
    }
}
```

---

## 🔄 Deployment

### Creating Release Build

```powershell
# Build in Release mode
dotnet build --configuration Release

# Publish self-contained application
dotnet publish --configuration Release --runtime win-x64 --self-contained true

# Output location:
# bin\Release\net8.0-windows\win-x64\publish\
```

### Deployment Package

**Include in deployment:**
```
OtfhaLoanSystem/
├── OtfhaLoanSystem.exe          # Main executable
├── OtfhaLoanSystem.dll
├── *.dll                        # All dependency DLLs
├── Firebase/
│   └── serviceAccountKey.json   # ⚠️ Secure this file!
└── README.md
```

**⚠️ Security Notes:**
- **Never** commit `serviceAccountKey.json` to Git
- Store credentials securely on deployment machine
- Use environment variables for sensitive data
- Implement proper access controls

### Installation Instructions

1. **Extract** deployment package to desired location
2. **Place** `serviceAccountKey.json` in `Firebase/` folder
3. **Run** `OtfhaLoanSystem.exe`
4. **Login** with admin credentials

### System Requirements

- **OS:** Windows 10 (1809+) or Windows 11
- **RAM:** 4 GB minimum, 8 GB recommended
- **.NET:** .NET 8.0 Runtime (included in self-contained build)
- **Internet:** Required for Firebase connection
- **Screen:** 1366x768 minimum resolution

---

## 🤝 Contributing

We welcome contributions! Please follow these guidelines:

### How to Contribute

1. **Fork** the repository
2. **Create** a feature branch
   ```powershell
   git checkout -b feature/amazing-feature
   ```
3. **Make** your changes
4. **Test** thoroughly
5. **Commit** with clear messages
   ```powershell
   git commit -m "Add: New loan approval workflow"
   ```
6. **Push** to your fork
   ```powershell
   git push origin feature/amazing-feature
   ```
7. **Open** a Pull Request

### Code Style Guidelines

✅ **Follow C# conventions** - Use PascalCase for public members  
✅ **Use MVVM pattern** - Separate concerns properly  
✅ **Add XML comments** - Document public APIs  
✅ **Handle exceptions** - Use try-catch appropriately  
✅ **Use async/await** - For I/O operations  
✅ **Follow SOLID principles** - Keep code maintainable  

### Pull Request Checklist

- [ ] Code follows project style guidelines
- [ ] All builds succeed without errors
- [ ] No XAML errors in designer
- [ ] Tested on Windows 10 and 11
- [ ] Updated documentation if needed
- [ ] Added XML comments for new public APIs
- [ ] No hardcoded credentials

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---

## 🆘 Need Help?

### Common Issues

| Issue | Solution |
|-------|----------|
| Build errors | Run `dotnet clean` then `dotnet build` |
| Firebase errors | Verify `serviceAccountKey.json` and Project ID |
| XAML designer errors | Rebuild solution and restart Visual Studio |
| DI errors | Check service registration in `App.xaml.cs` |

### Get Support

- 📧 **Email:** support@otfha.com
- 🐛 **Bug Reports:** [GitHub Issues](https://github.com/yourusername/otfha-loan-system/issues)
- 📖 **Documentation:** See `FIREBASE_SETUP_GUIDE.md` and `UI_BINDING_GUIDE.md`

### Useful Resources

- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [MVVM Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [Firebase Documentation](https://firebase.google.com/docs)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

---

## 🎯 Roadmap

### Planned Features

- [ ] **Offline Mode** - Work without internet, sync later
- [ ] **PDF Report Generation** - Export loan reports
- [ ] **SMS Notifications** - Send payment reminders
- [ ] **Biometric Authentication** - Fingerprint/Face ID
- [ ] **Multi-language Support** - Arabic, English, French
- [ ] **Dark Mode** - Eye-friendly theme
- [ ] **Data Export** - Excel/CSV export
- [ ] **Advanced Analytics** - Machine learning insights

---

## 📊 Project Stats

- **Lines of Code:** ~15,000+
- **XAML Files:** 20+
- **C# Files:** 40+
- **Models:** 7
- **Services:** 5
- **ViewModels:** 15+
- **Views:** 20+

---

## 🙏 Acknowledgments

- **Firebase** - For excellent cloud services
- **Microsoft** - For WPF and .NET
- **CommunityToolkit** - For MVVM helpers
- **Contributors** - For their valuable contributions

---

## 📞 Contact

**O'TFha Development Team**

- 🌐 Website: [www.otfha.com](https://www.otfha.com)
- 📧 Email: dev@otfha.com
- 💼 LinkedIn: [O'TFha](https://linkedin.com/company/otfha)
- 🐦 Twitter: [@otfha](https://twitter.com/otfha)

---

**Ready to manage agricultural loans efficiently! 🌾**

*Start the application and empower farmers with financial services!*

---

**Built with ❤️ for the agricultural community**

[Website](#) • [Documentation](#) • [Report Bug](https://github.com/yourusername/otfha-loan-system/issues) • [Request Feature](https://github.com/yourusername/otfha-loan-system/issues)

---

*Last Updated: December 2024*
