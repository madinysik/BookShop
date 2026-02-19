namespace BookShop.Classes
{
    public class ReadFile
    {
        public static List<Author> ReadAuthors(string file)
        {
            List<Author> authors = new List<Author>();
            foreach (string line in File.ReadAllLines(file))
            {
                string[] author = line.Split(". ");
                authors.Add(new Author { Id = int.Parse(author[0]), Name = author[1] });
            }
            return authors;
        }

        public static List<Genre> ReadGenres(string file)
        {
            List<Genre> genres = new List<Genre>();
            foreach (string line in File.ReadAllLines(file))
            {
                string[] genre = line.Split(". ");
                genres.Add(new Genre { Id = int.Parse(genre[0]), Name = genre[1] });
            }
            return genres;
        }

        public static List<Book> ReadBooks(string file, List<Author> authors, List<Genre> genres)
        {
            List<Book> books = new List<Book>();
            foreach (string line in File.ReadAllLines(file))
            {
                string[] idBook = line.Split(". ");
                string[] dataBook = idBook[1].Split(", ");

                int authorId = int.Parse(dataBook[1]);
                int genreId = int.Parse(dataBook[2]);

                string authorName = "";
                foreach (Author a in authors)
                {
                    if (a.Id == authorId)
                    {
                        authorName = a.Name;
                        break;
                    }
                }
                string genreName = "";
                foreach (Genre g in genres)
                {
                    if (g.Id == genreId)
                    {
                        genreName = g.Name;
                        break;
                    }
                }
                books.Add(new Book
                {
                    Id = int.Parse(idBook[0]),
                    Name = dataBook[0],
                    Author = authorName,
                    Genre = genreName,
                    Discount = bool.Parse(dataBook[3])
                });
            }
            return books;
        }
    }
}
