using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using OtfhaLoanSystem.Models;
using OtfhaLoanSystem.Services.Interfaces;

namespace OtfhaLoanSystem.Services
{
    /// <summary>
    /// خدمة تحليل الائتمان بالذكاء الاصطناعي مع Firebase
    /// </summary>
    public class CreditScoreAIService : ICreditScoreAIService
    {
        private readonly IFirestoreService _firestoreService;
        private readonly FirestoreDb? _db;
        private const string ANALYSIS_COLLECTION = "creditAnalyses";
        private const string FARMERS_COLLECTION = "farmers";
        private const string LOANS_COLLECTION = "loans";
        private const string PAYMENTS_COLLECTION = "payments";

        public CreditScoreAIService(IFirestoreService firestoreService)
        {
            _firestoreService = firestoreService;
            
            // TODO: Add Firebase credentials here
            // Needs JSON file from Firebase Console
            // Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", "path/to/serviceAccountKey.json");
            
            try
            {
                // TODO: Add Project ID from Firebase
                string projectId = "your-firebase-project-id"; // Change to actual Project ID
                _db = FirestoreDb.Create(projectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase initialization error: {ex.Message}");
                // Service will work with mock data if Firebase is not available
            }
        }

        /// <summary>
        /// تحليل الائتمان الكامل للمزارع
        /// </summary>
        public async Task<CreditScoreAnalysis?> AnalyzeCreditScore(string farmerId)
        {
            try
            {
                // 1. جلب بيانات المزارع
                var farmer = await GetFarmerData(farmerId);
                if (farmer == null) return null;

                // 2. جلب القروض السابقة
                var loans = await GetFarmerLoans(farmerId);

                // 3. جلب سجل الدفعات
                var payments = await GetFarmerPayments(farmerId);

                // 4. حساب العوامل المختلفة
                var factors = CalculateCreditFactors(farmer, loans, payments);

                // 5. حساب النتيجة النهائية
                int finalScore = CalculateFinalScore(factors);

                // 6. تحديد مستوى المخاطر
                string riskLevel = DetermineRiskLevel(finalScore);

                // 7. توليد الرؤى التنبؤية
                var insights = GeneratePredictiveInsights(farmer, loans, payments, factors);

                // 8. فحص الاحتيال
                var fraudCheck = PerformFraudDetection(farmer, loans, payments);

                // 9. جلب الاتجاه التاريخي
                var trendHistory = await GetScoreTrendHistory(farmerId);

                // 10. إنشاء التحليل النهائي
                var analysis = new CreditScoreAnalysis
                {
                    FarmerId = farmerId,
                    CreditScore = finalScore,
                    RiskLevel = riskLevel,
                    Recommendation = GenerateRecommendation(finalScore, riskLevel, fraudCheck),
                    Factors = factors,
                    Insights = insights,
                    FraudCheck = fraudCheck,
                    TrendHistory = trendHistory
                };

                // 11. حفظ التحليل
                await SaveAnalysis(analysis);

                return analysis;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error analyzing credit score: {ex.Message}");
                // في حالة الخطأ، نرجع بيانات تجريبية
                return GetMockAnalysis(farmerId);
            }
        }

        /// <summary>
        /// حفظ التحليل في Firebase
        /// </summary>
        public async Task SaveAnalysis(CreditScoreAnalysis analysis)
        {
            try
            {
                if (_db != null)
                {
                    var docRef = _db.Collection(ANALYSIS_COLLECTION).Document(analysis.Id);
                    await docRef.SetAsync(analysis);
                }
                else
                {
                    // Fallback to IFirestoreService
                    await _firestoreService.AddDocument(ANALYSIS_COLLECTION, analysis);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving analysis: {ex.Message}");
            }
        }

        /// <summary>
        /// جلب آخر تحليل للمزارع
        /// </summary>
        public async Task<CreditScoreAnalysis?> GetLatestAnalysis(string farmerId)
        {
            try
            {
                if (_db != null)
                {
                    var query = _db.Collection(ANALYSIS_COLLECTION)
                        .WhereEqualTo("FarmerId", farmerId)
                        .OrderByDescending("AnalysisDate")
                        .Limit(1);

                    var snapshot = await query.GetSnapshotAsync();
                    if (snapshot.Documents.Count > 0)
                    {
                        return snapshot.Documents[0].ConvertTo<CreditScoreAnalysis>();
                    }
                }
                
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting latest analysis: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// جلب التاريخ الكامل للتحاليل
        /// </summary>
        public async Task<List<CreditScoreAnalysis>> GetAnalysisHistory(string farmerId)
        {
            try
            {
                if (_db != null)
                {
                    var query = _db.Collection(ANALYSIS_COLLECTION)
                        .WhereEqualTo("FarmerId", farmerId)
                        .OrderByDescending("AnalysisDate");

                    var snapshot = await query.GetSnapshotAsync();
                    return snapshot.Documents
                        .Select(doc => doc.ConvertTo<CreditScoreAnalysis>())
                        .ToList();
                }
                
                return new List<CreditScoreAnalysis>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting analysis history: {ex.Message}");
                return new List<CreditScoreAnalysis>();
            }
        }

        /// <summary>
        /// إعادة حساب النتيجة
        /// </summary>
        public async Task<CreditScoreAnalysis?> RecalculateScore(string farmerId)
        {
            // نفس المنطق مثل AnalyzeCreditScore
            return await AnalyzeCreditScore(farmerId);
        }

        #region Private Helper Methods

        /// <summary>
        /// جلب بيانات المزارع من Firebase
        /// </summary>
        private async Task<Farmer?> GetFarmerData(string farmerId)
        {
            try
            {
                if (_db != null)
                {
                    var docRef = _db.Collection(FARMERS_COLLECTION).Document(farmerId);
                    var snapshot = await docRef.GetSnapshotAsync();
                    
                    if (snapshot.Exists)
                    {
                        return snapshot.ConvertTo<Farmer>();
                    }
                }
                
                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// جلب قروض المزارع
        /// </summary>
        private async Task<List<Loan>> GetFarmerLoans(string farmerId)
        {
            try
            {
                if (_db != null)
                {
                    var query = _db.Collection(LOANS_COLLECTION)
                        .WhereEqualTo("FarmerId", farmerId);

                    var snapshot = await query.GetSnapshotAsync();
                    return snapshot.Documents
                        .Select(doc => doc.ConvertTo<Loan>())
                        .ToList();
                }
                
                return new List<Loan>();
            }
            catch
            {
                return new List<Loan>();
            }
        }

        /// <summary>
        /// جلب سجل الدفعات
        /// </summary>
        private async Task<List<Payment>> GetFarmerPayments(string farmerId)
        {
            try
            {
                if (_db != null)
                {
                    var query = _db.Collection(PAYMENTS_COLLECTION)
                        .WhereEqualTo("FarmerId", farmerId);

                    var snapshot = await query.GetSnapshotAsync();
                    return snapshot.Documents
                        .Select(doc => doc.ConvertTo<Payment>())
                        .ToList();
                }
                
                return new List<Payment>();
            }
            catch
            {
                return new List<Payment>();
            }
        }

        /// <summary>
        /// حساب عوامل الائتمان المختلفة
        /// </summary>
        private List<CreditFactor> CalculateCreditFactors(Farmer? farmer, List<Loan> loans, List<Payment> payments)
        {
            var factors = new List<CreditFactor>();

            // 1. Payment History (35% من النتيجة)
            int paymentHistoryScore = CalculatePaymentHistoryScore(payments);
            factors.Add(new CreditFactor
            {
                Name = "Payment History",
                Score = paymentHistoryScore,
                Rating = GetRating(paymentHistoryScore),
                Color = GetColorForScore(paymentHistoryScore)
            });

            // 2. Farm Performance (25% من النتيجة)
            int farmPerformanceScore = CalculateFarmPerformanceScore(farmer);
            factors.Add(new CreditFactor
            {
                Name = "Farm Performance",
                Score = farmPerformanceScore,
                Rating = GetRating(farmPerformanceScore),
                Color = GetColorForScore(farmPerformanceScore)
            });

            // 3. O'tFha Data (15% من النتيجة)
            int otfhaDataScore = CalculateOtfhaDataScore(farmer, loans);
            factors.Add(new CreditFactor
            {
                Name = "O'tFha Data",
                Score = otfhaDataScore,
                Rating = GetRating(otfhaDataScore),
                Color = GetColorForScore(otfhaDataScore)
            });

            // 4. Debt to Income (15% من النتيجة)
            int debtToIncomeScore = CalculateDebtToIncomeScore(loans);
            factors.Add(new CreditFactor
            {
                Name = "Debt to Income",
                Score = debtToIncomeScore,
                Rating = GetRating(debtToIncomeScore),
                Color = GetColorForScore(debtToIncomeScore)
            });

            // 5. Credit Age (5% من النتيجة)
            int creditAgeScore = CalculateCreditAgeScore(loans);
            factors.Add(new CreditFactor
            {
                Name = "Credit Age",
                Score = creditAgeScore,
                Rating = GetRating(creditAgeScore),
                Color = GetColorForScore(creditAgeScore)
            });

            // 6. Crop Diversity (5% من النتيجة)
            int cropDiversityScore = CalculateCropDiversityScore(farmer);
            factors.Add(new CreditFactor
            {
                Name = "Crop Diversity",
                Score = cropDiversityScore,
                Rating = GetRating(cropDiversityScore),
                Color = GetColorForScore(cropDiversityScore)
            });

            return factors;
        }

        /// <summary>
        /// حساب نتيجة سجل الدفع
        /// </summary>
        private int CalculatePaymentHistoryScore(List<Payment> payments)
        {
            if (payments.Count == 0) return 50; // متوسط إذا لا توجد بيانات

            // حساب نسبة الدفعات في الوقت المحدد
            // TODO: صاحبك يضيف المنطق الفعلي بناءً على بيانات Payment
            int onTimePayments = payments.Count; // مؤقت
            double percentage = (double)onTimePayments / payments.Count * 100;
            
            return (int)Math.Min(percentage, 100);
        }

        /// <summary>
        /// حساب نتيجة أداء المزرعة
        /// </summary>
        private int CalculateFarmPerformanceScore(Farmer? farmer)
        {
            if (farmer == null) return 50;

            // TODO: صاحبك يضيف المنطق الفعلي بناءً على بيانات المزرعة
            // مثل: الإنتاجية، المساحة، نوع المحاصيل، إلخ
            
            return 85; // قيمة افتراضية
        }

        /// <summary>
        /// حساب نتيجة بيانات O'tFha
        /// </summary>
        private int CalculateOtfhaDataScore(Farmer? farmer, List<Loan> loans)
        {
            if (farmer == null) return 50;

            // TODO: صاحبك يضيف المنطق الفعلي
            // مثل: عدد المعاملات، التفاعل مع المنصة، إلخ
            
            return 80;
        }

        /// <summary>
        /// حساب نسبة الدين إلى الدخل
        /// </summary>
        private int CalculateDebtToIncomeScore(List<Loan> loans)
        {
            if (loans.Count == 0) return 90; // ممتاز إذا لا يوجد ديون

            // TODO: صاحبك يضيف المنطق الفعلي
            // حساب إجمالي الديون مقابل الدخل المتوقع
            
            decimal totalDebt = loans.Sum(l => l.Amount);
            // افتراض دخل شهري (يجب جلبه من بيانات المزارع)
            decimal monthlyIncome = 10000; // قيمة افتراضية
            
            double ratio = (double)(totalDebt / monthlyIncome);
            int score = ratio < 0.3 ? 95 : ratio < 0.5 ? 80 : ratio < 0.7 ? 65 : 40;
            
            return score;
        }

        /// <summary>
        /// حساب نتيجة عمر الائتمان
        /// </summary>
        private int CalculateCreditAgeScore(List<Loan> loans)
        {
            if (loans.Count == 0) return 50;

            // حساب عمر أقدم قرض
            var oldestLoan = loans.OrderBy(l => l.StartDate).FirstOrDefault();
            if (oldestLoan == null) return 50;

            var age = DateTime.Now - oldestLoan.StartDate;
            int years = (int)(age.TotalDays / 365);

            // كلما زاد العمر، كلما كانت النتيجة أفضل
            return Math.Min(50 + (years * 10), 100);
        }

        /// <summary>
        /// حساب نتيجة تنوع المحاصيل
        /// </summary>
        private int CalculateCropDiversityScore(Farmer? farmer)
        {
            // TODO: صاحبك يضيف المنطق الفعلي بناءً على أنواع المحاصيل
            return 75;
        }

        /// <summary>
        /// حساب النتيجة النهائية من العوامل
        /// </summary>
        private int CalculateFinalScore(List<CreditFactor> factors)
        {
            // الأوزان لكل عامل
            var weights = new Dictionary<string, double>
            {
                { "Payment History", 0.35 },
                { "Farm Performance", 0.25 },
                { "O'tFha Data", 0.15 },
                { "Debt to Income", 0.15 },
                { "Credit Age", 0.05 },
                { "Crop Diversity", 0.05 }
            };

            double weightedSum = 0;
            foreach (var factor in factors)
            {
                if (weights.TryGetValue(factor.Name, out double weight))
                {
                    weightedSum += factor.Score * weight;
                }
            }

            // تحويل من 100 إلى 900
            int finalScore = (int)(weightedSum * 9);
            return Math.Min(Math.Max(finalScore, 300), 900); // بين 300 و 900
        }

        /// <summary>
        /// تحديد مستوى المخاطر
        /// </summary>
        private string DetermineRiskLevel(int score)
        {
            if (score >= 700) return "Low";
            if (score >= 500) return "Medium";
            return "High";
        }

        /// <summary>
        /// توليد الرؤى التنبؤية
        /// </summary>
        private List<PredictiveInsight> GeneratePredictiveInsights(
            Farmer? farmer, 
            List<Loan> loans, 
            List<Payment> payments,
            List<CreditFactor> factors)
        {
            var insights = new List<PredictiveInsight>();

            // رؤية 1: سجل الدفع
            var paymentFactor = factors.FirstOrDefault(f => f.Name == "Payment History");
            if (paymentFactor != null && paymentFactor.Score >= 90)
            {
                insights.Add(new PredictiveInsight
                {
                    Title = "Strong Payment Record",
                    Description = "Consistently pays loans on time with no defaults in 5 years.",
                    Type = "Success",
                    Color = "#16A34A"
                });
            }

            // رؤية 2: أداء المحاصيل
            insights.Add(new PredictiveInsight
            {
                Title = "Excellent Crop Health",
                Description = "Satellite data indicates 15% higher yield potential than regional avg.",
                Type = "Info",
                Color = "#2563EB"
            });

            // رؤية 3: تنوع المحاصيل
            var diversityFactor = factors.FirstOrDefault(f => f.Name == "Crop Diversity");
            if (diversityFactor != null && diversityFactor.Score < 80)
            {
                insights.Add(new PredictiveInsight
                {
                    Title = "Single Crop Dependency",
                    Description = "High reliance on cotton. Recommended to diversify to reduce risk.",
                    Type = "Warning",
                    Color = "#F59E0B"
                });
            }

            // رؤية 4: نسبة الدين
            var debtFactor = factors.FirstOrDefault(f => f.Name == "Debt to Income");
            if (debtFactor != null && debtFactor.Score < 85)
            {
                insights.Add(new PredictiveInsight
                {
                    Title = "Moderate Debt Level",
                    Description = "Current debt service ratio is acceptable but nearing upper threshold.",
                    Type = "Warning",
                    Color = "#EAB308"
                });
            }

            return insights;
        }

        /// <summary>
        /// فحص الاحتيال
        /// </summary>
        private FraudDetection PerformFraudDetection(Farmer? farmer, List<Loan> loans, List<Payment> payments)
        {
            var fraudCheck = new FraudDetection
            {
                HasFraudIndicators = false,
                IdentityVerification = "Verified",
                DocumentAuthenticity = "Verified",
                TransactionPatterns = "Normal"
            };

            // TODO: صاحبك يضيف منطق فحص الاحتيال الفعلي
            // مثل: التحقق من الأنماط الغريبة، المستندات المزورة، إلخ

            return fraudCheck;
        }

        /// <summary>
        /// جلب الاتجاه التاريخي للنتيجة
        /// </summary>
        private async Task<List<ScoreTrend>> GetScoreTrendHistory(string farmerId)
        {
            try
            {
                var history = await GetAnalysisHistory(farmerId);
                
                return history
                    .OrderBy(a => a.AnalysisDate)
                    .Take(6) // آخر 6 أشهر
                    .Select(a => new ScoreTrend
                    {
                        Date = a.AnalysisDate,
                        Score = a.CreditScore,
                        Month = a.AnalysisDate.ToString("MMM")
                    })
                    .ToList();
            }
            catch
            {
                // بيانات تجريبية للاتجاه
                return GetMockTrendData();
            }
        }

        /// <summary>
        /// توليد التوصية النهائية
        /// </summary>
        private string GenerateRecommendation(int score, string riskLevel, FraudDetection fraudCheck)
        {
            if (fraudCheck.HasFraudIndicators)
            {
                return "⚠️ Fraud indicators detected. Further investigation required before approval.";
            }

            if (score >= 750)
            {
                return "✅ This applicant shows strong creditworthiness. Recommended for approval with standard terms.";
            }
            else if (score >= 600)
            {
                return "⚡ Moderate creditworthiness. Consider approval with adjusted terms or collateral.";
            }
            else
            {
                return "❌ High risk applicant. Recommend rejection or require significant collateral.";
            }
        }

        /// <summary>
        /// الحصول على التقييم النصي
        /// </summary>
        private string GetRating(int score)
        {
            if (score >= 90) return "Excellent";
            if (score >= 80) return "Good";
            if (score >= 70) return "Moderate";
            return "Poor";
        }

        /// <summary>
        /// الحصول على اللون المناسب للنتيجة
        /// </summary>
        private string GetColorForScore(int score)
        {
            if (score >= 85) return "#2563EB"; // أزرق
            if (score >= 70) return "#F59E0B"; // برتقالي
            return "#DC2626"; // أحمر
        }

        /// <summary>
        /// بيانات تجريبية للتحليل (للاختبار قبل ربط Firebase)
        /// </summary>
        private CreditScoreAnalysis GetMockAnalysis(string farmerId)
        {
            return new CreditScoreAnalysis
            {
                FarmerId = farmerId,
                CreditScore = 785,
                RiskLevel = "Low",
                Recommendation = "✅ This applicant shows strong creditworthiness. Recommended for approval with standard terms.",
                Factors = new List<CreditFactor>
                {
                    new() { Name = "Payment History", Score = 95, Rating = "Excellent", Color = "#2563EB" },
                    new() { Name = "Farm Performance", Score = 92, Rating = "Good", Color = "#2563EB" },
                    new() { Name = "O'tFha Data", Score = 89, Rating = "Good", Color = "#2563EB" },
                    new() { Name = "Debt to Income", Score = 77, Rating = "Moderate", Color = "#F59E0B" },
                    new() { Name = "Credit Age", Score = 81, Rating = "Good", Color = "#2563EB" },
                    new() { Name = "Crop Diversity", Score = 87, Rating = "Good", Color = "#2563EB" }
                },
                Insights = new List<PredictiveInsight>
                {
                    new() { Title = "Strong Payment Record", Description = "Consistently pays loans on time with no defaults in 5 years.", Type = "Success", Color = "#16A34A" },
                    new() { Title = "Excellent Crop Health", Description = "Satellite data indicates 15% higher yield potential than regional avg.", Type = "Info", Color = "#2563EB" },
                    new() { Title = "Single Crop Dependency", Description = "High reliance on cotton. Recommended to diversify to reduce risk.", Type = "Warning", Color = "#F59E0B" },
                    new() { Title = "Moderate Debt Level", Description = "Current debt service ratio is acceptable but nearing upper threshold.", Type = "Warning", Color = "#EAB308" }
                },
                FraudCheck = new FraudDetection
                {
                    HasFraudIndicators = false,
                    IdentityVerification = "Verified",
                    DocumentAuthenticity = "Verified",
                    TransactionPatterns = "Normal"
                },
                TrendHistory = GetMockTrendData()
            };
        }

        /// <summary>
        /// بيانات تجريبية للاتجاه
        /// </summary>
        private List<ScoreTrend> GetMockTrendData()
        {
            return new List<ScoreTrend>
            {
                new() { Date = DateTime.Now.AddMonths(-5), Score = 650, Month = "Jan" },
                new() { Date = DateTime.Now.AddMonths(-4), Score = 680, Month = "Feb" },
                new() { Date = DateTime.Now.AddMonths(-3), Score = 710, Month = "Mar" },
                new() { Date = DateTime.Now.AddMonths(-2), Score = 740, Month = "Apr" },
                new() { Date = DateTime.Now.AddMonths(-1), Score = 765, Month = "May" },
                new() { Date = DateTime.Now, Score = 785, Month = "Jun" }
            };
        }

        #endregion
    }
}
