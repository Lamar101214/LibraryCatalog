using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryCatalog.Models // Custom namespace
{
    public class Book
    {
        // 4. Private fields (Encapsulation)
        private string _isbn;
        private string _title;
        private string _author;
        private int _yearPublished;
        private int _copiesAvailable;

        // 5. Public Properties with Validation
        public string ISBN { get => _isbn; set => _isbn = value; }
        public string Title { get => _title; set => _title = value; }
        public string Author { get => _author; set => _author = value; }

        public int YearPublished
        {
            get => _yearPublished;
            set
            {
                // Reject values below 1450 or above current year[cite: 1]
                if (value < 1450 || value > DateTime.Now.Year)
                    _yearPublished = 1450;
                else
                    _yearPublished = value;
            }
        }

        public int CopiesAvailable
        {
            get => _copiesAvailable;
            set => _copiesAvailable = (value < 0) ? 0 : value; // Reject negative values[cite: 1]
        }

        // 6. Default Constructor[cite: 1]
        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            YearPublished = 1450;
            CopiesAvailable = 0;
        }

        // 7. Partial Overloaded Constructor[cite: 1]
        public Book(string isbn, string title, string author) : this()
        {
            ISBN = isbn;
            Title = title;
            Author = author;
        }

        // 8. Full Overloaded Constructor[cite: 1]
        public Book(string isbn, string title, string author, int year, int copies)
        {
            // Assign through properties to trigger validation[cite: 1]
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = year;
            CopiesAvailable = copies;
        }

        // 9. GetDetails Method[cite: 1]
        public string GetDetails()
        {
            return $"ISBN: {ISBN}\r\n" +
                   $"Title: {Title}\r\n" +
                   $"Author: {Author}\r\n" +
                   $"Year: {YearPublished}\r\n" +
                   $"Available Copies: {CopiesAvailable}";
        }

        // 10. Logic Methods[cite: 1]
        public bool BorrowCopy()
        {
            if (CopiesAvailable > 0)
            {
                CopiesAvailable--;
                return true;
            }
            return false;
        }

        public void ReturnCopy()
        {
            CopiesAvailable++;
        }
    }
}