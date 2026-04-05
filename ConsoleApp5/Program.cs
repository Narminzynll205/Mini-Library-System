using System.Security.Claims;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static void Main()
            {
                
                BookCode code1 = new BookCode("A", 15);
                BookCode code2 = new BookCode("B", 20);

                
                Book book1 = new Book
                {
                    Title = "salam",
                    Author = "Wolf Dorn",
                    BookCode = code1,
                    CreatedAt = DateTime.Now
                };

                Book book2 = new Book
                {
                    Title = "Zeyneb",
                    Author = "Wolf Dorn 2",
                    BookCode = code2,
                    CreatedAt = DateTime.Now
                };

                
                LibraryBook libBook1 = new LibraryBook(book1);

                
                libBook1.Borrow(); 
                libBook1.Borrow(); 
                libBook1.Return(); 
                libBook1.Return(); 

               
                Console.WriteLine(book1.CreatedAt.IsNew()); 
                Console.WriteLine(book2.CreatedAt.IsNew()); 
            }
        }

        }
    }

