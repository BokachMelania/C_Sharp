using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace FinancingManager
{
    public enum Currency { UAH, USD }
    public enum TransactionType { Income, Expense }

    public class Transaction
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public TransactionType Type { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            string currencySymbol = Currency == Currency.UAH ? "₴" : "$";
            return $"[{Date:dd.MM.yyyy HH:mm}] {Type,-7} | {Category,-15} | {Amount,10:F2} {currencySymbol} | {Description}";
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<Transaction> Transactions { get; set; } = new();

        public User(string username, string password)
        {
            Username = username;
            PasswordHash = HashPassword(password);
            CreatedDate = DateTime.Now;
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public bool VerifyPassword(string password)
        {
            string hash = HashPassword(password);
            return hash == PasswordHash;
        }
    }

    public class FinancingManager
    {
        private List<User> users = new();
        private User currentUser;
        private int nextTransactionId = 1;
        private Random random = new();

        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();
            PrintWelcome();

            while (true)
            {
                if (currentUser == null)
                {
                    ShowAuthMenu();
                }
                else
                {
                    ShowMainMenu();
                }
            }
        }

        private void PrintWelcome()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                 💰 ФІНАНСОВИЙ МЕНЕДЖЕР 💰              ║");
            Console.WriteLine("║           Обліковуйте доходи та витрати легко!         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private void ShowAuthMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n┌─ МЕНЮ ВХОДУ ─────────────────────────────────────────┐");
            Console.WriteLine("│ 1. Реєстрація нового користувача                     │");
            Console.WriteLine("│ 2. Вхід до облікового запису                         │");
            Console.WriteLine("│ 3. Вихід                                              │");
            Console.WriteLine("└───────────────────────────────────────────────────────┘");
            Console.ResetColor();

            string choice = GetInput("Виберіть опцію (1-3): ");

            switch (choice)
            {
                case "1":
                    Register();
                    break;
                case "2":
                    Login();
                    break;
                case "3":
                    Environment.Exit(0);
                    break;
                default:
                    PrintError("Невірна опція! Спробуйте ще раз.");
                    break;
            }
        }

        private void Register()
        {
            Console.Clear();
            PrintWelcome();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               📝 РЕЄСТРАЦІЯ КОРИСТУВАЧА                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            string username = GetInput("Введіть ім'я користувача (мін. 3 символи): ");

            if (username.Length < 3)
            {
                PrintError("Ім'я користувача занадто коротке!");
                return;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                PrintError("Це ім'я вже зареєстровано!");
                return;
            }

            if (!VerifyNotBot())
            {
                PrintError("Перевірка не пройдена! Спробуйте ще раз.");
                return;
            }

            string password = GetPassword("Введіть пароль (мін. 6 символів): ");

            if (password.Length < 6)
            {
                PrintError("Пароль занадто короткий!");
                return;
            }

            if (!ValidatePassword(password))
            {
                PrintError("Пароль має містити літери та цифри!");
                return;
            }

            User newUser = new(username, password);
            newUser.Id = users.Count + 1;
            users.Add(newUser);

            PrintSuccess($"Користувач '{username}' успішно зареєстрований!");
            System.Threading.Thread.Sleep(1500);
        }

        private void Login()
        {
            Console.Clear();
            PrintWelcome();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    🔐 ВХІД ДО СИСТЕМИ                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            string username = GetInput("Введіть ім'я користувача: ");
            User user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                PrintError("Користувача не знайдено!");
                return;
            }

            string password = GetPassword("Введіть пароль: ");

            if (!user.VerifyPassword(password))
            {
                PrintError("Невірний пароль!");
                return;
            }

            currentUser = user;
            PrintSuccess($"Ласкаво просимо, {user.Username}!");
            System.Threading.Thread.Sleep(1500);
            Console.Clear();
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            PrintWelcome();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n👤 Користувач: {currentUser.Username}");
            Console.WriteLine($"📊 Всього записів: {currentUser.Transactions.Count}\n");

            Console.WriteLine("┌─ ОСНОВНЕ МЕНЮ ────────────────────────────────────────┐");
            Console.WriteLine("│ 1. ➕ Додати дохід                                      │");
            Console.WriteLine("│ 2. ➖ Додати витрату                                    │");
            Console.WriteLine("│ 3. 📋 Переглянути всі записи                           │");
            Console.WriteLine("│ 4. 📊 Статистика і звіти                               │");
            Console.WriteLine("│ 5. 🔍 Пошук за категорією                              │");
            Console.WriteLine("│ 6. 🗑️  Видалити запис                                  │");
            Console.WriteLine("│ 7. 🚪 Вихід                                             │");
            Console.WriteLine("└───────────────────────────────────────────────────────┘");
            Console.ResetColor();

            string choice = GetInput("Виберіть опцію (1-7): ");

            switch (choice)
            {
                case "1":
                    AddTransaction(TransactionType.Income);
                    break;
                case "2":
                    AddTransaction(TransactionType.Expense);
                    break;
                case "3":
                    ViewTransactions();
                    break;
                case "4":
                    ShowStatistics();
                    break;
                case "5":
                    SearchByCategory();
                    break;
                case "6":
                    DeleteTransaction();
                    break;
                case "7":
                    Logout();
                    break;
                default:
                    PrintError("Невірна опція!");
                    break;
            }
        }

        private void AddTransaction(TransactionType type)
        {
            Console.Clear();
            PrintWelcome();
            string typeStr = type == TransactionType.Income ? "ДОХІД" : "ВИТРАТА";
            Console.ForegroundColor = type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"╔════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║                   ➕ ДОДАТИ {typeStr}                  ║");
            Console.WriteLine($"╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            string[] categories = type == TransactionType.Income
                ? new[] { "Зарплата", "Фриланс", "Інвестиції", "Подарунок", "Інше" }
                : new[] { "Їжа", "Транспорт", "Розваги", "Комунальні", "Шопінг", "Інше" };

            Console.WriteLine("Доступні категорії:");
            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {categories[i]}");
            }

            string catChoice = GetInput("Виберіть категорію (1-" + categories.Length + "): ");
            if (!int.TryParse(catChoice, out int catIdx) || catIdx < 1 || catIdx > categories.Length)
            {
                PrintError("Невірна категорія!");
                return;
            }

            string category = categories[catIdx - 1];

            if (category == "Інше")
            {
                category = GetInput("Введіть назву категорії: ");
            }

            string amountStr = GetInput("Введіть суму: ");
            if (!decimal.TryParse(amountStr, out decimal amount) || amount <= 0)
            {
                PrintError("Невірна сума!");
                return;
            }

            Console.WriteLine("\nОберіть валюту:");
            Console.WriteLine("  1. ₴ Гривня (UAH)");
            Console.WriteLine("  2. $ Долар (USD)");
            string currChoice = GetInput("Вибір (1-2): ");
            Currency currency = currChoice == "2" ? Currency.USD : Currency.UAH;

            string description = GetInput("Введіть опис (опціонально): ");

            Transaction trans = new()
            {
                Id = nextTransactionId++,
                Category = category,
                Amount = amount,
                Currency = currency,
                Type = type,
                Date = DateTime.Now,
                Description = string.IsNullOrWhiteSpace(description) ? "-" : description
            };

            currentUser.Transactions.Add(trans);
            PrintSuccess("✓ Запис успішно додано!");
            System.Threading.Thread.Sleep(1500);
        }

        private void ViewTransactions()
        {
            Console.Clear();
            PrintWelcome();

            if (currentUser.Transactions.Count == 0)
            {
                PrintError("Немає записів для показу!");
                GetInput("Натисніть Enter для продовження...");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   📋 ВСІ ЗАПИСИ                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            var sortedTransactions = currentUser.Transactions.OrderByDescending(t => t.Date);

            foreach (var trans in sortedTransactions)
            {
                if (trans.Type == TransactionType.Income)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(trans.ToString());
                Console.ResetColor();
            }

            Console.WriteLine();
            GetInput("Натисніть Enter для продовження...");
        }

        private void ShowStatistics()
        {
            Console.Clear();
            PrintWelcome();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               📊 СТАТИСТИКА І ЗВІТИ                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            if (currentUser.Transactions.Count == 0)
            {
                PrintError("Немає даних для статистики!");
                GetInput("Натисніть Enter для продовження...");
                return;
            }

            var incomes = currentUser.Transactions.Where(t => t.Type == TransactionType.Income).ToList();
            var expenses = currentUser.Transactions.Where(t => t.Type == TransactionType.Expense).ToList();

            decimal totalIncomeUAH = incomes.Where(t => t.Currency == Currency.UAH).Sum(t => t.Amount);
            decimal totalIncomeUSD = incomes.Where(t => t.Currency == Currency.USD).Sum(t => t.Amount);
            decimal totalExpenseUAH = expenses.Where(t => t.Currency == Currency.UAH).Sum(t => t.Amount);
            decimal totalExpenseUSD = expenses.Where(t => t.Currency == Currency.USD).Sum(t => t.Amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("💰 ДОХОДИ:");
            Console.WriteLine($"   ₴ Гривня: {totalIncomeUAH,10:F2}");
            Console.WriteLine($"   $ Долар:  {totalIncomeUSD,10:F2}");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("💸 ВИТРАТИ:");
            Console.WriteLine($"   ₴ Гривня: {totalExpenseUAH,10:F2}");
            Console.WriteLine($"   $ Долар:  {totalExpenseUSD,10:F2}");
            Console.ResetColor();
            Console.WriteLine();

            decimal balanceUAH = totalIncomeUAH - totalExpenseUAH;
            decimal balanceUSD = totalIncomeUSD - totalExpenseUSD;

            Console.ForegroundColor = balanceUAH >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine("📈 БАЛАНС:");
            Console.WriteLine($"   ₴ Гривня: {balanceUAH,10:F2}");
            Console.ResetColor();

            Console.ForegroundColor = balanceUSD >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"   $ Долар:  {balanceUSD,10:F2}");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("📊 СТАТИСТИКА ПО КАТЕГОРІЯМ (ВИТРАТИ):");
            var expensesByCategory = expenses.GroupBy(t => t.Category);
            foreach (var group in expensesByCategory)
            {
                decimal categoryTotal = group.Sum(t => t.Amount);
                Console.WriteLine($"   {group.Key,-15} - {categoryTotal,10:F2} ({group.Count()} записів)");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("📊 СТАТИСТИКА ПО КАТЕГОРІЯМ (ДОХОДИ):");
            var incomesByCategory = incomes.GroupBy(t => t.Category);
            foreach (var group in incomesByCategory)
            {
                decimal categoryTotal = group.Sum(t => t.Amount);
                Console.WriteLine($"   {group.Key,-15} - {categoryTotal,10:F2} ({group.Count()} записів)");
            }

            Console.ResetColor();
            Console.WriteLine();

            GetInput("Натисніть Enter для продовження...");
        }

        private void SearchByCategory()
        {
            Console.Clear();
            PrintWelcome();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               🔍 ПОШУК ЗА КАТЕГОРІЄЮ                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            string searchCategory = GetInput("Введіть назву категорії для пошуку: ");
            var results = currentUser.Transactions
                .Where(t => t.Category.Contains(searchCategory, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.Date);

            if (!results.Any())
            {
                PrintError("Записів за цією категорією не знайдено!");
                GetInput("Натисніть Enter для продовження...");
                return;
            }

            Console.WriteLine($"\nЗнайдено {results.Count()} записів:\n");
            foreach (var trans in results)
            {
                if (trans.Type == TransactionType.Income)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(trans.ToString());
                Console.ResetColor();
            }

            Console.WriteLine();
            GetInput("Натисніть Enter для продовження...");
        }

        private void DeleteTransaction()
        {
            Console.Clear();
            PrintWelcome();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                 🗑️  ВИДАЛИТИ ЗАПИС                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            ViewTransactions();

            string idStr = GetInput("Введіть ID запису для видалення: ");
            if (!int.TryParse(idStr, out int id))
            {
                PrintError("Невірний ID!");
                return;
            }

            var trans = currentUser.Transactions.FirstOrDefault(t => t.Id == id);
            if (trans == null)
            {
                PrintError("Запис не знайдено!");
                return;
            }

            currentUser.Transactions.Remove(trans);
            PrintSuccess("✓ Запис успішно видалено!");
            System.Threading.Thread.Sleep(1500);
        }

        private void Logout()
        {
            currentUser = null;
            PrintSuccess("Ви успішно вийшли з системи!");
            System.Threading.Thread.Sleep(1500);
            Console.Clear();
        }

        private bool VerifyNotBot()
        {
            Console.WriteLine("\n🤖 ПЕРЕВІРКА: ВИ НЕ БОТ?\n");
            int num1 = random.Next(1, 20);
            int num2 = random.Next(1, 20);
            int correct = num1 + num2;

            Console.WriteLine($"Розв'яжіть просту задачу: {num1} + {num2} = ?");
            string answer = GetInput("Ваша відповідь: ");

            if (!int.TryParse(answer, out int result) || result != correct)
            {
                return false;
            }

            PrintSuccess("✓ Перевірка пройдена!");
            return true;
        }

        private bool ValidatePassword(string password)
        {
            bool hasLetters = Regex.IsMatch(password, @"[a-zA-Zа-яА-ЯіІєЄґҐ]");
            bool hasDigits = Regex.IsMatch(password, @"\d");
            return hasLetters && hasDigits;
        }

        private string GetInput(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(prompt);
            Console.ResetColor();
            return Console.ReadLine() ?? "";
        }

        private string GetPassword(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(prompt);
            Console.ResetColor();

            string password = "";
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                    break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return password;
        }

        private void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ {message}");
            Console.ResetColor();
            System.Threading.Thread.Sleep(1500);
        }

        private void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ {message}");
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            FinancingManager manager = new();
            manager.Run();
        }
    }
}
