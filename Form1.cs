namespace LibraryMangementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var context = new Librarycontext())
            {
                // Insert only if DB is empty
                if (!context.Authors.Any())
                {
                    // Authors
                    context.Authors.AddRange(
                        new Author { Name = "J.K. Rowling" },
                        new Author { Name = "Dan Brown" },
                        new Author { Name = "George Orwell" }
                    );

                    // Categories
                    context.Categories.AddRange(
                        new Category { CategoryName = "Fantasy" },
                        new Category { CategoryName = "Thriller" },
                        new Category { CategoryName = "Science Fiction" }
                    );

                    context.SaveChanges();

                    // Books
                    context.Books.AddRange(
                        new Book { Title = "Harry Potter 1", AuthorId = 2, CategoryId = 2 },
                        new Book { Title = "Harry Potter 2", AuthorId = 2, CategoryId = 2 },
                        new Book { Title = "Inferno", AuthorId = 2, CategoryId = 2 },
                        new Book { Title = "The Da Vinci Code", AuthorId = 2, CategoryId = 2 },
                        new Book { Title = "1984", AuthorId = 3, CategoryId = 3 }
                    );

                    context.SaveChanges();
                }

            }
        }

        private void btnLoadAuthors_Click(object sender, EventArgs e)
        {
            using (var context = new Librarycontext())
            {
                dataGridViewAuthors.DataSource = context.Authors.ToList();
            }
        }

        private void btnLoadCategories_Click(object sender, EventArgs e)
        {
            using (var context = new Librarycontext())
            {
                dataGridViewCategories.DataSource = context.Categories.ToList();
            }
        }

        private void btnLoadBooks_Click(object sender, EventArgs e)
        {
            using (var context = new Librarycontext())
            {
                dataGridViewBooks.DataSource = context.Books.ToList();
            }
        }

        private void btnRunQueries_Click(object sender, EventArgs e)
        {
            using (var context = new Librarycontext())
            {
                // Example: Books + Authors
                var result = from b in context.Books
                             join a in context.Authors
                             on b.AuthorId equals a.AuthorId
                             select new
                             {
                                 Book = b.Title,
                                 Author = a.Name
                             };

                dataGridViewResults.DataSource = result.ToList();
            }
        }
    }
}
