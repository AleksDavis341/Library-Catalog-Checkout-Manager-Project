namespace LibraryManager.Enums
{
    public enum LibraryItemType
    {
        Book = 1,
        EBook,
        CD,
        DVD,
        NewspaperMagazine,
        VideoGame
    }
    public class Program
    {
        static string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        static string catalogFilePath = Path.Combine(documentsPath, "LibraryCatalog.txt");
        static string checkoutFilePath = Path.Combine(documentsPath, "LibraryCheckoutList.txt");
        static List<LibraryItem> catalog = new List<LibraryItem>();
        static List<LibraryItem> checkedOutItems = new List<LibraryItem>();
        static void Main()
        {
        LoadCatalog();
        bool mainMenuFlag = true;
        while (mainMenuFlag)
        {
            Console.Clear();
            int choice = MainMenu();

            switch (choice)
            {
                case 1:
                catalog.Add(AddLibraryItem());
                break;

                case 2:
                ViewCatalog();
                Pause();
                break;

                case 3:
                CheckoutItem();
                Pause();
                break;

                case 4:
                ReturnItem();
                Pause();
                break;

                case 5:
                PrintCheckoutReceipt();
                Pause();
                break;

                case 6:
                SaveCheckout();
                Pause();
                break;

                case 7:
                LoadCheckout();
                Pause();
                break;

                case 8:
                SaveCatalog();
                mainMenuFlag = false;
                break;
        
                default:
                    System.Console.WriteLine("Please select a valid option.");
                    Pause();
                    break;
            }
        }
        }
        static void Pause()
        {
            System.Console.WriteLine("Press enter to continue");
            System.Console.ReadLine();
        }
        static void WelcomeBanner()
        {
            System.Console.WriteLine("===============================");
            System.Console.WriteLine("|    Welcome to The Library!  |");
            System.Console.WriteLine("===============================");
        }
        static int MainMenu()
        {
            while (true)
            {
                WelcomeBanner();
                System.Console.WriteLine("1. Add an Item to Catalog");
                System.Console.WriteLine("2. View Catalog");
                System.Console.WriteLine("3. Checkout an Item");
                System.Console.WriteLine("4. View/Return Checked Out Items");
                System.Console.WriteLine("5. Print Checkout Receipt");
                System.Console.WriteLine("6. Save Checkout List");
                System.Console.WriteLine("7. Load Previous Checkout List");
                System.Console.WriteLine("8. Quit");
                System.Console.Write("Please Enter a Number from 1-8: ");

                string? mainMenuInput = System.Console.ReadLine();
                System.Console.WriteLine("");
                if (int.TryParse(mainMenuInput, out int inputAsInt) && inputAsInt >= 1 && inputAsInt <= 8)
                {
                    Console.Clear();
                    return inputAsInt;
                }
                else
                {
                    System.Console.WriteLine("Please select a valid option.");
                    Pause();
                    Console.Clear();
                }
            }
        }
        static LibraryItemType TypeSelection()
        {
            while (true)
            {
                System.Console.WriteLine("Select an Item Type from the Following Options: ");
                System.Console.WriteLine("1. Book ");
                System.Console.WriteLine("2. E-Book ");
                System.Console.WriteLine("3. CD ");
                System.Console.WriteLine("4. DVD");
                System.Console.WriteLine("5. Newspaper/Magazine");
                System.Console.WriteLine("6. Video Game");

                while (true)
                {
                    int validChoice;
                    System.Console.Write("Please Enter a Number from 1-6: ");
                    string? choice = System.Console.ReadLine()?.Trim();
                    if(int.TryParse(choice, out validChoice) && validChoice > 0 && validChoice <= 6 && Enum.IsDefined(typeof(LibraryItemType), validChoice))
                    {
                        return (LibraryItemType)validChoice;
                    }
                    else
                    {
                        System.Console.WriteLine("Please select a valid option.");
                        System.Console.WriteLine(""); 
                    }
                }
            }
        }
        static LibraryItem AddLibraryItem()
        {
            System.Console.WriteLine("========= Add an Item ==========");
            System.Console.Write("Please enter a name: ");
            string? title = System.Console.ReadLine()?.Trim();
            while (string.IsNullOrWhiteSpace(title))
            {
                System.Console.WriteLine("Name cannot be empty, please try again. ");
                title = System.Console.ReadLine()?.Trim();
            }

            if (title.Length > 1)
            {
                title = char.ToUpper(title[0]) + title.Substring(1).ToLower();
            }
            else
            {
                title = title.ToUpper();
            }
            
            LibraryItemType type = TypeSelection();
            ItemStatus status = new ItemStatus(type);

            int id = catalog.Count() + 1; 

            System.Console.WriteLine($"You have added \"{title}\" as type \"{type}\" ID #{id} to the Catalog");
            Pause();

            return new LibraryItem(id, title, type, status);
        }  
        static void ViewCatalog()
        {
            System.Console.WriteLine("===================================");
            System.Console.WriteLine("|             Library             |");
            System.Console.WriteLine("|             Catalog             |");
            System.Console.WriteLine("===================================");
            foreach (LibraryItem item in catalog)
            {
                if (item.Status.IsCheckedOut)
                {
                    System.Console.WriteLine($"|\"{item.Title}\" the {item.Type} ID #{item.ID} (Item Currently Checked Out)");
                }
                else
                {
                    System.Console.WriteLine($"|\"{item.Title}\" the {item.Type} ID #{item.ID}"); 
                }
            }
            System.Console.WriteLine("");
        }
        static void CheckoutItem()
        {
            int intIDChoice;
            System.Console.WriteLine("===================================");
            System.Console.WriteLine("|            Checked Out          |");
            System.Console.WriteLine("|               Items             |");
            System.Console.WriteLine("===================================");
            if (checkedOutItems.Count() <= 0)
            {
                System.Console.WriteLine("No items are currently checked out. ");
            }

            foreach (LibraryItem item in checkedOutItems)
            {
                System.Console.WriteLine($"|\"{item.Title}\" the {item.Type} ID #{item.ID}");
            }
            System.Console.WriteLine("");
            while (true)
            {
                System.Console.Write("Would you like to checkout an item from the Library? (Type \"yes\" to checkout or hit \"Enter\" to return to menu): ");
                string? CheckoutChoice = System.Console.ReadLine()?.Trim();
                System.Console.WriteLine("");

                if ("yes".Equals(CheckoutChoice, StringComparison.OrdinalIgnoreCase))
                {
                    while (true)
                    {
                        System.Console.Write("Please enter the Item ID or hit \"Enter\" to return to menu (type \"Catalog\" to lookup an ID): ");
                        string? IDChoice = System.Console.ReadLine()?.Trim();

                        if ("Catalog".Equals(IDChoice, StringComparison.OrdinalIgnoreCase))
                        {
                            ViewCatalog();
                            continue;
                            
                        }
                        else if (int.TryParse(IDChoice, out intIDChoice) == true)
                        {
                            bool itemFoundFlag = false;
                            foreach (LibraryItem item in catalog)
                            {
                                if (intIDChoice == item.ID && item.Status.IsCheckedOut is false)
                                {
                                    itemFoundFlag = true;
                                    checkedOutItems.Add(item);
                                    item.Status.Checkout();
                                    System.Console.WriteLine($"You have checked out \"{item.Title}\" the \"{item.Type}\" ID #{item.ID} ");
                                    break;
                                }
                                else if (intIDChoice == item.ID && item.Status.IsCheckedOut == true)
                                {
                                    itemFoundFlag = true;
                                    System.Console.WriteLine("Item is currently unavaliable, sorry!");
                                    break;
                                }
                            }
                            if (itemFoundFlag == false)
                            {
                                System.Console.WriteLine("Invalid ID entered");            
                            }
                            continue;
                        }
                        else if ("".Equals(IDChoice, StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }
                        else
                        {
                            System.Console.WriteLine("Please select a valid option");
                        }
                    }
                }
                else if ("".Equals(CheckoutChoice, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                else
                {
                    System.Console.WriteLine("Please select a valid option");
                }
            }
        }
        static void ReturnItem()
        {
            int intIDChoice;
            System.Console.WriteLine("===================================");
            System.Console.WriteLine("|            Checked Out          |");
            System.Console.WriteLine("|               Items             |");
            System.Console.WriteLine("===================================");
            if (checkedOutItems.Count() <= 0)
            {
                System.Console.WriteLine("Atleast 1 item must be checked out before attempting to return an item. ");
                Pause();
                return;
            }

            foreach (LibraryItem item in checkedOutItems)
            {
                System.Console.WriteLine($"|\"{item.Title}\" the {item.Type} ID #{item.ID}");
            }
            System.Console.WriteLine("");
            while (true)
            {
                System.Console.Write("Would you like to return an item to the Library? (Type \"yes\" to return an item or hit \"Enter\" to return to menu): ");
                string? CheckoutChoice = System.Console.ReadLine()?.Trim();
                System.Console.WriteLine("");

                if ("yes".Equals(CheckoutChoice, StringComparison.OrdinalIgnoreCase))
                {
                    while (true)
                    {
                        System.Console.Write("Please enter the Item ID or hit \"Enter\" to return to menu: ");
                        string? IDChoice = System.Console.ReadLine()?.Trim();

                        if (int.TryParse(IDChoice, out intIDChoice) == true)
                        {
                            bool itemFoundFlag = false;
                            foreach (LibraryItem item in catalog)
                            {
                                if (intIDChoice == item.ID && item.Status.IsCheckedOut)
                                {
                                    itemFoundFlag = true;
                                    checkedOutItems.Remove(item);
                                    item.Status.Return();
                                    System.Console.WriteLine($"You have returned \"{item.Title}\" the \"{item.Type}\" ID #{item.ID} ");
                                    break;
                                }
                                else if (intIDChoice == item.ID && item.Status.IsCheckedOut == false)
                                {
                                    itemFoundFlag = true;
                                    System.Console.WriteLine("This item is not checked out!");
                                    break;
                                }
                            }
                            if (itemFoundFlag == false)
                            {
                                System.Console.WriteLine("Invalid ID entered");            
                            }
                            continue;
                        }
                        else if ("".Equals(IDChoice, StringComparison.OrdinalIgnoreCase))
                        {
                            return;
                        }
                        else
                        {
                            System.Console.WriteLine("Please select a valid option");
                        }
                    }
                }
                else if ("".Equals(CheckoutChoice, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                else
                {
                    System.Console.WriteLine("Please select a valid option");
                }
            }
        }
        static void SaveCatalog()
        {
            List<string> catalogLines = new List<string>();
            foreach (LibraryItem item in catalog)
            {
                catalogLines.Add($"{item.ID}|{item.Title}|{item.Type}");
            }
            File.WriteAllLines(catalogFilePath, catalogLines);
        }
        static void LoadCatalog()
        {
            catalog.Clear();
            if (File.Exists(catalogFilePath))
            {
                foreach (string line in File.ReadAllLines(catalogFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] splitLine = line.Split("|");

                    if (splitLine.Length != 3)
                    {
                        continue;
                    }

                    if (!int.TryParse(splitLine[0], out int ID))
                    {
                        continue;
                    }

                    if (!Enum.TryParse(splitLine[2], true, out LibraryItemType Type))
                    {
                        continue;
                    }
                    
                    string Title = splitLine[1].Trim();
                    ItemStatus status = new ItemStatus(Type);
                    LibraryItem item = new LibraryItem(ID, Title, Type, status);
                    catalog.Add(item);
                }
            }
        }
        static void SaveCheckout()
        {
            List<string> checkoutLines = new List<string>();
            foreach (LibraryItem item in checkedOutItems)
            {
                checkoutLines.Add($"{item.ID}|{item.Title}|{item.Type}|{item.Status.CheckedOutOn.ToString("yyyy-MM-dd")}|{item.Status.DueOn.ToString("yyyy-MM-dd")}");
            }
            File.WriteAllLines(checkoutFilePath, checkoutLines);  
            System.Console.WriteLine("Checkout list saved!"); 
        }
        static void LoadCheckout()
        {
            checkedOutItems.Clear();
            if (File.Exists(checkoutFilePath))
            {
                foreach (string line in File.ReadAllLines(checkoutFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] splitLine = line.Split("|");

                    if (splitLine.Length != 5)
                    {
                        continue;
                    }

                    if (!int.TryParse(splitLine[0], out int ID))
                    {
                        continue;
                    }

                    if (!Enum.TryParse(splitLine[2], true, out LibraryItemType Type))
                    {
                        continue;
                    }

                    if (!DateTime.TryParse(splitLine[3], out DateTime checkedOutOn))
                    {
                        continue;
                    }

                    if (!DateTime.TryParse(splitLine[4], out DateTime dueOn))
                    {
                        continue;
                    }
                    foreach (LibraryItem item in catalog)
                    {
                        if (ID == item.ID)
                        {
                            item.Status.RestoreCheckoutItem(checkedOutOn, dueOn);
                            checkedOutItems.Add(item);
                        }
                    }
                    System.Console.WriteLine("Checkout item loaded");
                }
            }
        }
        static void PrintCheckoutReceipt()
        {
            System.Console.WriteLine("===============================================================================");
            System.Console.WriteLine("|                               Checkout Receipt                              |");
            System.Console.WriteLine("===============================================================================");
            System.Console.WriteLine($"|{"Title", -25}|{"Type", -17}|{"ID", -5}|{"Due Date", -15}|{"Days Late", -5}");
            System.Console.WriteLine("_______________________________________________________________________________");
            decimal total = 0;
            foreach (LibraryItem item in checkedOutItems)
            {
                total += item.Status.CalculateLateFee();
                System.Console.WriteLine($"|{item.Title, -25}|{item.Type, -17}|{item.ID, -5}|{item.Status.DueOn.ToString("yyyy-MM-dd"),-15}|{item.Status.GetDaysLate(), -5}");
            }
            System.Console.WriteLine("_______________________________________________________________________________");
            System.Console.WriteLine($"Estimated Late Fees: {total.ToString("C")}");
        }
    }
}



