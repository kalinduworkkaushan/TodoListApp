using Google.Cloud.Firestore;

namespace TodoApp.Models
{
    [FirestoreData] // Marks this class as a Firestore data model
    public class TaskItem
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty; // Default empty to avoid null issues

        [FirestoreProperty]
        public string Title { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsCompleted { get; set; } = false;
    }
}
