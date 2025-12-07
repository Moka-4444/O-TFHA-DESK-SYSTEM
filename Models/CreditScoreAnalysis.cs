using System;
using System.Collections.Generic;

namespace OtfhaLoanSystem.Models
{
    /// <summary>
    /// نموذج تحليل الائتمان الكامل من الـ AI
    /// </summary>
    public class CreditScoreAnalysis
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FarmerId { get; set; } = string.Empty;
        public DateTime AnalysisDate { get; set; } = DateTime.Now;
        
        // النتيجة الرئيسية
        public int CreditScore { get; set; } // من 0 إلى 900
        public string RiskLevel { get; set; } = "Medium"; // Low, Medium, High
        public string Recommendation { get; set; } = string.Empty;
        
        // العوامل المؤثرة
        public List<CreditFactor> Factors { get; set; } = new();
        
        // رؤى الـ AI
        public List<PredictiveInsight> Insights { get; set; } = new();
        
        // كشف الاحتيال
        public FraudDetection FraudCheck { get; set; } = new();
        
        // الاتجاه التاريخي
        public List<ScoreTrend> TrendHistory { get; set; } = new();
    }

    /// <summary>
    /// عامل من عوامل التقييم
    /// </summary>
    public class CreditFactor
    {
        public string Name { get; set; } = string.Empty;
        public int Score { get; set; } // النسبة المئوية
        public string Rating { get; set; } = string.Empty; // Excellent, Good, Moderate, Poor
        public string Color { get; set; } = "#2563EB"; // اللون للعرض
    }

    /// <summary>
    /// رؤية تنبؤية من الـ AI
    /// </summary>
    public class PredictiveInsight
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = "Info"; // Success, Info, Warning, Error
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = "#2563EB";
    }

    /// <summary>
    /// نتيجة فحص الاحتيال
    /// </summary>
    public class FraudDetection
    {
        public bool HasFraudIndicators { get; set; } = false;
        public string IdentityVerification { get; set; } = "Verified";
        public string DocumentAuthenticity { get; set; } = "Verified";
        public string TransactionPatterns { get; set; } = "Normal";
        public List<string> Alerts { get; set; } = new();
    }

    /// <summary>
    /// نقطة في الاتجاه التاريخي
    /// </summary>
    public class ScoreTrend
    {
        public DateTime Date { get; set; }
        public int Score { get; set; }
        public string Month { get; set; } = string.Empty;
    }
}
