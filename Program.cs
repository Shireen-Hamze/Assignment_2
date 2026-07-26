namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //string title = "clean code";
            //string upperTitle = title.ToUpper();
            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);
            #endregion
            #region Q2
            //string S1 = "Clean Code";
            //string S2 = "Clean Code";
            //Console.WriteLine(ReferenceEquals(S1,S2));
            #endregion
            #region Q3
            //StringBuilder bookStatus = new StringBuilder();
            //bookStatus.Append("Book List");
            //bookStatus.Append("-Updated");
            ////Console.WriteLine(bookStatus);

            #region Q4
            //bookStatus.Replace("Book List", "Library");
            //Console.WriteLine(bookStatus);
            #endregion
            #endregion
            #region Q5
            //string title = "Clean Code";
            //int Pages = 464;
            //Console.WriteLine("Book : "+title+", Pages: "+Pages);
            #endregion
            #region Q6
            //string title = "Clean Code";
            //int Pages = 464;
            //Console.WriteLine($"Book : {title}, Pages: {Pages}.");
            #endregion
            #region Q7
            //string title = "Clean Code";
            //int Pages = 464;
            //Console.WriteLine(string.Format("Book : {0}, Pages: {1}.",title,Pages));
            #endregion
            #region Q8
            //int pages = 464;
            //if (pages>300) Console.WriteLine("Long Book"); 
            //else Console.WriteLine("Short Book");
            #endregion
            #region Q9
            //int pages = 464;
            //bool isAvailable = true;
            //if (pages > 300 && isAvailable == true)
            //{
            //    Console.WriteLine("You can borrow this book");
            //}
            #endregion
            #region Q10
            //string title = "Refactoring";
            //switch (title)
            //{
            //    case "Clean Code":
            //        Console.WriteLine("Great choice!");
            //        break;
            //    case "Refactoring":
            //        Console.WriteLine("Nice pick!");
            //        break;
            //    default:
            //        Console.WriteLine("Never heard of it");
            //        break;
            //}
            #endregion
            #region Q11
            //int pages = 464;
            //string sizeLabel = pages switch
            //{
            //    > 300 => "Long Book",
            //    <= 300 => "Short Book"
            //};
            //Console.WriteLine(sizeLabel);
            #endregion
            #region Q12
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //for (int i = 0; i < books.Length; i++) 
            //{
            //    Console.WriteLine($"{i+1}. {books[i]}");
            //}
            #endregion
            #region Q13
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //int counter =books.Length;
            //int index = 0;
            //while (counter>0)
            //{
            //    Console.WriteLine($"{index + 1}. {books[index]}");
            //    index++;
            //    counter--;
            //}
            #endregion
            #region Q14
            //int turns = 2;
            //do {
            //    turns--;
            //    Console.WriteLine("Checking book...");
            //}while (turns>=0);
            #endregion
            #region Q15
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //foreach(string book in books)
            //{
            //    Console.WriteLine(book);
            //}
            #endregion
            #region Q16
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //foreach (string book in books) { 
            //    if (book == "Refactoring")
            //        break;
            //    else
            //        Console.WriteLine(book);
            //}
            #endregion
            #region Q17
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //foreach (string book in books)
            //{
            //    if (book == "The Pragmatic Programmer")
            //        continue;
            //    else
            //        Console.WriteLine(book);
            //}
            #endregion
            #region Q18
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            //PrintFirstBook(books);
            # endregion

        }
        #region Q18
        /// <summary>
        /// Function Print first book
        /// </summary>
        /// <param name="books">array with string DataType</param>
        //static void PrintFirstBook(string[] books)
        //{
        //    if (books.Length == 0) { return; }
        //    else Console.WriteLine(books[0]);
        //}
        #endregion
    }
}
