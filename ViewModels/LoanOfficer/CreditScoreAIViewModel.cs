using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OtfhaLoanSystem.Models;
using OtfhaLoanSystem.Services.Interfaces;

namespace OtfhaLoanSystem.ViewModels.LoanOfficer
{
    /// <summary>
    /// ViewModel لصفحة تحليل الائتمان بالذكاء الاصطناعي
    /// </summary>
    public partial class CreditScoreAIViewModel : ObservableObject
    {
        private readonly ICreditScoreAIService _aiService;
        private readonly IDialogService _dialogService;

        public CreditScoreAIViewModel(
            ICreditScoreAIService aiService,
            IDialogService dialogService)
        {
            _aiService = aiService;
            _dialogService = dialogService;
        }

        #region Properties

        [ObservableProperty]
        private string _farmerId = string.Empty;

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private int _creditScore = 0;

        [ObservableProperty]
        private string _riskLevel = "Medium";

        [ObservableProperty]
        private string _recommendation = string.Empty;

        [ObservableProperty]
        private ObservableCollection<CreditFactor> _factors = new();

        [ObservableProperty]
        private ObservableCollection<PredictiveInsight> _insights = new();

        [ObservableProperty]
        private FraudDetection? _fraudCheck;

        [ObservableProperty]
        private ObservableCollection<ScoreTrend> _trendHistory = new();

        // خصائص إضافية للعرض
        [ObservableProperty]
        private string _scoreOutOf = "out of 900";

        [ObservableProperty]
        private string _riskLevelColor = "#F59E0B";

        [ObservableProperty]
        private bool _hasAnalysis = false;

        #endregion

        #region Commands

        /// <summary>
        /// أمر تحليل الائتمان
        /// </summary>
        [RelayCommand]
        private async Task AnalyzeCreditScore()
        {
            if (string.IsNullOrWhiteSpace(FarmerId))
            {
                _dialogService.ShowMessage("خطأ", "الرجاء إدخال معرف المزارع");
                return;
            }

            try
            {
                IsLoading = true;

                var analysis = await _aiService.AnalyzeCreditScore(FarmerId);

                if (analysis != null)
                {
                    // تحديث البيانات
                    CreditScore = analysis.CreditScore;
                    RiskLevel = analysis.RiskLevel;
                    Recommendation = analysis.Recommendation;
                    FraudCheck = analysis.FraudCheck;

                    // تحديث العوامل
                    Factors.Clear();
                    foreach (var factor in analysis.Factors)
                    {
                        Factors.Add(factor);
                    }

                    // تحديث الرؤى
                    Insights.Clear();
                    foreach (var insight in analysis.Insights)
                    {
                        Insights.Add(insight);
                    }

                    // تحديث الاتجاه
                    TrendHistory.Clear();
                    foreach (var trend in analysis.TrendHistory)
                    {
                        TrendHistory.Add(trend);
                    }

                    // تحديث اللون بناءً على مستوى المخاطر
                    RiskLevelColor = RiskLevel switch
                    {
                        "Low" => "#16A34A",
                        "Medium" => "#F59E0B",
                        "High" => "#DC2626",
                        _ => "#6B7280"
                    };

                    HasAnalysis = true;
                }
                else
                {
                    _dialogService.ShowMessage("خطأ", "لم يتم العثور على بيانات للمزارع");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("خطأ", $"حدث خطأ أثناء التحليل: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// أمر إعادة حساب النتيجة
        /// </summary>
        [RelayCommand]
        private async Task RecalculateScore()
        {
            await AnalyzeCreditScore();
        }

        /// <summary>
        /// أمر عرض التاريخ
        /// </summary>
        [RelayCommand]
        private async Task ViewHistory()
        {
            if (string.IsNullOrWhiteSpace(FarmerId))
            {
                _dialogService.ShowMessage("خطأ", "الرجاء إدخال معرف المزارع");
                return;
            }

            try
            {
                IsLoading = true;

                var history = await _aiService.GetAnalysisHistory(FarmerId);

                if (history.Count > 0)
                {
                    // TODO: عرض التاريخ في نافذة منفصلة أو صفحة جديدة
                    _dialogService.ShowMessage("التاريخ", $"تم العثور على {history.Count} تحليل سابق");
                }
                else
                {
                    _dialogService.ShowMessage("معلومة", "لا يوجد تاريخ تحليل لهذا المزارع");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("خطأ", $"حدث خطأ: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// أمر توليد تقرير كامل
        /// </summary>
        [RelayCommand]
        private async Task GenerateFullReport()
        {
            if (!HasAnalysis)
            {
                _dialogService.ShowMessage("تنبيه", "الرجاء تحليل الائتمان أولاً");
                return;
            }

            try
            {
                // TODO: توليد تقرير PDF أو عرض تفصيلي
                _dialogService.ShowMessage("قريباً", "ميزة توليد التقرير قيد التطوير");
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("خطأ", $"حدث خطأ: {ex.Message}");
            }
        }

        /// <summary>
        /// أمر تصدير كـ PDF
        /// </summary>
        [RelayCommand]
        private async Task ExportAsPdf()
        {
            if (!HasAnalysis)
            {
                _dialogService.ShowMessage("تنبيه", "الرجاء تحليل الائتمان أولاً");
                return;
            }

            try
            {
                // TODO: تصدير التحليل كـ PDF
                _dialogService.ShowMessage("قريباً", "ميزة التصدير قيد التطوير");
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("خطأ", $"حدث خطأ: {ex.Message}");
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// تحميل بيانات مزارع محدد
        /// </summary>
        public async Task LoadFarmerAnalysis(string farmerId)
        {
            FarmerId = farmerId;
            await AnalyzeCreditScore();
        }

        /// <summary>
        /// تحميل آخر تحليل للمزارع
        /// </summary>
        public async Task LoadLatestAnalysis(string farmerId)
        {
            try
            {
                IsLoading = true;
                FarmerId = farmerId;

                var analysis = await _aiService.GetLatestAnalysis(farmerId);

                if (analysis != null)
                {
                    // نفس منطق تحديث البيانات
                    CreditScore = analysis.CreditScore;
                    RiskLevel = analysis.RiskLevel;
                    Recommendation = analysis.Recommendation;
                    FraudCheck = analysis.FraudCheck;

                    Factors.Clear();
                    foreach (var factor in analysis.Factors)
                    {
                        Factors.Add(factor);
                    }

                    Insights.Clear();
                    foreach (var insight in analysis.Insights)
                    {
                        Insights.Add(insight);
                    }

                    TrendHistory.Clear();
                    foreach (var trend in analysis.TrendHistory)
                    {
                        TrendHistory.Add(trend);
                    }

                    RiskLevelColor = RiskLevel switch
                    {
                        "Low" => "#16A34A",
                        "Medium" => "#F59E0B",
                        "High" => "#DC2626",
                        _ => "#6B7280"
                    };

                    HasAnalysis = true;
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("خطأ", $"حدث خطأ: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion
    }
}
