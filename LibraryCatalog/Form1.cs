using LibraryCatalog.Models;
using System.Drawing.Text;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {

        private List<Book> book = new List<Book>();


        public Form1()
        {
            InitializeComponent();

            book.Add(new Book());
            RefreshList();

        }
        private void button3_Click(object sender, EventArgs e)
        {
            // 21. Validation: Required fields[cite: 1]
            if (string.IsNullOrWhiteSpace(txtISBN.Text) ||
                string.IsNullOrWhiteSpace(txtTITLE.Text) ||
                string.IsNullOrWhiteSpace(txtAUTHOR.Text))
            {
                MessageBox.Show("Please fill in ISBN, Title, and Author.");
                return;
            }
            Book newBook;

            // 22. Validation: Year and Copies[cite: 1]
            if (string.IsNullOrWhiteSpace(txtYEAR.Text) && string.IsNullOrWhiteSpace(txtCOPIES.Text))
            {
                // Use Partial Constructor[cite: 1]
                newBook = new Book(txtISBN.Text, txtTITLE.Text, txtAUTHOR.Text);
            }
            else
            {
                if (int.TryParse(txtYEAR.Text, out int year) && int.TryParse(txtCOPIES.Text, out int copies))
                {
                    // Use Full Constructor[cite: 1]
                    newBook = new Book(txtISBN.Text, txtTITLE.Text, txtAUTHOR.Text, year, copies);
                }
                else
                {
                    MessageBox.Show("Invalid Year or Copies format.");
                    return;
                }
            }

            book.Add(newBook);
            RefreshList();
            ClearInputs();
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                // 18. Display details[cite: 1]
                txtDetails.Text = book[listBox1.SelectedIndex].GetDetails();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                Book selectedBook = book[listBox1.SelectedIndex];
                if (!selectedBook.BorrowCopy())
                {
                    MessageBox.Show("No copies available!"); // 19. Warning[cite: 1]
                }
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                book[listBox1.SelectedIndex].ReturnCopy();
                txtDetails.Text = book[listBox1.SelectedIndex].GetDetails();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                book.RemoveAt(listBox1.SelectedIndex);
                RefreshList();
                txtDetails.Clear();
            }
        }
        private void RefreshList()
        {
            listBox1.Items.Clear();
            foreach (var book in book)
            {
                listBox1.Items.Add($"{book.Title} [{book.ISBN}]");
            }
        }

        private void ClearInputs()
        {
            txtISBN.Clear();
            txtTITLE.Clear();
            txtAUTHOR.Clear();
            txtYEAR.Clear();
            txtCOPIES.Clear();
            txtISBN.Focus();
        }
    }
}
