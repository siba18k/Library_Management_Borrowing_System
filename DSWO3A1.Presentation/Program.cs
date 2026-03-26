using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using DSW03A.BusinessLogic;

namespace DSW03A.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // for when the program exits
            string mainChoice = "";

            string subChoice = "";

            do
            {
                // If no user is logged in, show the main menu
                if (SessionContext.GetIsLoggedIn() == false)
                {
                    ShowMainMenu();
                    mainChoice = Console.ReadLine();

                    if (mainChoice == "1")
                    {
                        
                        Console.Write("Enter username: ");
                        string username = Console.ReadLine();

                        Console.Write("Enter password: ");
                        string password = Console.ReadLine();

                        // Call Business Logic to validate login
                        string result = BusinessLogicLayer.Login(username, password);
                        Console.WriteLine(result);
                    }
                    else if (mainChoice == "2")
                    {
                        
                        Console.WriteLine("Program ended.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid option");
                    }
                }

                // If a Student is logged in
                else if (SessionContext.GetRole() == "Student")
                {
                    ShowStudentMenu();
                    subChoice = Console.ReadLine();

                    if (subChoice == "1")
                    {
                        // View available books
                        Console.WriteLine(BusinessLogicLayer.ViewAvailableBooks());
                    }
                    else if (subChoice == "2")
                    {
                        // Borrow a book
                        Console.Write("Enter Book ID to borrow: ");
                        int bookId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine(BusinessLogicLayer.BorrowBook(bookId));
                    }
                    else if (subChoice == "3")
                    {
                        // View books borrowed by this student
                        Console.WriteLine(BusinessLogicLayer.ViewMyBorrowedBooks());
                    }
                    else if (subChoice == "4")
                    {
                        
                        Console.WriteLine(BusinessLogicLayer.Logout());
                    }
                    else
                    {
                        Console.WriteLine("Invalid option");
                    }
                }

                // If a Librarian is logged in
                else if (SessionContext.GetRole() == "Librarian")
                {
                    ShowLibrarianMenu();
                    subChoice = Console.ReadLine();

                    if (subChoice == "1")
                    {
                        // View all books
                        Console.WriteLine(BusinessLogicLayer.ViewAllBooks());
                    }
                    else if (subChoice == "2")
                    {
                        // Add a new book
                        Console.Write("Enter new book title: ");
                        string title = Console.ReadLine();

                        Console.WriteLine(BusinessLogicLayer.AddBook(title));
                    }
                    else if (subChoice == "3")
                    {
                        // Return a book
                        Console.Write("Enter Book ID to return: ");
                        int bookId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine(BusinessLogicLayer.ReturnBook(bookId));
                    }
                    else if (subChoice == "4")
                    {
                        // Logout
                        Console.WriteLine(BusinessLogicLayer.Logout());
                    }
                    else
                    {
                        Console.WriteLine("Invalid option");
                    }
                }

                Console.WriteLine();

            } while (mainChoice != "2");
        }


        static void ShowMainMenu()
        {
            Console.WriteLine(" LIBRARY BOOK BORROWING SYSTEM");
            Console.WriteLine("");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Exit");
            Console.Write("Enter choice: ");
        }

        static void ShowStudentMenu()
        {
            Console.WriteLine("Logged in as: " + SessionContext.GetUsername() + " (" + SessionContext.GetRole() + ")");
            Console.WriteLine("1. View available books");
            Console.WriteLine("2. Borrow book");
            Console.WriteLine("3. View my borrowed books");
            Console.WriteLine("4. Logout");
            Console.Write("Enter choice: ");
        }

        static void ShowLibrarianMenu()
        {
            Console.WriteLine("Logged in as: " + SessionContext.GetUsername() + " (" + SessionContext.GetRole() + ")");
            Console.WriteLine("1. View all books");
            Console.WriteLine("2. Add new book");
            Console.WriteLine("3. Mark returned book");
            Console.WriteLine("4. Logout");
            Console.Write("Enter choice: ");
        }
    }
}