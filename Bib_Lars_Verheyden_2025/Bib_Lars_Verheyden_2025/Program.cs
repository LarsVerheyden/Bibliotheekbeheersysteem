namespace Bib_Lars_Verheyden_2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library("Bookmania"); 
            Library.BooksCsv(@"Books.csv", library); // Csv bestand is te vinden bij: Bib_Lars_Verheyden_2025\bin\Debug\net8.0

            bool keeprunning = true;

            while (keeprunning == true)
            {
                Console.Clear();
                Console.WriteLine($"Welkom bij {library.Name}!");
                Console.WriteLine("Wat wilt u doen?\n");

                Console.WriteLine("1. Boek toevoegen.");
                Console.WriteLine("2. Informatie aan een boek toevoegen.");
                Console.WriteLine("3. Geef alle info van een boek weer op basis van titel en auteur.");
                Console.WriteLine("4. Zoek boek(en).");
                Console.WriteLine("5. Verwijder boek");
                Console.WriteLine("6. Toon het hele aanbod.");
                Console.WriteLine("7. CSV-bestand inlezen.");
                Console.WriteLine("8. Krant toevoegen aan leeszaal.");
                Console.WriteLine("9. Maandblad toevoegen aan leeszaal.");
                Console.WriteLine("10.Toon alle kranten in de leeszaal.");
                Console.WriteLine("11.Toon alle maandbladen in de leeszaal.");
                Console.WriteLine("12.Toon aanwinsten van de leeszaal vandaag.");
                Console.WriteLine("13.Boek lenen.");
                Console.WriteLine("14.Boek terugbrengen.");


                Console.WriteLine("\nType 'exit' om te stoppen.");

                string choice = Console.ReadLine().ToLower();
                int option;

                if(choice == "exit")
                {
                    Console.Clear();
                    keeprunning = false;
                    choice = "0";
                }
                
                try
                {
                    option = Convert.ToInt32(choice);
                }
                catch
                {
                    option = -1;
                }   

                Console.Clear();
                switch (option)
                {
                    case 1:
                        AddBook(library);
                        break;
                    case 2:
                        AddInfoToBook(library);
                        break;
                    case 3:
                        Book foundBook = FindBookByTitleAuthor(library);

                        if (foundBook != null)
                        {
                            Console.Clear();
                            foundBook.ShowOverview();
                        }
                        else
                        {
                            Console.WriteLine("Oeps, dit boek hebben we niet!");
                        }
                        ContinueMessage();
                        break;
                    case 4:
                        SearchBook(library);
                        break;
                    case 5:
                        Console.Write("Geef het isbn nummer (zonder spaties of streepjes) van het boek dat je wilt verwijderen: ");
                        string isbn = Console.ReadLine();
                        library.RemoveBook(isbn);
                        Console.Clear();
                        Console.WriteLine($"Boek met isbn-nummer {isbn} is succesvol verwijderd.");
                        ContinueMessage();
                        break;
                    case 6:
                        Console.Clear();
                        Console.WriteLine("Dit is ons hele aanbod: ");

                        foreach (Book book in library.BookList)
                        {
                             Console.WriteLine($"\n - {book.Title} van {book.Author}");
                        }
                        ContinueMessage();
                        break;

                    case 7:
                        Console.Write("Geef het filepath voor het csv-bestand: ");
                        string filePath = Console.ReadLine();
                        try
                        {
                            Library.BooksCsv(filePath, library);
                            Console.WriteLine("CSV-bestand succesvol ingelezen.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Fout bij inlezen CSV: {ex.Message}");
                        }
                        ContinueMessage();
                        break;

                    case 8:
                        library.AddNewspaper();
                        ContinueMessage();
                        break;
                    case 9:
                        library.AddMagazine();
                        ContinueMessage();
                        break;
                    case 10:
                        library.ShowAllNewspapers();
                        ContinueMessage();
                        break;
                    case 11:
                        library.ShowAllMagazines();
                        ContinueMessage();
                        break;
                    case 12:
                        library.AcquisitionsReadingRoomToday();
                        ContinueMessage();
                        break;
                    case 13:
                        Console.WriteLine("Geef het ISBN van het boek dat je wilt ontlenen: ");
                        string isbnBorrow = Console.ReadLine();
                        Book bookToBorrow = library.FindIsbn(isbnBorrow);
                        if (bookToBorrow != null)
                        {
                            bookToBorrow.Borrow();
                        }
                        else
                        {
                            Console.WriteLine("Boek niet gevonden.");
                        }
                        ContinueMessage();
                        break;
                    case 14:
                        Console.WriteLine("Geef het ISBN van het boek dat je wilt terugbrengen: ");
                        string isbnReturn = Console.ReadLine();
                        Book bookToReturn = library.FindIsbn(isbnReturn);
                        if (bookToReturn != null)
                        {
                            bookToReturn.Return();
                        }
                        else
                        {
                            Console.WriteLine("Boek niet gevonden.");
                        }
                        ContinueMessage();
                        break;
                    default:
                        if (keeprunning == false)
                        {
                            Console.Clear();
                            Console.WriteLine("Tot volgende keer!");
                        }
                        else
                        {
                            Console.WriteLine("Ongeldige keuze.");
                            ContinueMessage();
                        }
                        break;
                }
            }
        }

        private static void AddBook(Library library)
        {
            Console.Write("Titel: ");
            string title = Console.ReadLine();
            Console.Write("\nAuteur: ");
            string author = Console.ReadLine();

            try
            {
                Book book = new Book(title, author, library);
                Console.Clear();
                Console.WriteLine("Boek toegevoegd!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Onverwachte fout: {ex.Message}");
            }

            ContinueMessage();
        }


        private static Book FindBookByTitleAuthor(Library library)
        {
            Console.Write("Titel: ");
            string title = Console.ReadLine();
            Console.Write("\nAuteur: ");
            string author = Console.ReadLine();

            return library.FindBookTitleAuthor(author, title); 
        }

        private static void AddInfoToBook(Library library)
        {
            Console.WriteLine("Aan welk boek wilt u info toevoegen?\n");
            Book book = FindBookByTitleAuthor(library);

            Console.Clear();
            Console.WriteLine("Wat wilt u toevoegen?");
            Console.WriteLine("1. Isbn");
            Console.WriteLine("2. Genre");
            Console.WriteLine("3. Taal");

            int choice;
            try
            {
                choice = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                choice = -1;
            }
           
            Console.Clear();

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("ISBN: ");
                        string isbn = Console.ReadLine();
                        book.IsbnNumber = isbn;
                        Console.WriteLine("\nISBN-nummer toegevoegd.");
                        ContinueMessage();
                        break;
                    case 2:
                        Console.Write("Genre: ");
                        string input = Console.ReadLine();

                        if (!Enum.TryParse<Genre>(input, out Genre genre) || genre == Genre.Onbekend)
                        {
                            throw new UnknownGenreException("Gelieve een geldig genre te kiezen. (Sport, Misdaad, Fictie,Sciencefiction," +
                                " Biografie, Filosofie, Psychologie, Science, Geschiedenis, Fantasy, Horror, Thriller, Schoolboek");
                        }

                        book.Genre = genre;

                        Console.Clear();
                        Console.WriteLine("Genre is toegevoegd!\n");
                        ContinueMessage();
                        break;
                    case 3:
                        Console.Write("Taal: ");
                        string language = Console.ReadLine().ToLower();
                        book.Language = language;
                        Console.Clear();
                        Console.WriteLine("De taal is toegevoegd!\n");
                        ContinueMessage();
                        break;
                    default:
                        Console.WriteLine("Geen geldige keuze.");
                        ContinueMessage();
                        break;
                }
            }
            catch (InvalidIsbnException iex)
            {
                Console.WriteLine($"\nFout bij ISBN: {iex.Message}");
                ContinueMessage();
            }
            catch (UnknownGenreException uex)
            {
                Console.WriteLine($"\nFout bij genre: {uex.Message}");
                ContinueMessage();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Er is iets misgelopen, probeer opnieuw. {ex.Message}");
                ContinueMessage();
            }

        }

        private static void SearchBook(Library library)
        {
            Console.WriteLine("Op basis van welke info wilt u een boek zoeken\n");
            Console.WriteLine("1. Zoek op isbn.");
            Console.WriteLine("2. Zoek op auteur.");
            Console.WriteLine("3. Zoek op taal.");
            Console.WriteLine("4. Zoek op titel.");

            int choice = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            switch (choice)
            {
                case 1:
                    Console.Write("ISBN: ");
                    string isbn = Console.ReadLine();
                    Book bookChoice = library.FindIsbn(isbn);
                    Console.Clear();
                    Console.WriteLine($"Het boek dat je zocht is {bookChoice.Title} van {bookChoice.Author}.");
                    ContinueMessage();
                    break;
                case 2:
                    Console.Write("Auteur: ");
                    string author = Console.ReadLine();
                    List<Book> books = library.FindBooksFromAuthor(author);
                    Console.Clear();
                    Console.WriteLine($"Volgende boek(en) van {author} zijn teruggevonden:\n");
                    foreach (Book book in books)
                    {
                        Console.WriteLine(book.Title);
                    }
                    ContinueMessage();
                    break;
                case 3:
                    Console.Write("Taal: ");
                    string language = Console.ReadLine();
                    List<Book> booksLanguage = library.FindLanguage(language);
                    Console.Clear();
                    Console.WriteLine($"Volgende boek(en) in het {language} zijn teruggevonden:\n");
                    foreach (Book book in booksLanguage)
                    {
                        Console.WriteLine($"{book.Title} van {book.Author}");
                    }
                    ContinueMessage();
                    break;
                case 4:
                    Console.Write("Titel: ");
                    string title = Console.ReadLine();
                    Book bookByTitle = library.FindBookTitle(title);
                    Console.Clear();
                    Console.WriteLine($"Het boek dat je zocht is {bookByTitle.Title} van {bookByTitle.Author}.");
                    ContinueMessage();
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Niet geldig.");
                    ContinueMessage();
                    break;
            }


        }
        private static void ContinueMessage()
        {
            Console.WriteLine("\n\nDruk op enter om door te gaan.");
            Console.ReadLine();
        }
    }
}
