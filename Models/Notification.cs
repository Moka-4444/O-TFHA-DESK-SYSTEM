using System;
using Google.Cloud.Firestore;

namespace OtfhaLoanSystem.Models
{
    [FirestoreData]
    public class Notification
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string RecipientType { get; set; } = string.Empty;

        [FirestoreProperty]
        public string RecipientId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Category { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Title { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Body { get; set; } = string.Empty;

        [FirestoreProperty]
        public DateTime Timestamp { get; set; }

        [FirestoreProperty]
        public string Status { get; set; } = "Sent";

        [FirestoreProperty]
        public string[] Channels { get; set; } = Array.Empty<string>();
    }
}
