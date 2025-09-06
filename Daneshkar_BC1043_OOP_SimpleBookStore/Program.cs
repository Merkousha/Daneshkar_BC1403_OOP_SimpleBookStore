using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace BookStore
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("############# Menu #########");
            Console.WriteLine("1- Main program By Masoud");
            Console.WriteLine("2-Find your book");
            Console.Write("Please enter your choice: ");


            var input = Console.ReadLine();

            if (input != null)
            {
                Console.Clear();

                var selectedMenu = int.Parse(input);

                switch (selectedMenu)
                {
                    case 1:
                        {
                            // ایجاد مشتری
                            Customer customer = new Customer("Alice", "alice@example.com");
                            Console.WriteLine(customer);

                            //ایجاد دسته بندی
                            Category Category1 = new Category("Programming");
                            Category Category2 = new Category("AI");
                            Category Category3 = new Category("roman");
                            // ایجاد کتاب‌ها

                            Book book1 = new Book("C# Programming", "John Doe", 29.99m, Category1);
                            Book book2 = new Book("Learning ASP.NET", "Jane Smith", 39.99m, Category2);

                            Console.WriteLine(book1);
                            Console.WriteLine(book2);

                            // ایجاد سفارش
                            Order order = new Order();
                            order.AddBook(book1);
                            order.AddBook(book2);
                            Console.WriteLine(order);

                            // محاسبه و اعمال تخفیف درصدی
                            IDiscount percentageDiscount = new PercentageDiscount(10); // 10% تخفیف
                            decimal total = order.CalculateTotal();
                            decimal discountedTotalPercentage = percentageDiscount.ApplyDiscount(total);
                            Console.WriteLine($"Total after percentage discount: ${discountedTotalPercentage}");

                            // محاسبه و اعمال تخفیف به مبلغ ثابت
                            IDiscount fixedAmountDiscount = new FixedAmountDiscount(15); // 15 دلار تخفیف
                            decimal discountedTotalFixedAmount = fixedAmountDiscount.ApplyDiscount(total);
                            Console.WriteLine($"Total after fixed amount discount: ${discountedTotalFixedAmount}");
                            break;
                        }
                    case 2:
                        {
                            // ایجاد دسته بندی
                            var cat1 = new Category("Programming");
                            var cat2 = new Category("AI");
                            var cat3 = new Category("Roman");

                            // ایجاد لیست کتاب‌ها
                            var books = new List<Book>
                            {
                                new Book("C# Programming", "John Doe", 29.99m, cat1),
                                new Book("Learning ASP.NET", "Jane Smith", 39.99m, cat2),
                                new Book("A Christmas Carol", "Charles Dickens", 90.99m, cat3),
                                new Book("A Tale of Two Cities", "Charles Dickens", 50.99m, cat3),
                                new Book("Beyond Good and Evil", "Friedrich Nietzsche", 20.99m, cat3),
                                new Book("Crime and Punishment", "Fyodor Dostoyevsky", 30.99m, cat3),
                                new Book("David Copperfield", "Charles Dickens", 80.99m, cat3),
                                new Book("Around the World in 80 Days", "Jules Verne", 70.99m, cat3),
                                new Book("Alice’s Adventures in Wonderland", "Lewis Carroll", 60.99m, cat3),
                                new Book("Agnes Grey", "Anne Brontë", 70.99m, cat3)
                            };

                            // نمونه‌سازی از SearchBook
                            SearchBook searchBook = new SearchBook(books);

                            Console.Write("Enter keyword to search: ");
                            string keyword = Console.ReadLine();

                            var results = searchBook.Search(keyword);

                            if (results.Count > 0)
                            {
                                Console.WriteLine("Results:");
                                foreach (var book in results)
                                {
                                    Console.WriteLine(book);
                                }
                            }
                            else
                            {
                                Console.WriteLine("No books found.");
                            }

                            break;
                        }
                }
                Console.WriteLine("Nothing");
                Console.WriteLine("Nothing2");
            }


        }
    }
}
