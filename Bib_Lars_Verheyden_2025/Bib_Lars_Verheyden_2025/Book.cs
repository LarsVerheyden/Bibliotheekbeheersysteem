using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal class Book : ILendable
    {
        // properties

        private string isbnNumber;

        public string IsbnNumber
        {
            get { return isbnNumber; }
            set
            {
                if (value.Length < 10 || value.Length > 13)
                {
                    throw new InvalidIsbnException("Het ISBN-nummer moet tussen de 10 en 13 tekens lang zijn.");
                }
                isbnNumber = value;
            }
        }


        private string title;

		public string Title
		{
			get { return title; }
			set 
			{
                if (value == "")
                {
                    throw new ArgumentException("De titel mag niet leeg zijn.");
                }
				else
				{
                    title = value;
                }
                
			}
		}

		private Genre genre;

        public Genre Genre
        {
            get { return genre; }
            set
            {
                if (value == Genre.Onbekend && !skipGenreValidation)
                {
                    throw new UnknownGenreException("Gelieve een geldig genre te kiezen. (Sport, Misdaad, Fictie,Sciencefiction, Biografie," +
                        " Filosofie, Psychologie, Science, Geschiedenis, Fantasy, Horror, Thriller, Schoolboek");
                }
                genre = value;
            }
        }


        private string author;

		public string Author
		{
			get { return author; }
			set 
			{
                if (value == "")
                {
                    throw new ArgumentException("De auteur mag niet leeg zijn.");
                }
				else
				{
                    author = value;
                }
                
			}
		}

		private int? releaseyear;

		public int? Releaseyear
		{
			get { return releaseyear; }
			set 
			{
                if (value is null)
                {
                    Console.WriteLine("Het jaar van uitgave mag niet leeg zijn.");
                }
				else
				{
                    releaseyear = value;
                }
               
			}
		}

		private double? price;

		public double? Price
		{
			get { return price; }
			set 
			{
                if (value is null)
                {
                    Console.WriteLine("De prijs mag niet leeg zijn.");
                }
                else
                {
                    price = value;
                }

            }
		}

		private string language;

		public string Language
		{
			get { return language; }
			set 
			{
                if (value == "")
                {
                    throw new ArgumentException("De gekozen taal mag niet leeg zijn.");
                }
                else
                {
                    language = value;
                }

            }
		}

		private string publisher;

		public string Publisher
		{
			get { return publisher; }
			set 
			{
                if (value == "")
                {
                    Console.WriteLine("De uitgever mag niet leeg zijn.");
                }
                else
                {
                    publisher = value;
                }

            }
		}

        public bool IsAvailable { get; set; }
        public DateTime BorrowingDate { get; set; }
        public int BorrowDays { get; set; }

        private bool skipGenreValidation = false; // bool om de 2de constructor te kunnen gebruiken zonder genre exception te triggeren

        // constructor voor een boek met alle gegevens

        public Book(string title, string author, string isbn, Genre genre, int releaseYear, string publisher, string language, double price, Library library)
        {
            this.Title = title;
            this.Author = author;
            this.IsbnNumber = isbn;
            this.Genre = genre;
            this.Releaseyear = releaseYear;
            this.Publisher = publisher;
            this.Language = language;
            this.Price = price;

            IsAvailable = true;

        }

        // constructor voor een boek met enkel titel en auteur (en defaultwaarden)

        public Book(string title, string author, Library library)
        {
            skipGenreValidation = true;
            this.Title = title;
            this.Author = author;
            this.IsbnNumber = "-Onbekend-";
            this.Genre = Genre.Onbekend;
            this.Releaseyear = -1;
            this.Publisher = "Onbekend";
            this.Language = "Onbekend";
            this.Price = -1;

            IsAvailable = true;

            library.BookList.Add(this);
        }

        // methoden

        public void Borrow()
        {
            if (IsAvailable == false)
            {
                Console.WriteLine("Dit boek is momenteel niet beschikbaar.");
            }
            else
            {
                BorrowingDate = DateTime.Now;

                if (Genre == Genre.Schoolboek)
                {
                    BorrowDays = 10;
                }
                else
                {
                    BorrowDays = 20;
                }

                IsAvailable = false;

                string returnDate = BorrowingDate.AddDays(BorrowDays).ToString("dddd d MMMM yyyy", new CultureInfo("nl-BE"));

                Console.WriteLine($"Boek ontleend! Terugbrengen uiterlijk op {returnDate}.");
            }
        }


        public void Return()
        {
            if (IsAvailable==true)
            {
                Console.WriteLine("Dit boek is niet uitgeleend.");
                
            }
            else
            {
                IsAvailable = true;
                DateTime dueDate = BorrowingDate.AddDays(BorrowDays);

                if (DateTime.Now > dueDate)
                {
                    Console.WriteLine("Boek te laat teruggebracht!");
                } 
                else
                {
                    Console.WriteLine("Boek op tijd teruggebracht!");
                }
                    
            }
        }

        public void ShowOverview()
        {
            if(IsbnNumber== "-Onbekend-")
            {
                Console.WriteLine("ISBN-nummer: Onbekend");
            }
            else
            {
                Console.WriteLine($"ISBN-nummer: {IsbnNumber}");
            }
            Console.WriteLine($"Titel: {Title}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Auteur: {Author}");
            if (Releaseyear == -1)
            {
                Console.WriteLine("Jaar van uitgave: Onbekend");
            }
            else
            {
                Console.WriteLine($"Jaar van uitgave: {Releaseyear}");
            }
            if (Price == -1)
            {
                Console.WriteLine("Prijs: Onbekend");
            }
            else
            {
                Console.WriteLine($"Prijs: {Price} euro");
            }
            Console.WriteLine($"Taal: {Language}");
            Console.WriteLine($"Uitgever: {Publisher}");
        }

    }
}
