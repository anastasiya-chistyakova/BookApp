using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookApp
{
    public partial class Form1 : Form
    {
        // Список для хранения книг
        private List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Создаем три объекта Book
            Book book1 = new Book();
            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();
            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();
            book3.pages = 500; // title останется "Неизвестно"

            // Добавляем книги в список
            books.Add(book1);
            books.Add(book2);
            books.Add(book3);

            // Отображаем информацию о книгах
            DisplayBooks();
        }

        private void DisplayBooks()
        {
            // Очищаем ListBox перед добавлением новых элементов
            listBoxBooks.Items.Clear();

            // Выводим информацию о каждой книге
            foreach (Book book in books)
            {
                listBoxBooks.Items.Add(book.GetInfo());
            }
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            DisplayBooks();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Создаем новую книгу из данных формы
            Book newBook = new Book();

            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                newBook.title = txtTitle.Text;
            }

            if (int.TryParse(txtPages.Text, out int pages))
            {
                newBook.pages = pages;
            }

            books.Add(newBook);
            DisplayBooks();

            // Очищаем поля ввода
            txtTitle.Clear();
            txtPages.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            books.Clear();
            listBoxBooks.Items.Clear();
        }
    }
}