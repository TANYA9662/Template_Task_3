using System.ComponentModel.Design;
using System.Net.Http.Headers;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    // TODO:
    // Lägg till minst 10 produkter i products-dictionaryn.
    // Välj egna koder, namn, priser och lagersaldon.
    {
        products.Add("KAF", new Product("KAF", "Kaffe", 15, 20));
        products.Add("TE", new Product("TE", "Te", 12, 15));
        products.Add("BULLE", new Product("BULLE", "Bulle", 18, 20));
        products.Add("MACKA", new Product("MACKA", "Macka", 35, 10));
        products.Add("SMÖR", new Product("SMÖR", "Smör", 25, 5));
        products.Add("OST", new Product("OST", "Ost", 30, 8));  
        products.Add("YOGHURT", new Product("YOGHURT", "Yoghurt", 20, 12));
        products.Add("JUICE", new Product("JUICE", "Juice", 22, 18));
        products.Add("VATTEN", new Product("VATTEN", "Vatten", 10, 30));
        products.Add("CHOKLAD", new Product("CHOKLAD", "Choklad", 28, 25)); 

    }
        

    static void PrintProducts()
    // TODO:
    // Loopa igenom dictionaryn products.
    // Skriv ut varje produkt.
    // Räkna även ut totalt lagervärde.
    // Lagervärde för en produkt:
    // product.Price * product.Stock

    {
        Console.WriteLine("=== Produkter ===");

        decimal total = 0;  
            foreach (var p in products.Values)
            {
                Console.WriteLine($"{p.Code}: {p.Name}, {p.Price} kr, saldo: {p.Stock}");
                total += p.Price * p.Stock;

            }
             Console.WriteLine($"Totalt lagervärde: {total} kr");   

        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        //Svar: Unik kod som nyckel gär att man hittar produkter effektivt.
      }
    

    static void FindProduct()
    // TODO:
    // Hämta produktens code
    // Gör koden till stora bokstäver med .ToUpper()
    // Slå upp produkten med TryGetValue
    // Om produkten finns, skriv ut den.
    // Om produkten saknas, skriv ett felmeddelande.
    {
        Console.Write("Ange produktkod: ");

        string code = (Console.ReadLine()?.ToUpper()) ?? "";

        if (products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine($"Produkten hittades: {product.Code} - {product.Name} - {product.Price} kr - {product.Stock} st");
        }
        else
        {
            Console.WriteLine($"Produkten med kod '{code}' hittades inte.");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        //Svar: products (code) kastar KeyNotFoundException om koden inte finns.
        //TryGetValue returnerar bara false, så prpggramet kraschar inte och man kan hantera felet.
    }

    static void AddProduct()
    // TODO:
    // Läs in produktkod.
    // Gör produktkoden till stora bokstäver med .ToUpper().
    // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
    // Läs in namn.
    // Läs in pris (använd InputHelpers.ReadDecimal).
    // Läs in lagersaldo (använd InputHelpers.ReadInt).
    // Skapa ett Product-objekt.
    // Lägg till produkten i products-dictionaryn.
    // Lägg till ett loggmeddelande i logMessages.
    {
        Console.Write("Ange produktkod: ");
        string code = Console.ReadLine()?.ToUpper() ?? "";

        if (string.IsNullOrWhiteSpace(code))
        {
            Console.WriteLine("Produktkoden får inte vara tom.");
            return;
        }

        if (products.ContainsKey(code))
        {
            Console.WriteLine($"Produkten med kod '{code}' finns redan.");
            return;
        } 
        Console.Write("Ange produktnamn: ");
        string name = Console.ReadLine() ?? "";

        decimal price = InputHelpers.ReadDecimal("Ange pris: ");
        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");  

        products  [code] = new Product(code, name, price, stock);   
        logMessages.Add($"Produkten {code} - {name} - {price} kr lades till i produktsortimentet."); 
        Console.WriteLine("Produkten har lagts till.");

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        //Svar: Nyckeln är produktkoden och värdet är Product-objektet.
    }

    static void ChangeStock()

    // TODO:
    // Läs in produktkod.
    // Slå upp produkten med TryGetValue.
    // Läs in nytt lagersaldo från användaren.
    // Validera
    // Ändra produktens Stock. Validera även i product
    // 
    // Logga ändringen.
    {
        Console.Write("Ange produktkod: ");  
        string code = Console.ReadLine()?.ToUpper() ?? "";

        if (products.TryGetValue(code, out Product? product))
        {
            int newStock = InputHelpers.ReadInt("Ange nytt lagersaldo: ");  
            if (newStock < 0)
            {
                Console.WriteLine("Lagersaldo kan inte vara negativt.");
                return;
            }   
            product.Stock =newStock;  
            logMessages.Add($"Lagersaldo för produkten {code} ändrades till {newStock}.");  
            Console.WriteLine($"Lagersaldo för produkten {code} ändrades till {newStock}.");
        }
        else
        {
            Console.WriteLine($"Produkten med kod '{code}' hittades inte.");
        }   

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    // TODO:
    // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
    // Samma fyra produkter och priser som i GetPriceBad ska finnas.
    // Använd TryGetValue för att slå upp priset.
    // Returnera priset om koden finns, annars -1.
    //
    // Jämför sedan de två metoderna — vad händer om du behöver lägga till
    // en femte produkt? Vilken metod är enklare att utöka?
    {
        Dictionary <string, decimal> priceLookup = new Dictionary<string, decimal>
        {
            { "KAF", 15 },
            { "TE", 12 },
            { "BUL", 18 },
            { "MCK", 35 }
    };
        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        //Svar: Lättare att utöka och underhålla, en ny product är bara en ny rad.

        if (priceLookup.TryGetValue(code, out decimal price))
    {
        return price;
    }
        return -1;

    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    // TODO:
    // Läs in kundens namn (använd InputHelpers.ReadString).
    // Skapa ett Customer-objekt med namnet.
    // Lägg kunden i customerQueue med Enqueue.
    // Skriv ut att kunden lagts till och vilken plats i kön de har.
    // Lägg till ett loggmeddelande i logMessages.
    {
        string name = InputHelpers.ReadString("Ange kundens namn: ");

        Customer customer = new Customer(name);
        customerQueue.Enqueue(customer);    
        
        Console.WriteLine($"Kunden {name} har lagts till i kön. Plats i kön: {customerQueue.Count}.");
        logMessages.Add($"Kunden {name} lades till i kön. Plats i kön: {customerQueue.Count}.");   

        // Fråga:
        // Vad betyder FIFO?
        //Svar: Fifo betyder First In, First Out.  Den som kommer först i kön, tjänas först.
    }

    static void ServeNextCustomer()
    // TODO:
    // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
    // Om den inte är tom:
    // Använd Dequeue för att ta bort och hämta den första kunden.
    // Skriv ut vilken kund som blev betjänad.
    // Lägg till ett loggmeddelande i logMessages.
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom. Ingen kund att betjäna.");
            return;
        }

        Customer nextCustomer = customerQueue.Dequeue();

        Console.WriteLine($"Kunden {nextCustomer.Name} har blivit betjänad.");
        logMessages.Add($"Kunden {nextCustomer.Name} har blivit betjänad och togs bort från kön.");


        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        //Svar: Queue är FIFO, så den som kom först i kön, tjänas först. Stack tar den sista först.
    }

    static void PrintCustomerQueue()
    // TODO:
    // Om customerQueue är tom, skriv att kön är tom.
    // Annars: loopa igenom customerQueue med en räknare.
    // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
    //
    // Exempel:
    // 1. Kalle (2026-05-26 10:01)
    // 2. Greta (2026-05-26 10:02)
    // 3. Stina (2026-05-26 10:03)
    //
    // Tips: foreach fungerar på Queue utan att ta bort elementen.
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        int position = 1;

        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer.Name} ({customer.AddedAt:yyyy-MM-dd HH:mm})");
            position++;
        }

        // Fråga:
        // Varför passar Queue bättre än List för en kundkö?
         
        //Svar: Queue har Enqueue och Dequeue metoder som är optimerade för FIFO-operationer.I List måste ta index 0 och flytta alla andra.
        }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        if (customerQueue.Count == 0)
            {
                Console.WriteLine("Kön är tom. Ingen kund att betjäna.");
                return;
            }

            Customer nextCustomer = customerQueue.Peek();

            Console.Write("Ange produktkod: ");
            string code = Console.ReadLine()?.ToUpper() ?? "";

            if (products.TryGetValue(code, out Product? product))
            {
                if (product.Stock > 0)
                {
                    product.Stock--;
                    Sale sale = new Sale(product.Code, product.Name, product.Price, nextCustomer.Name);
                    saleHistory.Push(sale);
                //Kunden står kvar i kön eftersom det kan vilja köpa fler saker.
                // Kunden tas bort med val 6 (Betjäna nästa kund) när de är klara.
                logMessages.Add($"Försäljning: {sale.ProductName} ({sale.ProductCode}) såldes till {sale.CustomerName} för {sale.Price} kr.");
                    Console.WriteLine($"Försäljning genomförd: {sale.ProductName} såldes till {sale.CustomerName} för {sale.Price} kr.");
                }
                else
                {
                    Console.WriteLine($"Produkten {product.Name} är slut i lager.");
                    
                }
               
            }
            else
            {
                Console.WriteLine($"Produkten med kod '{code}' hittades inte.");    
            }
            
            // Fråga:
            // Varför sparar vi försäljningar i en Stack?
            //Svar: Stack är LIFO, så den senaste försäljningen ångras först.
    }

    static void UndoLastSale()
    // TODO:
    // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
    // Om den inte är tom:
    // Använd Pop för att hämta och ta bort senaste försäljningen.
    // Slå upp produkten i products med försäljningens ProductCode.
    // Öka produktens Stock med 1.
    // Logga vad som ångrades i logMessages.
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Ingen försäljning att ångra.");
            return;
        }

        Sale lastSale = saleHistory.Pop();

        if (products.TryGetValue(lastSale.ProductCode, out Product? product))
        {
            product.Stock++;
        }

        Console.WriteLine($"Ångrade försäljning: {lastSale.ProductName} ({lastSale.ProductCode}) såldes till {lastSale.CustomerName} för {lastSale.Price} kr.");    
        logMessages.Add($"Ångrade försäljning: {lastSale.ProductName} ({lastSale.ProductCode}) såldes till {lastSale.CustomerName} för {lastSale.Price} kr.");  


        // Fråga:
        // Vad betyder LIFO?
        //Svar: betyder Last In, First Out. Det sista elementet som läggs till i stacken är det första som tas bort.
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.WriteLine("Skriv en text");
        string text = Console.ReadLine() ?? "";

        Stack<char> stack = new Stack<char>();

        foreach (char c in text)
        {
            stack.Push(c);
        }

        Console.WriteLine("Texten bakofram: ");

        while (stack.Count > 0)
        {
            Console.Write(stack.Pop());
        }

        Console.WriteLine();    
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        // TODO:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }
   
            foreach (string message in logMessages)
            {
                Console.WriteLine(message);
            }
        

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        //Svar: List växer dynamiskt och behåller ordningen på meddelandena.
    }

    static void ListLab()
    // TODO:
    // Lägg till minst 4 egna varor med en loop.
    // Skriv ut hela listan.
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>()
        {
            "Ägg", "Mjölk", "Bröd", "Smör", "Ost",
        };

        PrintListInfo(shoppingList, "Efter egna varor");

        string[] itemsToAdd = { "Bananer", "Äpplen", "Apelsiner", "Vindruvor" };

        foreach (string item in itemsToAdd)
        {
            shoppingList.Add(item);
        }

        Console.WriteLine("\nHella listan:");
        foreach (string item in shoppingList)
        {
            Console.WriteLine(" - " + item);
        }

        // Fråga 1:
        // Vad betyder Count?
        //Svar 1: Count representerar antalet element i listan.

        // Fråga 2:
        // Vad betyder Capacity?
        //Svar 2: Capacity representerar det totala antalet element som listan kan innehålla utan att behöva allokera nytt minne.

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        //Svar 3: Capacity ökar inte alltid med exakt 1 varje gång eftersom List dubblar oftast storleken för att slippa kopiera varje gång.

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
       //Svar 4: Nej, Capacity minskar inte automatiskt när element tas bort.
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        Console.WriteLine("Med for-loop:");
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        Console.WriteLine("Med foreach-loop:");
        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }   

        // Fråga 1:
        // När passar en array bättre än en List?
        //Svar 1: När antalet element är känd från början och inte behöver ändras.

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        //Svar 2: Programmet kraschar med en IndexOutOfRangeException eftersom arrayen endast har 5 element (index 0-4).

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        //Svar 3: Minet för hela arraayen reserveras från början och kan inte ändras senare.
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    //ToDo: Skriv koden för CountWords
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");  
        Console.WriteLine("Skriv en text:");
        string text = Console.ReadLine() ?? ""; 

        Dictionary<string, int> wordCounts = CountWords(text);  

        Console.WriteLine("Resultat:");
        foreach (var kvp in wordCounts)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }   

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        //Svar: Ordet är nyckeln och antalet är värde, så det lätt att öka räkningen.
    }

    static Dictionary<string, int> CountWords(string text)
        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';', ','}, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();
            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts[lowerWord] = 1;
            }
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        //Svar: Nyckeln är ordet och värdet är antalet gånger ordet förekommer.

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = Console.ReadLine() ?? "";

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }
        
    }

    static bool CheckParentheses(string text)


    {
        Console.WriteLine("Svar: Sist öppnade parentes är den som ska stängas först, altså LIFO (Last In, First Out).");
      
    // TODO:
    // Använd en Stack<char> och en Dictionary<char, char>.
    //
    // Tips Dictionary:
    // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
    // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
    //
    // Tips Stack:
    // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
    // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
    //

   
        {
            Stack<char> stack = new Stack<char>();

            Dictionary<char, char> matchingParentheses = new Dictionary<char, char>
            {
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };

            foreach (char c in text)
            {
                if (matchingParentheses.ContainsValue(c))
                {
                    stack.Push(c);
                }
                else if (matchingParentheses.ContainsKey(c))
                {
                    if (stack.Count == 0 || stack.Pop() != matchingParentheses[c])
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;

        }
    }


    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        //Svar 1: int är en value type. number2 får en egen kopia av värdet, så när number2 ändras ändras inte number1.

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        //Svar 2: ScoreValue är en struct (value type). score2 får en egen kopia.

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        //Svar 3: product1 och product2 pekar på samma objekt, så ändras båda när en av dem ändras.

        // Fråga 4:
        // Är Product en value type eller reference type?
        //Svar 4: Product är en reference type eftersom det är en class.

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        //Svar 5: Själva Product-objektet med dess data, t.e.x. Stock. Variablerna innehåller referenser till objektet.

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        //Svar 6: Att båda har en referens till samma objekt i minnet.En ändring via den ena syns även via den andra.

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        //Svar 7: Stacken i minnet hanterar metodanrop och lokala variabler automatiskt. Stack<T> är en samling som vi själva använder med Push och Pop, enligt LIFO-principen.
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(Console.ReadLine(), out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

         Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
         Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
         Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
         Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
         Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        //Svar 1: Villkoret som stoppar rekursionen.

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        //Svar 2: För att förhindra oändlig rekursion som kan leda till stack overflow.

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        //Svar 3: Varje anrop lägger en ny ram på stacken.

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        //Svar 4: Iteration, den skapar inte nya stack-ramar för varje anrop.
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    // TODO:
    // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
    // Om n == 1, returnera 2.
    // Annars returnera RecursiveEven(n - 1) + 2.
    //
    // Exempel:
    // RecursiveEven(1) = 2
    // RecursiveEven(2) = 4
    // RecursiveEven(3) = 6
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }
        if (n == 1)
        {
            return 2;
        }
        return RecursiveEven(n - 1) + 2;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        int result = 0;
        for (int i = 0; i < n; i++)
        {
            result += 2;
        }

        return result;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        if (n < 0)
        {
            throw new ArgumentException("n måste vara större än eller lika med 0.");
        }

        if (n == 0 || n == 1)
        {
            return 1;
        }

        return n * FactorialRecursive(n - 1);
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        if (n <= 1)
        {
            return n;
        }

        return n + SumRecursive(n - 1);
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }

        return sum;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
