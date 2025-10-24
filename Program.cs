using System.Text.RegularExpressions;

namespace WordsAlphabet
{
    internal class Program
    {
        class WordEntry
        {
            public int Id { get; set; }
            public string Word { get; set; } = string.Empty;
            public int Type { get; set; } // 0 — слово, 1 — сокращение.
        }

        static void Main(string[] args)
        {
            string filePath = "words.txt";

            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("——— МЕНЮ ———");
                Console.WriteLine("1. Добавить новое слово");
                Console.WriteLine("2. Показать все");
                Console.WriteLine("3. Показать только слова");
                Console.WriteLine("4. Показать только сокращения");
                Console.WriteLine("0. Выход");
                Console.Write("\nЦифра действия: ");
                string choice = Console.ReadLine()?.Trim();

                if (choice == "0") break;

                var entries = ReadEntries(filePath);

                switch (choice)
                {
                    case "1":
                        AddWord(entries, filePath);
                        break;

                    case "2":
                        ShowList(entries);
                        Wait();
                        break;

                    case "3":
                        ShowList(entries.Where(e => e.Type == 0).ToList());
                        Wait();
                        break;

                    case "4":
                        ShowList(entries.Where(e => e.Type == 1).ToList());
                        Wait();
                        break;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        Wait();
                        break;
                }
            }
        }

        static List<WordEntry> ReadEntries(string filePath)
        {
            var entries = File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 2 && int.TryParse(parts[0], out int id))
                    {
                        string word = parts[1].Trim();
                        int type = 0;

                        if (parts.Length >= 3 && int.TryParse(parts[2], out int t))
                            type = t;
                        else
                            type = DetectType(word);

                        return new WordEntry { Id = id, Word = word, Type = type };
                    }
                    return null;
                })
                .Where(e => e != null)
                .Select(e => e!)
                .OrderBy(e => e.Word, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return entries;
        }

        static void SaveEntries(List<WordEntry> entries, string filePath)
        {
            File.WriteAllLines(filePath, entries.Select(e => $"{e.Id}|{e.Word}|{e.Type}"));
        }

        static int DetectType(string word)
        {
            // сокращение — если подряд >= 2 заглавных букв.
            if (Regex.IsMatch(word, @"[A-ZА-ЯЁ]{2,}"))
                return 1;
            return 0;
        }

        static void AddWord(List<WordEntry> entries, string filePath)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Введите новое слово (или 'назад' для возврата):");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input.Equals("назад", StringComparison.OrdinalIgnoreCase))
                    break;

                if (entries.Any(e => string.Equals(e.Word, input, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Такое слово уже есть в списке.");
                    Wait();
                    continue;
                }

                int newId = entries.Count > 0 ? entries.Max(e => e.Id) + 1 : 1;
                int type = DetectType(input); // автоматическое определение.

                var newEntry = new WordEntry { Id = newId, Word = input, Type = type };
                entries.Add(newEntry);
                entries = entries.OrderBy(e => e.Word, StringComparer.OrdinalIgnoreCase).ToList();

                SaveEntries(entries, filePath);

                Console.WriteLine($"\nДобавлено: {newEntry.Id:D3} | {newEntry.Word} | {(newEntry.Type == 0 ? "слово" : "сокращение")}");
                Console.WriteLine("Введите следующее слово или 'назад' для выхода из режима добавления.");
                Console.WriteLine();
            }
        }

        static void ShowList(List<WordEntry> list)
        {
            Console.Clear();
            if (list.Count == 0)
            {
                Console.WriteLine("(список пуст)");
                return;
            }

            Console.WriteLine("ID | СЛОВО | ТИП");
            Console.WriteLine("--------------------------");
            foreach (var e in list)
                Console.WriteLine($"{e.Id:D3} | {e.Word} | {(e.Type == 0 ? "слово" : "сокращение")}");
        }

        static void Wait()
        {
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }
}