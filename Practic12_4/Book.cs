using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Practic12_4
{
    internal class Book
    {
        public static readonly int ISBN = 1234567890;
        private static string Title { get; set; }
        private static string Author { get; set; }

        public Book(string title, string author) { 
            Title = title;
            Author = author;
        }
        public static void Info() {
            Console.WriteLine($"Название книги: {Title}, Автор: {Author}, ISBN: {ISBN}");
        }
    }
}
