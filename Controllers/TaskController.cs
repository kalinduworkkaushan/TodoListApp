using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TaskController : Controller
    {
        private static FirestoreDb _firestoreDb;

        public TaskController()
        {
            // Initialize Firestore only once
            if (_firestoreDb == null)
            {
                string projectId = "todoapp-bf900";
                _firestoreDb = FirestoreDb.Create(projectId);
                Console.WriteLine("Connected to Firestore: " + _firestoreDb.ProjectId);
            }
        }

        // GET: /Task
        public async Task<IActionResult> Index()
        {
            try
            {
                Query query = _firestoreDb.Collection("tasks");
                QuerySnapshot snapshot = await query.GetSnapshotAsync();

                var tasks = snapshot.Documents
                    .Select(doc =>
                    {
                        try
                        {
                            return doc.ConvertTo<TaskItem>();
                        }
                        catch
                        {
                            return null;
                        }
                    })
                    .Where(t => t != null)
                    .ToList();

                return View(tasks);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return StatusCode(500, "Firestore error: " + ex.Message);
            }
        }

        // GET: /Task/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Task/Create
        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(task);

                task.Id = Guid.NewGuid().ToString();

                DocumentReference docRef = _firestoreDb
                    .Collection("tasks")
                    .Document(task.Id);

                await docRef.SetAsync(task);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return StatusCode(500, "Firestore error: " + ex.Message);
            }
        }

        // GET: /Task/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                DocumentReference docRef = _firestoreDb
                    .Collection("tasks")
                    .Document(id);

                await docRef.DeleteAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return StatusCode(500, "Delete failed: " + ex.Message);
            }
        }
    }
}
