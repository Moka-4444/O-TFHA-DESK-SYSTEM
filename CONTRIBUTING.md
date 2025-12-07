# Contributing to O'TFha Loan Management System

First off, thank you for considering contributing to O'TFha! 🎉

The following is a set of guidelines for contributing to this project. These are mostly guidelines, not rules. Use your best judgment, and feel free to propose changes to this document in a pull request.

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How Can I Contribute?](#how-can-i-contribute)
- [Development Setup](#development-setup)
- [Coding Guidelines](#coding-guidelines)
- [Commit Messages](#commit-messages)
- [Pull Request Process](#pull-request-process)

---

## Code of Conduct

This project and everyone participating in it is governed by our Code of Conduct. By participating, you are expected to uphold this code. Please report unacceptable behavior to dev@otfha.com.

### Our Pledge

We pledge to make participation in our project a harassment-free experience for everyone, regardless of age, body size, disability, ethnicity, gender identity and expression, level of experience, nationality, personal appearance, race, religion, or sexual identity and orientation.

---

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check the existing issues to avoid duplicates. When you create a bug report, include as many details as possible:

**Bug Report Template:**

```markdown
**Describe the bug**
A clear and concise description of what the bug is.

**To Reproduce**
Steps to reproduce the behavior:
1. Go to '...'
2. Click on '....'
3. Scroll down to '....'
4. See error

**Expected behavior**
A clear description of what you expected to happen.

**Screenshots**
If applicable, add screenshots to help explain your problem.

**Environment:**
 - OS: [e.g. Windows 11]
 - .NET Version: [e.g. 8.0]
 - Application Version: [e.g. 1.0.0]

**Additional context**
Add any other context about the problem here.
```

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion, include:

- **Clear title** describing the enhancement
- **Detailed description** of the proposed functionality
- **Why this enhancement would be useful** to most users
- **Possible implementation** if you have ideas

### Your First Code Contribution

Unsure where to begin? You can start by looking through `good-first-issue` and `help-wanted` issues:

- **Good first issues** - issues which should only require a few lines of code
- **Help wanted issues** - issues which should be a bit more involved

---

## Development Setup

### Prerequisites

1. **Visual Studio 2022** (Community or higher)
2. **.NET 8.0 SDK**
3. **Git**
4. **Firebase Account**

### Setup Steps

1. **Fork the repository**
   ```powershell
   # Clone your fork
   git clone https://github.com/YOUR_USERNAME/otfha-loan-system.git
   cd otfha-loan-system
   ```

2. **Add upstream remote**
   ```powershell
   git remote add upstream https://github.com/ORIGINAL_OWNER/otfha-loan-system.git
   ```

3. **Install dependencies**
   ```powershell
   dotnet restore
   ```

4. **Configure Firebase**
   - Follow `FIREBASE_SETUP_GUIDE.md`
   - Add your `serviceAccountKey.json` (don't commit this!)

5. **Build and run**
   ```powershell
   dotnet build
   dotnet run
   ```

---

## Coding Guidelines

### C# Style Guide

Follow the [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions):

#### Naming Conventions

```csharp
// ✅ Good
public class LoanService { }
private readonly IFirestoreService _firestoreService;
public async Task<Loan> GetLoanAsync(string loanId) { }

// ❌ Bad
public class loanservice { }
private readonly IFirestoreService firestoreService;
public async Task<Loan> get_loan(string loan_id) { }
```

#### Code Organization

```csharp
// ✅ Good - Organized and clear
public class LoanService : ILoanService
{
    // Fields
    private readonly IFirestoreService _firestoreService;
    
    // Constructor
    public LoanService(IFirestoreService firestoreService)
    {
        _firestoreService = firestoreService;
    }
    
    // Public methods
    public async Task<Loan> GetLoanAsync(string loanId)
    {
        // Implementation
    }
    
    // Private methods
    private void ValidateLoan(Loan loan)
    {
        // Implementation
    }
}
```

### XAML Style Guide

```xml
<!-- ✅ Good - Properly formatted -->
<Button Content="Submit"
        Background="#16A34A"
        Foreground="White"
        Padding="20,10"
        Margin="0,0,15,0"
        Command="{Binding SubmitCommand}">
    <Button.Resources>
        <Style TargetType="Border">
            <Setter Property="CornerRadius" Value="6"/>
        </Style>
    </Button.Resources>
</Button>

<!-- ❌ Bad - Hard to read -->
<Button Content="Submit" Background="#16A34A" Foreground="White" Padding="20,10" Margin="0,0,15,0" Command="{Binding SubmitCommand}"><Button.Resources><Style TargetType="Border"><Setter Property="CornerRadius" Value="6"/></Style></Button.Resources></Button>
```

### MVVM Pattern

Always follow MVVM pattern:

```csharp
// ✅ Good - ViewModel handles logic
public class LoanViewModel : ObservableObject
{
    [RelayCommand]
    private async Task SubmitLoan()
    {
        // Business logic here
        await _loanService.CreateLoanAsync(Loan);
    }
}

// ❌ Bad - Code-behind handles logic
public partial class LoanView : Page
{
    private async void SubmitButton_Click(object sender, RoutedEventArgs e)
    {
        // Business logic in code-behind - AVOID THIS!
    }
}
```

### Comments and Documentation

```csharp
/// <summary>
/// Calculates the credit score for a farmer based on multiple factors.
/// </summary>
/// <param name="farmerId">The unique identifier of the farmer.</param>
/// <returns>A <see cref="CreditScoreAnalysis"/> containing the calculated score and insights.</returns>
/// <exception cref="ArgumentNullException">Thrown when farmerId is null or empty.</exception>
public async Task<CreditScoreAnalysis> AnalyzeCreditScore(string farmerId)
{
    if (string.IsNullOrEmpty(farmerId))
        throw new ArgumentNullException(nameof(farmerId));
        
    // Implementation
}
```

---

## Commit Messages

### Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

### Types

- **feat**: A new feature
- **fix**: A bug fix
- **docs**: Documentation only changes
- **style**: Changes that don't affect code meaning (formatting, etc.)
- **refactor**: Code change that neither fixes a bug nor adds a feature
- **perf**: Performance improvement
- **test**: Adding missing tests
- **chore**: Changes to build process or auxiliary tools

### Examples

```
feat(credit-scoring): Add AI-powered credit analysis

Implemented comprehensive credit scoring system with 6 evaluation factors:
- Payment History (35%)
- Farm Performance (25%)
- O'tFha Data (15%)
- Debt to Income (15%)
- Credit Age (5%)
- Crop Diversity (5%)

Closes #123
```

```
fix(firebase): Resolve connection timeout issue

Fixed Firebase initialization error by adding proper error handling
and retry logic. Connection now retries up to 3 times before failing.

Fixes #456
```

```
docs(readme): Update Firebase setup instructions

Added detailed steps for obtaining service account key and
configuring environment variables.
```

---

## Pull Request Process

### Before Submitting

1. **Update your fork**
   ```powershell
   git fetch upstream
   git checkout main
   git merge upstream/main
   ```

2. **Create a feature branch**
   ```powershell
   git checkout -b feature/your-feature-name
   ```

3. **Make your changes**
   - Write clean, documented code
   - Follow coding guidelines
   - Add tests if applicable

4. **Test thoroughly**
   ```powershell
   dotnet build
   dotnet test
   # Manual testing in the application
   ```

5. **Commit your changes**
   ```powershell
   git add .
   git commit -m "feat(scope): Your descriptive message"
   ```

6. **Push to your fork**
   ```powershell
   git push origin feature/your-feature-name
   ```

### Pull Request Checklist

Before submitting your PR, ensure:

- [ ] Code follows the project's coding guidelines
- [ ] All builds succeed without errors or warnings
- [ ] No XAML designer errors
- [ ] Tested on Windows 10 and/or Windows 11
- [ ] Updated documentation if needed
- [ ] Added XML comments for new public APIs
- [ ] No hardcoded credentials or sensitive data
- [ ] Commit messages follow the format
- [ ] PR description clearly explains the changes

### PR Template

When creating a PR, use this template:

```markdown
## Description
Brief description of what this PR does.

## Type of Change
- [ ] Bug fix (non-breaking change which fixes an issue)
- [ ] New feature (non-breaking change which adds functionality)
- [ ] Breaking change (fix or feature that would cause existing functionality to not work as expected)
- [ ] Documentation update

## How Has This Been Tested?
Describe the tests you ran to verify your changes.

## Screenshots (if applicable)
Add screenshots to demonstrate the changes.

## Checklist
- [ ] My code follows the style guidelines
- [ ] I have performed a self-review
- [ ] I have commented my code, particularly in hard-to-understand areas
- [ ] I have made corresponding changes to the documentation
- [ ] My changes generate no new warnings
- [ ] I have added tests that prove my fix is effective or that my feature works
- [ ] New and existing unit tests pass locally with my changes

## Related Issues
Closes #(issue number)
```

### Review Process

1. **Automated checks** will run on your PR
2. **Maintainers** will review your code
3. **Address feedback** by pushing new commits
4. Once approved, a maintainer will **merge** your PR

---

## Additional Notes

### Issue and Pull Request Labels

| Label | Description |
|-------|-------------|
| `bug` | Something isn't working |
| `enhancement` | New feature or request |
| `documentation` | Improvements or additions to documentation |
| `good first issue` | Good for newcomers |
| `help wanted` | Extra attention is needed |
| `question` | Further information is requested |
| `wontfix` | This will not be worked on |
| `duplicate` | This issue or pull request already exists |

### Getting Help

If you need help:

- 📧 Email: dev@otfha.com
- 💬 Discussions: Use GitHub Discussions
- 🐛 Issues: Create a new issue with the `question` label

---

## Recognition

Contributors will be recognized in:

- **README.md** - Contributors section
- **Release notes** - For significant contributions
- **GitHub** - Automatic contributor badge

---

## Thank You! 🙏

Your contributions make this project better for everyone. We appreciate your time and effort!

**Happy Coding! 🚀**

---

*This contributing guide is adapted from open source contribution guidelines and best practices.*
