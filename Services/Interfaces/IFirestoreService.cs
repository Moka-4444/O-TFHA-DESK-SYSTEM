using System.Collections.Generic;
using System.Threading.Tasks;

namespace OtfhaLoanSystem.Services.Interfaces
{
    public interface IFirestoreService
    {
        Task<T?> GetDocument<T>(string collectionName, string id);
        Task<IEnumerable<T>> GetCollection<T>(string collectionName);
        Task AddDocument<T>(string collectionName, T data);
        Task UpdateDocument<T>(string collectionName, string id, T data);
        Task DeleteDocument(string collectionName, string id);
    }
}
