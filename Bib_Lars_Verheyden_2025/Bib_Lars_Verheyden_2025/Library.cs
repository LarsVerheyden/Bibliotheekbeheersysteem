using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal class Library
    {

        private Dictionary<DateTime, ReadingRoomItem> allReadingRoom = new Dictionary<DateTime, ReadingRoomItem>();

        public Dictionary<DateTime, ReadingRoomItem> AllReadingRoom
        {
            get { return allReadingRoom; }
        }


        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private List<Book> bookList = new List<Book>();

        public List<Book> BookList
        {
            get { return bookList; }
            set { bookList = value; }
        }

        public Library(string name)
        {
            this.name = name;
        }

        public void RemoveBook(string isbn)
        {
            foreach (Book book in bookList)
            {
                if (book.IsbnNumber == isbn)
                {
                    bookList.Remove(book);
                    break;
                }
            }
        }

        public Book FindBookTitleAuthor(string author, string title)
        {
            foreach (Book book in bookList)
            {
                if (book.Author.ToLower() == author.ToLower() && book.Title.ToLower() == title.ToLower())
                {
                    return book;
                }
            }
            return null;
        }

        public Book FindIsbn(string isbn)
        {
            foreach (Book book in bookList)
            {
                if (book.IsbnNumber.ToLower() == isbn.ToLower())
                {
                    return book;
                }
            }
            return null;
        }

        public List<Book> FindBooksFromAuthor(string author)
        {
            List<Book> books = new List<Book>();

            foreach (Book book in bookList)
            {
                if (book.Author.ToLower() == author.ToLower())
                {
                    books.Add(book);
                }
            }
            return books;
        }

        public List<Book> FindLanguage(string language)
        {
            List<Book> books = new List<Book>();

            foreach (Book book in bookList)
            {
                if (book.Language.ToLower() == language.ToLower() && !books.Contains(book)) 
                {
                    books.Add(book);
                }
            }

            return books;
        }


        public static void BooksCsv(string filePath, Library library)
        {
            string[] rows = File.ReadAllLines(filePath);

            foreach (string row in rows)
            {
                string[] data = row.Split(",");

                Book book = new Book(
                    data[0],
                    data[1],
                    data[2],
                    (Genre)Enum.Parse(typeof(Genre), data[3]),
                    int.Parse(data[4]),
                    data[5],
                    data[6].ToLower(),
                    double.Parse(data[7]),
                    library
                );

                library.BookList.Add(book);
            }
        }

        // extra methode om enkel te zoeken op titel

        public Book FindBookTitle(string title)
        {
            foreach (Book book in bookList)
            {
                if (book.Title.ToLower() == title.ToLower())
                {
                    return book;
                }
            }
            return null;
        }

        // methoden van deel 2

        public void AddNewspaper()
        {
            Console.WriteLine("Wat is de naam van de krant?");
            string title = Console.ReadLine();
            
            Console.WriteLine("Wat is de datum van de krant? (dd/mm/yyyy)");
            string dateInput = Console.ReadLine();

            Console.WriteLine("Wat is de uitgeverij van de krant?");
            string publisher = Console.ReadLine();

            DateTime date = Convert.ToDateTime(dateInput);
            NewsPaper newsPaperObject = new NewsPaper(title, publisher, date);
            allReadingRoom.Add(DateTime.Now, newsPaperObject);
        }

        public void AddMagazine()
        {
            Console.WriteLine("Wat is de naam van het maandblad?");
            string title = Console.ReadLine();

            Console.WriteLine("Wat is de maand van het maandblad? (1-12)");
            byte month = Convert.ToByte(Console.ReadLine());

            Console.WriteLine("Wat is het jaar van het maandblad?");
            uint year = Convert.ToUInt32(Console.ReadLine());

            Console.WriteLine("Wat is de uitgeverij van het maandblad?");
            string publisher = Console.ReadLine();

            Magazine maandblad = new Magazine(title, publisher, month, year);
            allReadingRoom.Add(DateTime.Now, maandblad);
        }

        public void ShowAllMagazines()
        {
            Console.WriteLine("Alle maandbladen uit de leeszaal:");

            foreach (var item in AllReadingRoom)
            {
                if (item.Value is Magazine magazine)
                {
                    string month = magazine.Month.ToString("D2");
                    Console.WriteLine($"- {magazine.Title} van {month}/{magazine.Year} van uitgeverij {magazine.Publisher}");
                }
            }
        }

        public void ShowAllNewspapers()
        {
            Console.WriteLine("De kranten in de leeszaal:");

            foreach (var item in allReadingRoom)
            {
                if (item.Value is NewsPaper newspaper)
                {
                    string fullDate = newspaper.Date.ToString("d MMMM yyyy", new CultureInfo("nl-BE"));
                    Console.WriteLine($"- {newspaper.Title} van {fullDate} van uitgeverij {newspaper.Publisher}");
                }
            }
        }

        public void AcquisitionsReadingRoomToday()
        {

            DateTime today = DateTime.Today;
            string fullDate = today.ToString("dddd d MMMM yyyy", new CultureInfo("nl-BE"));

            Console.WriteLine($"Aanwinsten in de leeszaal van {fullDate}:");

            bool found = false;

            foreach (var item in AllReadingRoom)
            {
                if (item.Key.Date == today)
                {
                    Console.WriteLine($"{item.Value.Title} met id {item.Value.Identification}");
                    found = true;
                }
            }

            if (found==false)
            {
                Console.WriteLine("Er zijn vandaag geen aanwinsten in de leeszaal.");
            }
        }




    }
}
