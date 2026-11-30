namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region 1

            Book book = new Book();
            // Console.WriteLine(book.password);

            // it doesnt compile, the string we created is private and cannot be accesed outside the class it was created in (high protection level)


            #endregion



            #region 2


            Console.WriteLine(book.copiesInStock);

            // it compiles because the variable int we created is internal and therefore can be accesesed outside the class (can be accesed anywhere in the same project)


            #endregion



            #region 3

            book.Title = "game of thrones";
            Console.WriteLine(book.Title);



            #endregion



            #region 4

            book.genre = Genre.Science;
            Console.WriteLine(book.genre);




            #endregion



            #region 5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);




            #endregion



            #region 6

            int genreNumber = 1;


            Genre castedGenre = (Genre)genreNumber;

            Console.WriteLine(castedGenre);



            #endregion





            #region 7

            Genre genre = Genre.Fiction;
            string genre2= genre.ToString();
            Console.WriteLine(genre2);






            #endregion


            #region 8

            string genreText = "Science";

            Genre genre3 = Enum.Parse<Genre> (genreText);
            Console.WriteLine(genre3);





            #endregion


            #region 9

            string genreText2 = "Mystery";
            string result = Enum.TryParse<Genre>(genreText2, out Genre genre4) ? genre4.ToString() : "Unknown genre";

            Console.WriteLine(result);


            #endregion






        }

        public class Book
        {
           
            private string password = "secret";
            internal int copiesInStock = 5;

            public string Title;

            public Genre genre { get; set; }




        }


        public enum Genre
        {
            Fiction,
            NonFiction,
            Science
        }




    }
}
