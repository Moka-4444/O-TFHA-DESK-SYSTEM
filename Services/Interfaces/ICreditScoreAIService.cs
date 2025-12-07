using System.Threading.Tasks;
using OtfhaLoanSystem.Models;

namespace OtfhaLoanSystem.Services.Interfaces
{
    /// <summary>
    /// واجهة خدمة تحليل الائتمان بالذكاء الاصطناعي
    /// </summary>
    public interface ICreditScoreAIService
    {
        /// <summary>
        /// تحليل الائتمان لمزارع معين
        /// </summary>
        /// <param name="farmerId">معرف المزارع</param>
        /// <returns>تحليل الائتمان الكامل</returns>
        Task<CreditScoreAnalysis?> AnalyzeCreditScore(string farmerId);
        
        /// <summary>
        /// حفظ التحليل في Firebase
        /// </summary>
        /// <param name="analysis">التحليل المراد حفظه</param>
        Task SaveAnalysis(CreditScoreAnalysis analysis);
        
        /// <summary>
        /// جلب آخر تحليل لمزارع
        /// </summary>
        /// <param name="farmerId">معرف المزارع</param>
        /// <returns>آخر تحليل</returns>
        Task<CreditScoreAnalysis?> GetLatestAnalysis(string farmerId);
        
        /// <summary>
        /// جلب كل التحاليل التاريخية لمزارع
        /// </summary>
        /// <param name="farmerId">معرف المزارع</param>
        /// <returns>قائمة التحاليل</returns>
        Task<System.Collections.Generic.List<CreditScoreAnalysis>> GetAnalysisHistory(string farmerId);
        
        /// <summary>
        /// إعادة حساب النتيجة بناءً على بيانات جديدة
        /// </summary>
        /// <param name="farmerId">معرف المزارع</param>
        /// <returns>التحليل المحدث</returns>
        Task<CreditScoreAnalysis?> RecalculateScore(string farmerId);
    }
}
