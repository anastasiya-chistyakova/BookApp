using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp
{
    public class Book
    {
        // Поля класса с значением по умолчанию для title
        public string title = "Неизвестно";
        public int pages;

        // Метод для вывода информации о книге
        public string GetInfo()
        {
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}