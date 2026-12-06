using System;
using System.Globalization;
using System.Text;

namespace Museum
{
    internal class Program
    {
        const int Capacity = 100;
        const decimal MaxValue = 1000000000m;
        const int TitleLength = 24;
        const int AuthorLength = 18;
        const int ConditionLength = 12;
        const int CatCapacity = 20;
        const int CategoryLength = 13;
        const double MaterialRate = 140.0;
        const double WorkRate = 400.0;

        static int[] ids = new int[Capacity];
        static string[] titles = new string[Capacity];
        static string[] authors = new string[Capacity];
        static int[] years = new int[Capacity];
        static int[] sectionIds = new int[Capacity];
        static decimal[] values = new decimal[Capacity];
        static string[] conditions = new string[Capacity];
        static bool[] exhibited = new bool[Capacity];
        static int count = 0;
        static int nextId = 1;
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;

        static string[] fieldNames =
        {
            "Інвентарний номер", "Назва", "Автор", "Рік створення",
            "Розділ експозиції", "Оцінна вартість", "Стан", "Чи виставлений"
        };

        static string[] fieldTypes =
        {
            "int", "string", "string", "int", "int", "decimal", "string", "bool"
        };

        static string[] sectionNames =
        {
            "Живопис", "Скульптура", "Кераміка", "Графіка", "Нумізматика", "Тканини"
        };

        static int[] sectionBase = { 60, 40, 30, 25, 20, 35 };

        static string[] dayNames = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

        static double[] dayFactor = { 0.8, 0.8, 0.9, 1.0, 1.2, 1.6, 1.5 };

        static string[] periodNames = { "до 1800", "1800–1899", "1900–1949", "1950–1999", "з 2000" };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowExhibits(); Pause(); break;
                    case "2": AddExhibit(); Pause(); break;
                    case "3": SearchExhibits(); Pause(); break;
                    case "4": EditExhibit(); Pause(); break;
                    case "5": DeleteExhibit(); Pause(); break;
                    case "6": ShowPivot(); Pause(); break;
                    case "7": ShowSummary(); Pause(); break;
                    case "8": CategoryMenu(); Pause(); break;
                    case "9": FillSampleData(); Pause(); break;
                    case "10": ShowAbout(count, Capacity); Pause(); break;
                    case "11": ShowCostTable(); Pause(); break;
                    case "12": ShowVisitorsTable(); Pause(); break;
                    case "13": ShowPassingDemo(); Pause(); break;
                    case "0": running = false; ShowGoodbye(); break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Музей ===");
            Console.WriteLine("1 — показати всі експонати");
            Console.WriteLine("2 — додати експонат");
            Console.WriteLine("3 — знайти експонат");
            Console.WriteLine("4 — змінити експонат");
            Console.WriteLine("5 — видалити експонат");
            Console.WriteLine("6 — зведена таблиця");
            Console.WriteLine("7 — підсумки");
            Console.WriteLine("8 — довідник розділів");
            Console.WriteLine("9 — заповнити тестовими даними");
            Console.WriteLine("10 — довідка про програму");
            Console.WriteLine("11 — вартість реставрації залежно від площі");
            Console.WriteLine("12 — відвідуваність розділів за тиждень");
            Console.WriteLine("13 — дослід: значиме й посилальне");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowGoodbye()
        {
            Console.WriteLine("До побачення.");
        }

        static void ShowUnknownChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        static void ShowAbout(int used, int capacity)
        {
            Console.WriteLine("Тема №28: Музей.");
            Console.WriteLine("Сутність: експонат. Полів: " + fieldNames.Length + ".");
            for (int i = 0; i < fieldNames.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {fieldNames[i]} — {fieldTypes[i]}");
            }
            Console.WriteLine($"Місткість сховища: {capacity} записів, зайнято: {used}.");
        }

        static void ShowCostTable()
        {
            double start = ReadDouble("Початок проміжку, м² (0,1–20): ", 0.1, 20);
            double end = ReadDouble("Кінець проміжку, м² (від початку до 20): ", start, 20);
            double step = ReadDouble("Крок, м² (0,1–5): ", 0.1, 5);
            Console.WriteLine();
            PrintCostTable(start, end, step);
        }

        static double CalculateMaterialsCost(double area, double rate)
        {
            return rate * area;
        }

        static double CalculateWorkCost(double area, double rate)
        {
            return rate * Math.Sqrt(area);
        }

        static void PrintCostTable(double start, double end, double step)
        {
            if (step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути додатним.");
                return;
            }
            if (end < start)
            {
                Console.WriteLine("Помилка: кінець проміжку менший за початок.");
                return;
            }

            Console.WriteLine("Вартість реставрації залежно від площі пошкодження");
            Console.WriteLine("Площа, м²".PadLeft(10) + "Матеріали, грн".PadLeft(16) +
                              "Робота, грн".PadLeft(14));
            Console.WriteLine(new string('-', 40));

            for (double area = start; area <= end + 1e-9; area += step)
            {
                double materials = CalculateMaterialsCost(area, MaterialRate);
                double work = CalculateWorkCost(area, WorkRate);
                Console.WriteLine($"{area,10:F2}{materials,16:F2}{work,14:F2}");
            }
        }

        static void ShowVisitorsTable()
        {
            int maxRows = sectionNames.Length;
            int maxCols = dayNames.Length;
            int rows = ReadInt("Скільки розділів показати (1–" + maxRows + "): ", 1, maxRows);
            int cols = ReadInt("Скільки днів показати (1–" + maxCols + "): ", 1, maxCols);
            Console.WriteLine();
            PrintVisitorsTable(rows, cols);
        }

        static int CalculateVisitors(int section, int day)
        {
            return (int)Math.Round(sectionBase[section] * dayFactor[day], MidpointRounding.AwayFromZero);
        }

        static int SumSectionVisitors(int section, int cols)
        {
            int sum = 0;
            for (int c = 0; c < cols; c++)
            {
                sum += CalculateVisitors(section, c);
            }
            return sum;
        }

        static int SumDayVisitors(int day, int rows)
        {
            int sum = 0;
            for (int r = 0; r < rows; r++)
            {
                sum += CalculateVisitors(r, day);
            }
            return sum;
        }

        static void PrintVisitorsTable(int rows, int cols)
        {
            Console.WriteLine("Кількість відвідувачів розділів за днями тижня");
            Console.Write("Розділ".PadRight(14));
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{dayNames[c],8}");
            }
            Console.WriteLine("Разом".PadLeft(8));

            int grand = 0;
            for (int r = 0; r < rows; r++)
            {
                Console.Write(sectionNames[r].PadRight(14));
                for (int c = 0; c < cols; c++)
                {
                    Console.Write($"{CalculateVisitors(r, c),8}");
                }
                int rowSum = SumSectionVisitors(r, cols);
                Console.WriteLine($"{rowSum,8}");
                grand += rowSum;
            }

            Console.Write("Разом".PadRight(14));
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{SumDayVisitors(c, rows),8}");
            }
            Console.WriteLine($"{grand,8}");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                double value;
                bool isNumber = double.TryParse(input.Trim().Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out value);

                if (!isNumber || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: потрібне число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                int value;
                bool isNumber = int.TryParse(input.Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out value);

                if (!isNumber)
                {
                    Console.WriteLine("Помилка: потрібне ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static string ReadText(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (input.Length == 0)
                {
                    Console.WriteLine("Помилка: рядок не може бути порожнім.");
                    continue;
                }
                if (input.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }
                return input;
            }
        }

        static decimal ReadDecimal(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                decimal value;
                bool isNumber = decimal.TryParse(input.Trim().Replace(',', '.'),
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out value);

                if (!isNumber)
                {
                    Console.WriteLine("Помилка: потрібне число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();

                if (answer == "так")
                {
                    return true;
                }
                if (answer == "ні")
                {
                    return false;
                }
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void StoreExhibit(string title, string author, int year, int sectionId,
            decimal value, string condition, bool isExhibited)
        {
            ids[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            years[count] = year;
            sectionIds[count] = sectionId;
            values[count] = value;
            conditions[count] = condition;
            exhibited[count] = isExhibited;
            count++;
            nextId++;
        }

        static void AddExhibit()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }
            if (!HasActiveCategory())
            {
                Console.WriteLine("Немає активних розділів. Спершу додайте розділ (пункт 8).");
                return;
            }

            string title = ReadText("Назва: ", TitleLength);
            string author = ReadText("Автор: ", AuthorLength);
            int year = ReadInt($"Рік створення (1–{DateTime.Today.Year}): ", 1, DateTime.Today.Year);
            int sectionId = ReadCategory();
            decimal value = ReadDecimal("Оцінна вартість, грн (0–1000000000): ", 0m, MaxValue);
            string condition = ReadText("Стан (добрий, задовільний, реставрація): ", ConditionLength);
            bool isExhibited = ReadYesNo("Виставлений зараз (так/ні): ");

            StoreExhibit(title, author, year, sectionId, value, condition, isExhibited);
            Console.WriteLine($"Додано експонат №{ids[count - 1]}.");
        }

        static void FillSampleData()
        {
            string[] sampleTitles =
            {
                "Козак із бандурою", "Бронзова статуетка", "Глечик з розписом", "Гравюра «Старий Київ»",
                "Срібна монета", "Рушник весільний", "Пейзаж з млином"
            };
            string[] sampleAuthors =
            {
                "Невідомий автор", "Остап Левицький", "Невідомий автор", "Ірина Мельник",
                "Невідомий автор", "Невідомий автор", "Олена Гнатюк"
            };
            int[] sampleYears = { 1780, 1925, 1890, 1958, 1648, 1910, 1972 };
            string[] sampleSections =
            {
                "Живопис", "Скульптура", "Кераміка", "Графіка", "Нумізматика", "Тканини", "Живопис"
            };
            decimal[] sampleValues = { 350000m, 120500.50m, 18000m, 42000m, 96000m, 27300.75m, 88000m };
            string[] sampleConditions =
            {
                "добрий", "задовільний", "реставрація", "добрий", "добрий", "задовільний", "добрий"
            };
            bool[] sampleExhibited = { true, true, false, true, false, true, true };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, решту записів не додано.");
                    break;
                }
                StoreExhibit(sampleTitles[i], sampleAuthors[i], sampleYears[i], EnsureCategory(sampleSections[i]),
                    sampleValues[i], sampleConditions[i], sampleExhibited[i]);
                added++;
            }
            Console.WriteLine($"Додано тестових експонатів: {added}. Усього: {count}.");
        }

        static void ShowExhibits()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів поки немає.");
                return;
            }

            PrintExhibitsHeader();
            for (int i = 0; i < count; i++)
            {
                PrintExhibitRow(i);
            }

            Console.WriteLine($"\nЕкспонатів: {count}.");
            Console.WriteLine($"Загальна оцінна вартість: {CalculateTotalValue(values, count):F2} грн");
            Console.WriteLine($"Середня оцінна вартість: {CalculateAverageValue(values, count):F2} грн");
        }

        static decimal CalculateTotalValue(decimal[] valueArray, int used)
        {
            decimal sum = 0;
            for (int i = 0; i < used; i++)
            {
                sum += valueArray[i];
            }
            return sum;
        }

        static decimal CalculateAverageValue(decimal[] valueArray, int used)
        {
            if (used == 0)
            {
                return 0;
            }
            return CalculateTotalValue(valueArray, used) / used;
        }

        static void PrintExhibitsHeader()
        {
            Console.WriteLine($"{"№",4}  {"Назва",-26}{"Автор",-20}{"Рік",6}  {"Розділ",-14}" +
                              $"{"Вартість, грн",15}  {"Стан",-14}{"Виставл.",9}");
            Console.WriteLine(new string('-', 114));
        }

        static void PrintExhibitRow(int i)
        {
            string mark = exhibited[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {titles[i],-26}{authors[i],-20}{years[i],6}  " +
                              $"{CategoryName(sectionIds[i]),-14}{values[i],15:F2}  {conditions[i],-14}{mark,9}");
        }

        static void SearchExhibits()
        {
            if (count == 0) { Console.WriteLine("Експонатів поки немає."); return; }

            Console.WriteLine("1 — за частиною назви");
            Console.WriteLine("2 — за діапазоном оцінної вартості");
            int mode = ReadInt("Ваш вибір (1–2): ", 1, 2);
            Console.WriteLine();

            if (mode == 1) { SearchByTitle(); } else { SearchByValue(); }
        }

        static void ShowMatch(int i, ref int found)
        {
            if (found == 0) { PrintExhibitsHeader(); }
            PrintExhibitRow(i);
            found++;
        }

        static void ShowFound(int found, string emptyMessage)
        {
            Console.WriteLine(found == 0 ? emptyMessage : $"\nЗнайдено: {found}.");
        }

        static void SearchByTitle()
        {
            string query = ReadText("Частина назви: ", TitleLength);
            Console.WriteLine();

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (titles[i].Contains(query)) { ShowMatch(i, ref found); }
            }
            ShowFound(found, $"Експонатів, назва яких містить «{query}», не знайдено.");
        }

        static void SearchByValue()
        {
            decimal lower = ReadDecimal("Вартість від, грн: ", 0m, MaxValue);
            decimal upper = ReadDecimal("Вартість до, грн: ", 0m, MaxValue);
            Console.WriteLine();

            if (lower > upper)
            {
                Console.WriteLine("Помилка: нижня межа більша за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (values[i] >= lower && values[i] <= upper) { ShowMatch(i, ref found); }
            }
            ShowFound(found, $"У діапазоні {lower:F2}–{upper:F2} грн експонатів немає.");
        }

        static int FindIndexById(int[] idArray, int used, int id)
        {
            for (int i = 0; i < used; i++)
            {
                if (idArray[i] == id) { return i; }
            }
            return -1;
        }

        static string AskKeep(string label, string current)
        {
            Console.Write($"{label} [{current}]: ");
            return (Console.ReadLine() ?? "").Trim();
        }

        static string EditText(string label, string current, int maxLength)
        {
            while (true)
            {
                string input = AskKeep(label, current);
                if (input.Length == 0) { return current; }
                if (input.Length <= maxLength) { return input; }
                Console.WriteLine($"Помилка: не більше {maxLength} символів.");
            }
        }

        static int EditInt(string label, int current, int min, int max)
        {
            while (true)
            {
                string input = AskKeep(label, current.ToString());
                if (input.Length == 0) { return current; }
                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static decimal EditDecimal(string label, decimal current, decimal min, decimal max)
        {
            while (true)
            {
                string input = AskKeep(label, current.ToString("F2"));
                if (input.Length == 0) { return current; }
                if (decimal.TryParse(input.Replace(',', '.'),
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static bool EditYesNo(string label, bool current)
        {
            while (true)
            {
                string input = AskKeep(label, current ? "так" : "ні").ToLower();
                if (input.Length == 0) { return current; }
                if (input == "так") { return true; }
                if (input == "ні") { return false; }
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void EditExhibit()
        {
            if (count == 0) { Console.WriteLine("Експонатів поки немає."); return; }

            int id = ReadInt("Номер експоната: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Експоната №{id} немає."); return; }

            Console.WriteLine("Порожній Enter лишає поле без змін. Номер не змінюється.");
            titles[index] = EditText("Назва", titles[index], TitleLength);
            authors[index] = EditText("Автор", authors[index], AuthorLength);
            years[index] = EditInt("Рік створення", years[index], 1, DateTime.Today.Year);
            sectionIds[index] = EditCategory(sectionIds[index]);
            values[index] = EditDecimal("Оцінна вартість, грн", values[index], 0m, MaxValue);
            conditions[index] = EditText("Стан", conditions[index], ConditionLength);
            exhibited[index] = EditYesNo("Виставлений зараз (так/ні)", exhibited[index]);

            Console.WriteLine();
            Console.WriteLine("Запис оновлено.");
            PrintExhibitsHeader();
            PrintExhibitRow(index);
        }

        static void DeleteExhibit()
        {
            if (count == 0) { Console.WriteLine("Експонатів поки немає."); return; }

            int id = ReadInt("Номер експоната: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Експоната №{id} немає."); return; }

            if (!ReadYesNo($"Видалити експонат №{id} ({titles[index]})? (так/ні): "))
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                authors[i] = authors[i + 1];
                years[i] = years[i + 1];
                sectionIds[i] = sectionIds[i + 1];
                values[i] = values[i + 1];
                conditions[i] = conditions[i + 1];
                exhibited[i] = exhibited[i + 1];
            }
            count--;
            Console.WriteLine($"Експонат №{id} видалено. Лишилося: {count}.");
        }

        static void Summarize(int[] idArray, decimal[] valueArray, bool[] exhibitedArray,
            int used, out int total, out decimal exhibitedSum, out decimal max, out int maxId,
            out decimal min, out int minId, out decimal average)
        {
            total = 0; exhibitedSum = 0; average = 0;
            max = 0; maxId = 0; min = 0; minId = 0;
            if (used == 0) { return; }

            max = valueArray[0]; maxId = idArray[0];
            min = valueArray[0]; minId = idArray[0];
            decimal sum = 0;

            for (int i = 0; i < used; i++)
            {
                total++;
                sum += valueArray[i];
                if (exhibitedArray[i]) { exhibitedSum += valueArray[i]; }
                if (valueArray[i] > max) { max = valueArray[i]; maxId = idArray[i]; }
                if (valueArray[i] < min) { min = valueArray[i]; minId = idArray[i]; }
            }
            average = sum / total;
        }

        static void ShowSummary()
        {
            if (count == 0)
            {
                Console.WriteLine("Підсумки недоступні: експонатів поки немає.");
                return;
            }

            int total, maxId, minId;
            decimal exhibitedSum, max, min, average;
            Summarize(ids, values, exhibited, count, out total, out exhibitedSum,
                out max, out maxId, out min, out minId, out average);

            Console.WriteLine($"Експонатів: {total}");
            Console.WriteLine($"Сумарна вартість виставлених: {exhibitedSum:F2} грн");
            Console.WriteLine($"Найдорожчий: {max:F2} грн (експонат №{maxId})");
            Console.WriteLine($"Найдешевший: {min:F2} грн (експонат №{minId})");
            Console.WriteLine($"Середня вартість: {average:F2} грн");
        }

        static string CategoryName(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) { return catNames[i]; }
            }
            return "(невідома)";
        }

        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) { return i; }
            }
            return -1;
        }

        static int CategoryIndexByName(string name)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower()) { return i; }
            }
            return -1;
        }

        static int StoreCategory(string name)
        {
            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;
            return nextCatId - 1;
        }

        static void AddCategory()
        {
            if (catCount == CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }

            string name = ReadText("Назва розділу: ", CategoryLength);
            if (CategoryIndexByName(name) != -1)
            {
                Console.WriteLine("Такий розділ уже є.");
                return;
            }

            int id = StoreCategory(name);
            Console.WriteLine($"Додано розділ №{id}.");
        }

        static void ShowCategories()
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }

            Console.WriteLine($"{"Код",4}  {"Назва",-16}{"Активний",9}");
            Console.WriteLine(new string('-', 31));
            for (int i = 0; i < catCount; i++)
            {
                string mark = catActive[i] ? "так" : "ні";
                Console.WriteLine($"{catIds[i],4}  {catNames[i],-16}{mark,9}");
            }
            Console.WriteLine($"\nПозицій: {catCount}.");
        }

        static void ToggleCategory()
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }

            ShowCategories();
            Console.WriteLine();
            int index = CategoryIndex(ReadInt("Код розділу: ", 1, int.MaxValue));
            if (index == -1) { Console.WriteLine("Такого розділу немає."); return; }

            catActive[index] = !catActive[index];
            string state = catActive[index] ? "увімкнено" : "вимкнено";
            Console.WriteLine($"Розділ «{catNames[index]}» {state}.");
        }

        static void CategoryMenu()
        {
            Console.WriteLine("1 — показати довідник");
            Console.WriteLine("2 — додати розділ");
            Console.WriteLine("3 — вимкнути або увімкнути розділ");
            int mode = ReadInt("Ваш вибір (1–3): ", 1, 3);
            Console.WriteLine();

            if (mode == 1) { ShowCategories(); }
            else if (mode == 2) { AddCategory(); }
            else { ToggleCategory(); }
        }

        static bool IsActiveCategory(int id)
        {
            int index = CategoryIndex(id);
            return index >= 0 && catActive[index];
        }

        static bool HasActiveCategory()
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) { return true; }
            }
            return false;
        }

        static void ShowActiveCategories()
        {
            Console.WriteLine("Розділи експозиції:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) { Console.WriteLine($"  {catIds[i]} — {catNames[i]}"); }
            }
        }

        static int ReadCategory()
        {
            ShowActiveCategories();
            while (true)
            {
                int id = ReadInt("Код розділу: ", 1, int.MaxValue);
                if (IsActiveCategory(id)) { return id; }
                Console.WriteLine("Помилка: оберіть код із переліку.");
            }
        }

        static int EditCategory(int current)
        {
            ShowActiveCategories();
            while (true)
            {
                string input = AskKeep("Розділ, код", $"{current} — {CategoryName(current)}");
                if (input.Length == 0) { return current; }
                if (int.TryParse(input, out int id) && IsActiveCategory(id)) { return id; }
                Console.WriteLine("Помилка: оберіть код із переліку.");
            }
        }

        static int EnsureCategory(string name)
        {
            int index = CategoryIndexByName(name);
            if (index >= 0) { return catIds[index]; }
            return catCount < CatCapacity ? StoreCategory(name) : 0;
        }

        static int PeriodIndex(int year)
        {
            if (year < 1800) { return 0; }
            if (year < 1900) { return 1; }
            if (year < 1950) { return 2; }
            if (year < 2000) { return 3; }
            return 4;
        }

        static decimal[,] BuildGrid(bool sumMode)
        {
            decimal[,] grid = new decimal[catCount, periodNames.Length];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(sectionIds[k]);
                if (row >= 0) { grid[row, PeriodIndex(years[k])] += sumMode ? values[k] : 1; }
            }
            return grid;
        }

        static void PrintPivot(decimal[,] grid, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string format = sumMode ? "F2" : "F0";
            decimal[] colTotals = new decimal[cols];
            decimal grandTotal = 0;

            Console.Write("Розділ".PadRight(14));
            for (int j = 0; j < cols; j++) { Console.Write(periodNames[j].PadLeft(13)); }
            Console.WriteLine("Разом".PadLeft(13));
            Console.WriteLine(new string('-', 14 + 13 * (cols + 1)));

            for (int i = 0; i < rows; i++)
            {
                decimal rowTotal = 0;
                Console.Write(catNames[i].PadRight(14));
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(grid[i, j].ToString(format).PadLeft(13));
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                Console.WriteLine(rowTotal.ToString(format).PadLeft(13));
                grandTotal += rowTotal;
            }

            decimal colSum = 0;
            Console.Write("Разом".PadRight(14));
            for (int j = 0; j < cols; j++)
            {
                Console.Write(colTotals[j].ToString(format).PadLeft(13));
                colSum += colTotals[j];
            }
            Console.WriteLine(grandTotal.ToString(format).PadLeft(13));

            string rowsText = grandTotal.ToString(format);
            string colsText = colSum.ToString(format);
            string verdict = grandTotal == colSum ? "збіглися" : "НЕ збіглися";
            Console.WriteLine($"\nПеревірка: сума підсумків рядків {rowsText}, " +
                              $"стовпців {colsText} — {verdict}.");
        }

        static void ShowPivot()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній, зведену таблицю будувати нема з чого.");
                return;
            }
            if (count == 0) { Console.WriteLine("Експонатів поки немає."); return; }

            Console.WriteLine("1 — кількість експонатів");
            Console.WriteLine("2 — сума оцінної вартості, грн");
            bool sumMode = ReadInt("Режим (1–2): ", 1, 2) == 2;
            Console.WriteLine();

            string title = sumMode ? "Сума оцінної вартості, грн" : "Кількість експонатів";
            Console.WriteLine($"{title} за розділами й періодами створення");
            PrintPivot(BuildGrid(sumMode), sumMode);
        }

        static void IncreaseValue(int value)
        {
            value = value + 100;
            Console.WriteLine($"  усередині методу: value = {value}");
        }

        static void IncreaseValueRef(ref int value)
        {
            value = value + 100;
            Console.WriteLine($"  усередині методу: value = {value}");
        }

        static void IncreaseElement(int[] prices)
        {
            prices[0] = prices[0] + 100;
            Console.WriteLine($"  усередині методу: prices[0] = {prices[0]}");
        }

        static void ReplaceArray(int[] prices)
        {
            prices = new int[] { 1, 2, 3 };
            Console.WriteLine($"  усередині методу: prices[0] = {prices[0]}");
        }

        static void ShowPassingDemo()
        {
            int price = 50;
            int[] prices = { 50, 70, 90 };

            Console.WriteLine($"До: price = {price}, prices[0] = {prices[0]}");
            Console.WriteLine();

            Console.WriteLine("1. IncreaseValue(price) — значиме без ref:");
            IncreaseValue(price);
            Console.WriteLine($"  у Main: price = {price}");

            Console.WriteLine("2. IncreaseElement(prices) — елемент масиву:");
            IncreaseElement(prices);
            Console.WriteLine($"  у Main: prices[0] = {prices[0]}");

            Console.WriteLine("3. ReplaceArray(prices) — підміна масиву цілком:");
            ReplaceArray(prices);
            Console.WriteLine($"  у Main: prices[0] = {prices[0]}, довжина {prices.Length}");

            Console.WriteLine("4. IncreaseValueRef(ref price) — значиме з ref:");
            IncreaseValueRef(ref price);
            Console.WriteLine($"  у Main: price = {price}");
        }

    }
}