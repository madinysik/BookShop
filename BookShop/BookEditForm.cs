using BookShop.Classes;

namespace BookShop
{
    public partial class BookEditForm : Form
    {
        public Book BookData { get; private set; }

        private List<Author> authors;
        private List<Genre> genres;

        public BookEditForm(List<Author> authors, List<Genre> genres, Book bookToEdit = null)
        {
            InitializeComponent();

            this.authors = authors;
            this.genres = genres;

            List<Author> authorList = new List<Author>();
            foreach (Author a in authors)
            {
                authorList.Add(a);
            }
            comboAuthor.DataSource = authorList;
            comboAuthor.DisplayMember = "Name"; 
            comboAuthor.ValueMember = "Id";     

            List<Genre> genreList = new List<Genre>();
            foreach (Genre g in genres)
            {
                genreList.Add(g);
            }
            comboGenre.DataSource = genreList;
            comboGenre.DisplayMember = "Name";
            comboGenre.ValueMember = "Id";

            if (bookToEdit != null)
            {
                this.Text = "Изменить книгу";
                txtTitle.Text = bookToEdit.Name;

                for (int i = 0; i < authors.Count; i++)
                {
                    if (authors[i].Name == bookToEdit.Author)
                    {
                        comboAuthor.SelectedValue = authors[i].Id;
                        break;
                    }
                }

                for (int i = 0; i < genres.Count; i++)
                {
                    if (genres[i].Name == bookToEdit.Genre)
                    {
                        comboGenre.SelectedValue = genres[i].Id;
                        break;
                    }
                }

                if (bookToEdit.Discount == true)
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

            else
            {
                this.Text = "Добавление книги";

                if (comboAuthor.Items.Count > 0)
                {
                    comboAuthor.SelectedIndex = 0;
                }
                if (comboGenre.Items.Count > 0)
                {
                    comboGenre.SelectedIndex = 0;
                }

                rbNo.Checked = true;
                rbYes.Checked = false;
            }

            this.btnOK.Click += btnOK_Click;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || txtTitle.Text == null)
            {
                MessageBox.Show("Введите название книги.");
                return; 
            }

            int authorId = (int)comboAuthor.SelectedValue;
            int genreId = (int)comboGenre.SelectedValue;

            string authorName = "";
            for (int i = 0; i < authors.Count; i++)
            {
                if (authors[i].Id == authorId)
                {
                    authorName = authors[i].Name;
                    break;
                }
            }

            string genreName = "";
            for (int i = 0; i < genres.Count; i++)
            {
                if (genres[i].Id == genreId)
                {
                    genreName = genres[i].Name;
                    break;
                }
            }

            bool hasDiscount = false;
            if (rbYes.Checked == true)
            {
                hasDiscount = true;
            }
            else
            {
                hasDiscount = false;
            }

            BookData = new Book();
            BookData.Name = txtTitle.Text.Trim();  
            BookData.Author = authorName;        
            BookData.Genre = genreName;       
            BookData.Discount = hasDiscount;    

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}