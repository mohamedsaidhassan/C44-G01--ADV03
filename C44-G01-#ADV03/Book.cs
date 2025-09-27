using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01__ADV03
{
    public class Book
    {
        public string ISBN {  get; set; }

        public string Title { get; set; }

        public DateTime publicationDate {  get; set; }

        public string[] Authors {  get; set; }

        public decimal price { get; set; }
        public Book(string _ISBN, string _Title, string[] _Authors,DateTime _PublicationDate,decimal _price) 
        {
            ISBN = _ISBN;
            Title = _Title;
            publicationDate = _PublicationDate;
            Authors = _Authors;
            price = _price;
        
        }

        public override string ToString()
        {
            return $"{Title} , with ISBN {ISBN} ,publicationDate{publicationDate}, and the authors are {Authors} its with{price} ";

        }

    }



    public static class BookFunctions
    {
        public static string GetTitle(Book B) => B?.Title ?? "unknown Title";
       


        public static string GetAuthor(Book B) =>
            (B?.Authors != null && B.Authors.Length > 0) ? string.Join(", ", B.Authors) : "Unknown Authors";
    

        public static string GetPrice(Book B)=> (B?.price != null) ?  B.price.ToString("C") : "Unknown Price ";
    }

}
