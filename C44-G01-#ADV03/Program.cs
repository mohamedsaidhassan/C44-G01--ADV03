
namespace C44_G01__ADV03
{
    public delegate string BookDelegate(Book B);
    public class Program
    {

      public  static void ProcessBooks(Book[] books, BookDelegate selector)
        {
            Console.WriteLine("Processing with user-defined delegate:");
            foreach (var book in books)
            {
                Console.WriteLine(selector(book));
            }
            Console.WriteLine();
        }

      public  static void ProcessBooks2(Book[] books, Func<Book,string> selector)
        {
            Console.WriteLine("Processing with user-defined delegate using Func");
            foreach (var book in books)
            {
                Console.WriteLine(selector(book));
            }
            Console.WriteLine();
        }
        static void Main()
        {
            var books = new[]{new Book("ISBN...","Harry potter the order of phnoix",["anything"],new DateTime(2001,12,03),12.2m),
                new Book("ISBN...","Harry potter the order of phnoix",["anything"],new DateTime(2001,12,03),12.2m),
                new Book("ISBN...","Harry potter the order of phnoix",["anything"],new DateTime(2001,12,03),12.2m),
                new Book("ISBN...","Harry potter the order of phnoix",["anything"],new DateTime(2001,12,03),12.2m) };

            BookDelegate title1 = BookFunctions.GetTitle;
            Func<Book, string> title2 = BookFunctions.GetTitle;

            ProcessBooks(books, title1);
            ProcessBooks2(books, title2);


            BookDelegate price1 = BookFunctions.GetPrice;
            Func<Book, string> price2 = BookFunctions.GetPrice;

            ProcessBooks(books, price1);
            ProcessBooks2(books, price2);
        }



    }
}