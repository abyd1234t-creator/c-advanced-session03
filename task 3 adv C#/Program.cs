using System.Diagnostics;

namespace task_3_adv_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            //1-
            List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };
            //2-
            PrintCollection("Grades", grades); // print in same Line
            Console.WriteLine(grades.Count);
            //Console.WriteLine(grades.Capacity);
            Console.WriteLine(grades[0]);
            Console.WriteLine(grades[grades.Count - 1]);

            grades.Sort();
            PrintCollection("Grades sort", grades);
            //4-
            int firstCondtion = grades.Find(x => x < 90);
            Console.WriteLine(firstCondtion);
            //5-
            List<int> failed = grades.FindAll(x => x < 75);
            PrintCollection("failed", failed);
            //6-
            grades.RemoveAll(x => x < 75);
            PrintCollection("Grades passed", grades);
            //7-
            Console.WriteLine(grades.Contains(100));
            //8-
            List<string> listGrade = grades.ConvertAll(x => $"Grade:{x}");
            PrintCollection("", listGrade);
            #endregion

            #region Exercise 2
            Dictionary<int, string> leaderboard = new Dictionary<int, string>();
            //1-
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");
            //2-
            List<int> score = new List<int>(leaderboard.Keys);
            //score= leaderboard.Keys.ToList();
            score.Sort();
            foreach (int i in score)
            {
                Console.WriteLine($"{i}:{leaderboard[i]}");
            }
            //3- first key , value

            int firstKey = score[0];
            Console.WriteLine($"First Key :{firstKey}");
            Console.WriteLine($"First value :{leaderboard[firstKey]}");
            //4- 500 found?
            Console.WriteLine(leaderboard.ContainsKey(500));
            //5-
            if (leaderboard.TryGetValue(999, out string? name))
            {
                Console.WriteLine(name);
            }
            else Console.WriteLine("not found");
            //6-
            leaderboard.Remove(200);
            //7-
            score = new List<int>(leaderboard.Keys);
            score.Sort();
            foreach (int i in score)
            {
                Console.WriteLine($"{i}:{leaderboard[i]}");
            }
            #endregion

            #region Exercise 3
            //1-
            Dictionary<string, string> phoneBook = new Dictionary<string, string>()
            {
                {"Ahmed","01200067823" },
                {"Amr","01500067823" },
                {"omar","01000067823" },
                {"islam","01100067823" },
            };
            //2-
            phoneBook["mohamed"] = "01092075531";
            phoneBook["Ahmed"] = "01200789123";
            //3-
            try
            {
                phoneBook.Add("Ahmed", "01200067823");

            }
            catch (Exception)
            {

                Console.WriteLine("Exception: name already sign");
            }
            //4-
            Console.WriteLine(phoneBook.TryAdd("Ahmed", "01200067823"));
            Console.WriteLine(phoneBook.TryAdd("khalid", "01200457823"));
            //5-
            Console.WriteLine(phoneBook.ContainsKey("sgc"));
            Console.WriteLine(phoneBook.TryGetValue("sgc", out string? name01));

            //6-
            Console.WriteLine(phoneBook.GetValueOrDefault("Ahmed", "Not Found"));
            Console.WriteLine(phoneBook.GetValueOrDefault("udu", "Not Found"));
            //7-
            PrintCollection("Phone Book Keys", phoneBook.Keys);
            PrintCollection("Phone Book Values", phoneBook.Values);
            #endregion

            #region Exercise 4
            //1-
            HashSet<string> email = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            //2-
            email.Add("ahmed@test.com");
            email.Add("AHMED@test.com");
            email.Add("sara@test.com");
            email.Add("Sara@Test.Com");
            //3-
            int count = email.Count;
            Console.WriteLine(count);//ahmed and AHMED  one value// sara and SARA one value//hashset مبتقبلش التكرار OrdinalIgnoreCase دي بتخلي الحروف الكبيره والصغيره واحد 
            //4-
            HashSet<int> A = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> B = new HashSet<int> { 4, 5, 6, 7, 8 };
            //5-
            HashSet<int> union = new HashSet<int>(A);
            union.UnionWith(B);
            PrintCollection("Union", union);

            HashSet<int> intersect = new HashSet<int>(A);
            intersect.IntersectWith(B);
            PrintCollection("Intersect", intersect);

            HashSet<int> except = new HashSet<int>(A);
            except.ExceptWith(B);
            PrintCollection("Except", except);
            //6-
            HashSet<int> C = [1, 2];
            Console.WriteLine(C.IsSubsetOf(A));
            #endregion

            #region Exercise 5
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");
            //1-
            PrintCollection("Queue", queue);
            Console.WriteLine(queue.Count);
            //2-
            Console.WriteLine(queue.Peek());
            //3-
            while (queue.Count > 0)
            {
                string document = queue.Dequeue();
                Console.WriteLine($"Printing: {document}");
            }
            //4-
            Console.WriteLine(queue.TryDequeue(out string? name02));// false عشان فاضيه انما لو كنت استخدمت دي كيو كان هيديني اكسبشن

            #endregion

            #region Exercise 6
            Stack<string> browserHistory = new Stack<string>();
            //1-
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");
            //2-
            Console.WriteLine(browserHistory.Peek());
            //3-
            Console.WriteLine($"Leaving: {browserHistory.Pop()}");
            Console.WriteLine($"Leaving: {browserHistory.Pop()}");
            Console.WriteLine($"Leaving: {browserHistory.Pop()}");
            //4-
            Console.WriteLine($"Current page:{browserHistory.Peek()}");
            //5-
            browserHistory.Clear();
            Console.WriteLine(browserHistory.TryPop(out string? page));// false
            #endregion
        }
        public static void PrintCollection<T>(string collectionName, IEnumerable<T> collection)
        {
            Console.WriteLine($"{collectionName}: {string.Join(", ", collection)}");
        }
    }
}
