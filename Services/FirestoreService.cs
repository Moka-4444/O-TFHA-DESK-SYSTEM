using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using OtfhaLoanSystem.Services.Interfaces;

namespace OtfhaLoanSystem.Services
{
    /// <summary>
    /// خدمة Firestore للتعامل مع قاعدة البيانات
    /// </summary>
    public class FirestoreService : IFirestoreService
    {
        private readonly FirestoreDb? _db;

        public FirestoreService()
        {
            try
            {
                // TODO: Add Firebase credentials here
                // Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", "path/to/serviceAccountKey.json");
                
                // TODO: Add Project ID from Firebase Console
                string projectId = "your-firebase-project-id";
                _db = FirestoreDb.Create(projectId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase initialization error: {ex.Message}");
                // Service will work without Firebase in case of error
            }
        }

        /// <summary>
        /// إضافة مستند جديد
        /// </summary>
        public async Task AddDocument<T>(string collectionName, T data)
        {
            try
            {
                if (_db == null)
                {
                    Console.WriteLine("Firebase not initialized");
                    return;
                }

                var collection = _db.Collection(collectionName);
                await collection.AddAsync(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding document: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// حذف مستند
        /// </summary>
        public async Task DeleteDocument(string collectionName, string id)
        {
            try
            {
                if (_db == null)
                {
                    Console.WriteLine("Firebase not initialized");
                    return;
                }

                var docRef = _db.Collection(collectionName).Document(id);
                await docRef.DeleteAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting document: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// جلب كل المستندات من collection
        /// </summary>
        public async Task<IEnumerable<T>> GetCollection<T>(string collectionName)
        {
            try
            {
                if (_db == null)
                {
                    Console.WriteLine("Firebase not initialized");
                    return Enumerable.Empty<T>();
                }

                var collection = _db.Collection(collectionName);
                var snapshot = await collection.GetSnapshotAsync();
                
                return snapshot.Documents
                    .Select(doc => doc.ConvertTo<T>())
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting collection: {ex.Message}");
                return Enumerable.Empty<T>();
            }
        }

        /// <summary>
        /// جلب مستند واحد بالـ ID
        /// </summary>
        public async Task<T?> GetDocument<T>(string collectionName, string id)
        {
            try
            {
                if (_db == null)
                {
                    Console.WriteLine("Firebase not initialized");
                    return default;
                }

                var docRef = _db.Collection(collectionName).Document(id);
                var snapshot = await docRef.GetSnapshotAsync();
                
                if (snapshot.Exists)
                {
                    return snapshot.ConvertTo<T>();
                }
                
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting document: {ex.Message}");
                return default;
            }
        }

        /// <summary>
        /// تحديث مستند موجود
        /// </summary>
        public async Task UpdateDocument<T>(string collectionName, string id, T data)
        {
            try
            {
                if (_db == null)
                {
                    Console.WriteLine("Firebase not initialized");
                    return;
                }

                var docRef = _db.Collection(collectionName).Document(id);
                await docRef.SetAsync(data, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating document: {ex.Message}");
                throw;
            }
        }
    }
}
