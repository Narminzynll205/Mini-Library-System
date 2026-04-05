using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    internal class LibraryBook : IBorrowable
    {
        public Book Book { get; set; }
        private bool IsBorrowed;

        public LibraryBook(Book book)
        {
            Book = book;
            IsBorrowed = false;
        }

        public void Borrow()
        {
            if (IsBorrowed)
            {
                Console.WriteLine("Already borrowed");
            }
            else
            {
                IsBorrowed = true;
                Console.WriteLine("Book borrowed");
            }
        }

        public void Return()
        {
            if (!IsBorrowed)
            {
                Console.WriteLine("Not borrowed");
            }
            else
            {
                IsBorrowed = false;
                Console.WriteLine("Book returned");
            }
        }
    }
}
    
