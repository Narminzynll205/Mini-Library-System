using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public record Book
    {
        public string Title { get; init; }
        public string Author { get; init; }
        public BookCode BookCode { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
