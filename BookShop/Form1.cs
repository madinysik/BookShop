using BookShop.Classes;

namespace BookShop
{
    public partial class Form1 : Form
    {
        private static List<Author> authors = ReadFile.ReadAuthors("Files/Authors.txt");
        private static List<Genre> genres = ReadFile.ReadGenres("Files/Genres.txt");
        private List<Book> books = ReadFile.ReadBooks("Files/Books.txt", authors, genres);

        private BindingSource _booksBindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            ConfigureUI();
        }

        private void ConfigureUI()
        {
            List<Author> allAuthors = new List<Author>();
            allAuthors.Add(new Author { Id = -1, Name = "Все авторы" });
            foreach (Author a in authors)
            {
                allAuthors.Add(a);
            }
            FilterAuthor.DataSource = allAuthors;
            FilterAuthor.DisplayMember = "Name";
            FilterAuthor.ValueMember = "Id";
            FilterAuthor.SelectedValue = -1;


            List<Genre> allGenres = new List<Genre>();
            allGenres.Add(new Genre { Id = -1, Name = "Все жанры" });
            foreach (Genre g in genres)
            {
                allGenres.Add(g);
            }
            FilterGenre.DataSource = allGenres;
            FilterGenre.DisplayMember = "Name";
            FilterGenre.ValueMember = "Id";
            FilterGenre.SelectedValue = -1;

            // Настройка таблицы
            BookList.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "Id";
            colId.HeaderText = "ID";
            colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            BookList.Columns.Add(colId);

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Название";
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            BookList.Columns.Add(colName);

            DataGridViewTextBoxColumn colAuthor = new DataGridViewTextBoxColumn();
            colAuthor.DataPropertyName = "Author";
            colAuthor.HeaderText = "Автор";
            colAuthor.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            BookList.Columns.Add(colAuthor);

            DataGridViewTextBoxColumn colGenre = new DataGridViewTextBoxColumn();
            colGenre.DataPropertyName = "Genre";
            colGenre.HeaderText = "Жанр";
            colGenre.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            BookList.Columns.Add(colGenre);

            _booksBindingSource.DataSource = books;
            BookList.DataSource = _booksBindingSource;
        }

        // фильтрация книг
        private void ApplyFilters()
        {
            if (FilterAuthor.SelectedValue == null || FilterGenre.SelectedValue == null)
                return;

            int authorId = (int)FilterAuthor.SelectedValue;
            int genreId = (int)FilterGenre.SelectedValue;

            List<Book> result = new List<Book>();

            foreach (Book oneBook in books)
            {
                bool authorOk = false;
                bool genreOk = false;

                // Проверка автора
                if (authorId == -1)
                {
                    authorOk = true;
                }
                else
                {
                    string authorName = "";
                    foreach (Author a in authors)
                    {
                        if (a.Id == authorId)
                        {
                            authorName = a.Name;
                            break;
                        }
                    }
                    if (oneBook.Author == authorName)
                    {
                        authorOk = true;
                    }
                }

                // Проверка жанра
                if (genreId == -1)
                {
                    genreOk = true;
                }
                else
                {
                    string genreName = "";
                    foreach (Genre g in genres)
                    {
                        if (g.Id == genreId)
                        {
                            genreName = g.Name;
                            break;
                        }
                    }
                    if (oneBook.Genre == genreName)
                    {
                        genreOk = true;
                    }
                }

                if (authorOk && genreOk)
                {
                    result.Add(oneBook);
                }
            }

            _booksBindingSource.DataSource = result;
            _booksBindingSource.ResetBindings(false);
        }

        private void FilterAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void FilterGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // инфа о книге спрвва
        private void BookList_SelectionChanged(object sender, EventArgs e)
        {
            if (BookList.SelectedRows.Count == 0)
                return;

            Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;
            txtName.Text = selectedBook.Name;
            txtAuthor.Text = selectedBook.Author;

            if (selectedBook.Discount == true)
            {
                rbYes.Checked = true;
                rbNo.Checked = false;
            }
            else
            {
                rbYes.Checked = false;
                rbNo.Checked = true;
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            BookEditForm editForm = new BookEditForm(authors, genres);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                int newId = 1;
                if (books.Count > 0)
                {
                    int maxId = 0;
                    foreach (Book b in books)
                    {
                        if (b.Id > maxId)
                        {
                            maxId = b.Id;
                        }
                    }
                    newId = maxId + 1;
                }

                Book newBook = editForm.BookData;
                newBook.Id = newId;
                books.Add(newBook);
                ApplyFilters();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
           
            Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;

            DialogResult result = MessageBox.Show("Удалить книгу \"" + selectedBook.Name + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);
                ApplyFilters();

                txtName.Text = "";
                txtAuthor.Text = "";
                rbNo.Checked = true;
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            
            Book selectedBook = (Book)BookList.SelectedRows[0].DataBoundItem;

            BookEditForm editForm = new BookEditForm(authors, genres, selectedBook);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Book updatedBook = editForm.BookData;

                selectedBook.Name = updatedBook.Name;
                selectedBook.Author = updatedBook.Author;
                selectedBook.Genre = updatedBook.Genre;
                selectedBook.Discount = updatedBook.Discount;

                _booksBindingSource.ResetBindings(false);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
