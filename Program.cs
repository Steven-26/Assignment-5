namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?

            Book book = new Book();

            // Console.WriteLine(book.password);
            // Compilation error because password is private and cannot be accessed outside the Book class.

            #endregion
            #region Question 2
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            // Why?

            Console.WriteLine(book.copiesInStock);

            // Yes it compiles because internal members can be accessed within the same assembly

            #endregion
            #region Question 3
            // Add a public string Title; field to Book. Set it and print it from Main.

            book.Title = "Clean Code";

            Console.WriteLine(book.Title);

            #endregion
        }
    }
}