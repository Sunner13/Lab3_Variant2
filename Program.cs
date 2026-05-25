using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Lab3_Variant2
{
    public enum Frequency { Weekly, Monthly, Yearly }

    public class Person
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public DateTime BirthDate { get; init; }
        public Person(string f, string l, DateTime b) { FirstName = f; LastName = l; BirthDate = b; }
    }

    public class Article
    {
        public Person Author { get; set; }
        public string Title { get; set; }
        public double Rating { get; set; }
        public Article(Person a, string t, double r) { Author = a; Title = t; Rating = r; }
    }

    public class Edition : IComparable<Edition>
    {
        public string Title { get; init; }
        public DateTime ReleaseDate { get; init; }
        public int Circulation { get; init; }
        public Edition(string t, DateTime d, int c) { Title = t; ReleaseDate = d; Circulation = c; }
        public override string ToString() => $"{Title} ({ReleaseDate.Year})";
        public int CompareTo(Edition other) => Title.CompareTo(other.Title);
        public override bool Equals(object obj) => obj is Edition e && Title == e.Title && ReleaseDate == e.ReleaseDate;
        public override int GetHashCode() => Title.GetHashCode() ^ ReleaseDate.GetHashCode();
    }

    public class DateComparer : IComparer<Edition> { public int Compare(Edition x, Edition y) => x.ReleaseDate.CompareTo(y.ReleaseDate); }
    public class CirculationComparer : IComparer<Edition> { public int Compare(Edition x, Edition y) => x.Circulation.CompareTo(y.Circulation); }

    public class Magazine : Edition
    {
        public Frequency Frequency { get; init; }
        public List<Person> Editors { get; set; } = new List<Person>();
        public List<Article> Articles { get; set; } = new List<Article>();
        public double Rating => Articles.Count == 0 ? 0 : Articles.Average(a => a.Rating);

        public Magazine(string t, Frequency f, DateTime d, int c) : base(t, d, c) => Frequency = f;
        public override string ToString() => $"{Title}, {Frequency}, Рейтинг: {Rating:F2}";
    }

    public class MagazineCollection
    {
        public List<Magazine> Magazines { get; private set; } = new List<Magazine>();
        public void AddMagazines(params Magazine[] m) => Magazines.AddRange(m);
        public void SortByName() => Magazines.Sort();
        public void SortByDate() => Magazines.Sort(new DateComparer());
        public void SortByCirculation() => Magazines.Sort(new CirculationComparer());
        public double MaxRating => Magazines.Count > 0 ? Magazines.Max(m => m.Rating) : 0;
        public IEnumerable<Magazine> MonthlyMagazines => Magazines.Where(m => m.Frequency == Frequency.Monthly);
        public void RatingGroup(double val)
        {
            var groups = Magazines.GroupBy(m => m.Rating >= val);
            foreach (var g in groups)
            {
                Console.WriteLine(g.Key ? $"\nРейтинг >= {val}:" : $"\nРейтинг < {val}:");
                foreach (var item in g) Console.WriteLine(item);
            }
        }
    }

    public class TestCollections
    {
        public List<Edition> ListEdition = new List<Edition>();
        public List<string> ListString = new List<string>();
        public Dictionary<Edition, Magazine> DictEdMag = new Dictionary<Edition, Magazine>();
        public Dictionary<string, Magazine> DictStrMag = new Dictionary<string, Magazine>();

        public TestCollections(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var m = new Magazine($"Title{i}", Frequency.Monthly, DateTime.Now, i);
                var e = new Edition(m.Title, m.ReleaseDate, m.Circulation);
                ListEdition.Add(e); ListString.Add(e.ToString());
                DictEdMag.Add(e, m); DictStrMag.Add(e.ToString(), m);
            }
        }

        public void MeasureTime(Edition ed)
        {
            string s = ed.ToString();
            Action[] acts = { 
                () => ListEdition.Contains(ed), () => ListString.Contains(s), 
                () => DictEdMag.ContainsKey(ed), () => DictStrMag.ContainsKey(s) 
            };
            string[] names = { "List<Edition>", "List<string>", "Dict<Edition>", "Dict<string>" };
            for (int i = 0; i < 4; i++) {
                Stopwatch sw = Stopwatch.StartNew(); acts[i](); sw.Stop();
                Console.WriteLine($"{names[i]}: {sw.ElapsedTicks} ticks");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MagazineCollection col = new MagazineCollection();
            col.AddMagazines(new Magazine("Nature", Frequency.Monthly, DateTime.Now, 100), new Magazine("Science", Frequency.Yearly, DateTime.Now, 200));
            col.SortByName(); Console.WriteLine("Сортування за назвою: " + string.Join(", ", col.Magazines));
            Console.WriteLine($"Макс. рейтинг: {col.MaxRating}");
            
            int count = 0;
            while (true) {
                Console.Write("\nВведіть кількість елементів: ");
                if (int.TryParse(Console.ReadLine(), out count)) break;
                Console.WriteLine("Помилка! Введіть ціле число.");
            }

            TestCollections tester = new TestCollections(count);
            Edition[] targets = { tester.ListEdition[0], tester.ListEdition[count / 2], tester.ListEdition[count - 1], new Edition("None", DateTime.Now, 0) };
            string[] labels = { "Перший", "Середній", "Останній", "Неіснуючий" };
            for(int i=0; i<4; i++) {
                Console.WriteLine($"\n--- {labels[i]} ---");
                tester.MeasureTime(targets[i]);
            }
        }
    }
}