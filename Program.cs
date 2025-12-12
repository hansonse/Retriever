using Spectre.Console;
using System;
using System.IO;
using System.Linq;

namespace Retriever
{
    class Program
    {
        static void Main()
        {
            AccountManager accountManager = new AccountManager();
            accountManager.LoadUsers();

            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("Welcome to Retriever, where lost can be found!\n");
                Console.WriteLine("Would you like to:");
                Console.WriteLine("[1] Log in");
                Console.WriteLine("[2] Sign in (Create an account)");
                Console.WriteLine("[3] Exit");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                if (choice == 1) accountManager.LogIn();
                else if (choice == 2) accountManager.SignIn();
                else if (choice == 3) Console.WriteLine("Exiting program...");
                else Console.WriteLine("Invalid choice.");

                if (choice != 3)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            } while (choice != 3);

            accountManager.SaveUsers();
        }
    }

    class AccountManager
    {
        private string filePath = "users.txt";
        private User[] users = new User[200];
        private int userCount = 0;
        private string permanentAdminName = "";

        public void LoadUsers()
        {
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                string uname = parts[0];
                string pass = parts[1];
                string role = parts[2];
                string adminName = parts.Length > 3 ? parts[3] : "";

                if (role == "admin")
                {
                    users[userCount++] = new Admin(uname, pass, adminName);
                    permanentAdminName = adminName;
                }
                else
                {
                    users[userCount++] = new User(uname, pass);
                }
            }
        }

        public void SaveUsers()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                for (int i = 0; i < userCount; i++)
                {
                    if (users[i] is Admin admin)
                        sw.WriteLine($"{users[i].GetName()}|{users[i].GetPassword()}|admin|{admin.GetAdminName()}");
                    else
                        sw.WriteLine($"{users[i].GetName()}|{users[i].GetPassword()}|user|");
                }
            }
        }

        public void SignIn()
        {
            Console.Clear();
            Console.WriteLine("Sign in menu:");

            string uname;
            while (true)
            {
                Console.Write("Enter username: ");
                uname = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(uname))
                {
                    Console.WriteLine("Username cannot be empty.");
                    continue;
                }

                bool exists = false;
                for (int i = 0; i < userCount; i++)
                {
                    if (users[i].GetName() == uname)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    Console.WriteLine("Username already exists! Try another one.");
                    continue;
                }

                break;
            }

            string pass;
            while (true)
            {
                Console.Write("Enter password: ");
                pass = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(pass))
                {
                    Console.WriteLine("Password cannot be empty.");
                    continue;
                }

                break;
            }

            if (uname.StartsWith("1006"))
            {
                string adminName;
                while (true)
                {
                    Console.WriteLine("Admin registration:");
                    Console.Write("Enter admin username (for permanent use in the program): ");
                    adminName = Console.ReadLine()?.Trim() ?? "";

                    if (string.IsNullOrWhiteSpace(adminName))
                    {
                        Console.WriteLine("Admin username cannot be empty.");
                        continue;
                    }

                    break;
                }

                permanentAdminName = adminName;
                users[userCount++] = new Admin(uname, pass, adminName);
                Console.WriteLine("Admin account created successfully!");
            }
            else
            {
                users[userCount++] = new User(uname, pass);
                Console.WriteLine("Account created successfully!");
            }

            SaveUsers();
        }


        public void LogIn()
        {
            Console.Clear();
            Console.WriteLine("Log in Menu:");

            string uname;
            while (true)
            {
                Console.Write("Enter username: ");
                uname = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(uname))
                {
                    Console.WriteLine("Username cannot be empty.");
                    continue;
                }

                break;
            }

            string pass;
            while (true)
            {
                Console.Write("Enter password: ");
                pass = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(pass))
                {
                    Console.WriteLine("Password cannot be empty.");
                    continue;
                }

                break;
            }

            User loggedInUser = null;
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].Validate(uname, pass))
                {
                    loggedInUser = users[i];
                    break;
                }
            }

            if (loggedInUser != null)
            {
                Console.WriteLine("Login successful!");
                if (loggedInUser is Admin admin)
                {
                    Console.WriteLine($"Welcome Admin: {admin.GetAdminName()}");

                    admin.ShowAdminMenu();
                }
                else
                {
                    Console.WriteLine($"Welcome User: {loggedInUser.GetName()}");
                    loggedInUser.ShowMenu();
                }
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
            }
        }

    }

    class User
    {
        protected string username;
        protected string password;
        protected ItemManager itemManager = new ItemManager();

        public User(string uname, string pass)
        {
            username = uname;
            password = pass;
        }

        public string GetName() => username;
        public string GetPassword() => password;

        public bool Validate(string uname, string pass)
        {
            return uname == username && pass == password;
        }

        public virtual void ShowMenu()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine($"Hi {username}, this is Retriever. What would you like to do?\n");
                Console.WriteLine("[1] Report lost item");
                Console.WriteLine("[2] Report found item");
                Console.WriteLine("[3] Search items");
                Console.WriteLine("[4] Requests for Item (claim item | view requests)");
                Console.WriteLine("[5] View all lost and found items");
                Console.WriteLine("[6] Exit");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

                switch (choice)
                {
                    case 1: itemManager.ReportLostItem(username); break;
                    case 2: itemManager.ReportFoundItem(username); break;
                    case 3: itemManager.SearchItems(); break;
                    case 4: itemManager.HandleRequests(username); break;
                    case 5: itemManager.ViewAllItems(false); break;
                    case 6: Console.WriteLine("Exiting user menu..."); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }

                if (choice != 6)
                {
                    Console.WriteLine("\nPress Enter to return to the user menu…");
                    Console.ReadLine();
                }

            } while (choice != 6);
        }
    }

    class Admin : User
    {
        private string adminName;

        public Admin(string uname, string pass, string name) : base(uname, pass)
        {
            adminName = name;
        }

        public string GetAdminName() => adminName;

        public void ShowAdminMenu()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine($"Hi {adminName}, this is Retriever Admin. What would you like to do?\n");
                Console.WriteLine("[1] Manage lost and found items");
                Console.WriteLine("[2] Item search");
                Console.WriteLine("[3] View all lost and found items");
                Console.WriteLine("[4] View archived items");
                Console.WriteLine("[5] Manage claim request");
                Console.WriteLine("[6] Exit");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

                switch (choice)
                {
                    case 1: itemManager.ManageItemsMenu(adminName); break;
                    case 2: itemManager.SearchItems(); break;
                    case 3: itemManager.ViewAllItems(true); break;
                    case 4: itemManager.ViewArchivedItems(); break;
                    case 5: itemManager.ManageClaimRequests(); break;
                    case 6: Console.WriteLine("Exiting admin menu..."); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }

                if (choice != 6)
                {
                    Console.WriteLine("\nPress Enter to return to the admin menu…");
                    Console.ReadLine();
                }

            } while (choice != 6);
        }
    }

    class Item
    {
        public string ID;
        public string Name;
        public string Description;
        public string remarks;
        public string Location;
        public string Date;
        public string Status;

        public Item(string id, string name, string desc, string remarks, string loc, string date, string status)
        {
            ID = id;
            Name = name;
            Description = desc;
            remarks = remarks;
            Location = loc;
            Date = date;
            Status = status;

        }
    }


    class ItemManager
    {


        private int GetNextItemNumber(string filePath, string prefix)
        {
            int maxId = 0;
            if (File.Exists(filePath))
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts[0].StartsWith(prefix) && int.TryParse(parts[0].Substring(1), out int num))
                    {
                        if (num > maxId) maxId = num;
                    }
                }
            }

            if (File.Exists("archived_items.txt"))
            {
                foreach (string line in File.ReadAllLines("archived_items.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts[0].StartsWith(prefix) && int.TryParse(parts[0].Substring(1), out int num))
                        if (num > maxId) maxId = num;
                }
            }
            return maxId + 1;
        }

        public void ReportLostItem(string username, string reporter = null)
        {
            Console.Clear();
            Console.WriteLine("You are reporting a lost item:\n");

            string name;
            do
            {
                Console.Write("Item Name: ");
                name = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(name)) Console.WriteLine("Item name cannot be empty.");
            } while (string.IsNullOrWhiteSpace(name));

            string desc;
            do
            {
                Console.Write("Item Description: ");
                desc = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(desc)) Console.WriteLine("Description cannot be empty.");
            } while (string.IsNullOrWhiteSpace(desc));

            string location;
            do
            {
                Console.Write("Possible location: ");
                location = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(location)) Console.WriteLine("Location cannot be empty.");
            } while (string.IsNullOrWhiteSpace(location));

            string date;
            do
            {
                Console.Write("Date lost (MM/DD/YYYY): ");
                date = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(date))
                {
                    Console.WriteLine("Date cannot be empty.");
                }
                else
                {
                    if (!DateTime.TryParse(date, out _))
                    {
                        Console.WriteLine("Invalid date format. Use MM/DD/YYYY.");
                        date = "";
                    }
                }
            } while (string.IsNullOrWhiteSpace(date));

            string filePath = "lost_items.txt";
            int nextNumber = GetNextItemNumber(filePath, "L");
            string id = "L" + nextNumber.ToString("D4");

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    string reportedBy = !string.IsNullOrEmpty(reporter) ? reporter : username;
                    sw.WriteLine($"{id}|{name}|{desc}|{location}|{date}|{reportedBy}");
                }

                Console.WriteLine("\nLost item reported successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }

            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }



        public void ReportFoundItem(string username, string reporter = null)
        {
            Console.Clear();
            Console.WriteLine("You are reporting a found item:\n");

            string name;
            do
            {
                Console.Write("Item Name: ");
                name = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(name))
                    Console.WriteLine("Item name cannot be empty.");
            } while (string.IsNullOrWhiteSpace(name));

            string desc;
            do
            {
                Console.Write("Item Description: ");
                desc = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(desc))
                    Console.WriteLine("Description cannot be empty.");
            } while (string.IsNullOrWhiteSpace(desc));

            string location;
            do
            {
                Console.Write("Location found: ");
                location = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(location))
                    Console.WriteLine("Location cannot be empty.");
            } while (string.IsNullOrWhiteSpace(location));

            string date;
            do
            {
                Console.Write("Date found (MM/DD/YYYY): ");
                date = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(date))
                {
                    Console.WriteLine("Date cannot be empty.");
                }
                else
                {
                    if (!DateTime.TryParse(date, out _))
                    {
                        Console.WriteLine("Invalid date format. Use MM/DD/YYYY.");
                        date = "";
                    }
                }
            } while (string.IsNullOrWhiteSpace(date));

            string filePath = "found_items.txt";
            int nextNumber = GetNextItemNumber(filePath, "F");
            string id = "F" + nextNumber.ToString("D4");

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    string reportedBy = !string.IsNullOrEmpty(reporter) ? reporter : username;
                    sw.WriteLine($"{id}|{name}|{desc}|{location}|{date}|{reportedBy}");
                }
                Console.WriteLine("\nFound item reported successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }

            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }


        public void AddNewItem(string adminName)
        {
            Console.Clear();
            Console.WriteLine("You are adding a new record to the Lost and Found list:");
            Console.WriteLine("[1] Lost item");
            Console.WriteLine("[2] Found item");
            Console.WriteLine("[3] Return to admin menu");
            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice)) return;

            switch (choice)
            {
                case 1:
                    ReportLostItem(adminName, adminName);
                    break;
                case 2:
                    ReportFoundItem(adminName, adminName);
                    break;
                default:
                    return;
            }
        }




        public void SearchItems()
        {
            Console.Clear();
            Console.Write("Enter keywords (Item Name, Location, Date, Reporter): ");
            string keyword = Console.ReadLine().ToLower();

            Table lostTable = new Table();
            lostTable.AddColumn("Item #");
            lostTable.AddColumn("Item Name");
            lostTable.AddColumn("Location");
            lostTable.AddColumn("Date");
            lostTable.AddColumn("Reported By");

            Table foundTable = new Table();
            foundTable.AddColumn("Item #");
            foundTable.AddColumn("Item Name");
            foundTable.AddColumn("Location");
            foundTable.AddColumn("Date");
            foundTable.AddColumn("Reported By");

            AddMatchingItems("lost_items.txt", keyword, lostTable, true);
            AddMatchingItems("found_items.txt", keyword, foundTable, true);

            Console.WriteLine("Lost Items:");
            if (lostTable.Rows.Count > 0) AnsiConsole.Write(lostTable);
            else Console.WriteLine("No matching lost items found.");

            Console.WriteLine("\nFound Items:");
            if (foundTable.Rows.Count > 0) AnsiConsole.Write(foundTable);
            else Console.WriteLine("No matching found items found.");

            Console.WriteLine("\nPress Enter to continue…");
            Console.ReadLine();
        }

        public void HandleRequests(string username)
        {
            int subChoice;
            do
            {
                Console.Clear();
                Console.WriteLine("[1] Request to claim item");
                Console.WriteLine("[2] View pending requests");
                Console.WriteLine("[3] Return to user menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out subChoice))
                    subChoice = -1;

                switch (subChoice)
                {
                    case 1: RequestClaimItem(username); break;
                    case 2: ViewPendingRequests(username); break;
                    case 3: break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.WriteLine("Press Enter to continue…");
                        Console.ReadLine();
                        break;
                }

            } while (subChoice != 3);
        }

        public void ViewAllItems(bool isAdmin = false)
        {
            Console.Clear();

            var lostTable = new Table();
            lostTable.Title = new TableTitle("Lost Items");

            if (isAdmin)
            {
                lostTable.AddColumn("Item ID");
                lostTable.AddColumn("Item Name");
                lostTable.AddColumn("Description");
                lostTable.AddColumn("Location");
                lostTable.AddColumn("Date");
                lostTable.AddColumn("Reported By");
            }
            else
            {
                lostTable.AddColumn("Item ID");
                lostTable.AddColumn("Item Name");
                lostTable.AddColumn("Location");
                lostTable.AddColumn("Date");
            }

            if (File.Exists("lost_items.txt"))
            {
                foreach (string line in File.ReadAllLines("lost_items.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 6) continue;

                    if (isAdmin)
                        lostTable.AddRow(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]);
                    else
                        lostTable.AddRow(parts[0], parts[1], parts[3], parts[4]);
                }
            }

            if (lostTable.Rows.Count > 0)
                AnsiConsole.Write(lostTable);
            else
                Console.WriteLine("No lost items found.");

            var foundTable = new Table();
            foundTable.Title = new TableTitle("Found Items");

            if (isAdmin)
            {
                foundTable.AddColumn("Item ID");
                foundTable.AddColumn("Item Name");
                foundTable.AddColumn("Description");
                foundTable.AddColumn("Location");
                foundTable.AddColumn("Date");
                foundTable.AddColumn("Reported By");
            }
            else
            {
                foundTable.AddColumn("Item ID");
                foundTable.AddColumn("Item Name");
                foundTable.AddColumn("Location");
                foundTable.AddColumn("Date");
            }

            if (File.Exists("found_items.txt"))
            {
                foreach (string line in File.ReadAllLines("found_items.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 6) continue; 

                    if (isAdmin)
                        foundTable.AddRow(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]);
                    else
                        foundTable.AddRow(parts[0], parts[1], parts[3], parts[4]);
                }
            }

            if (foundTable.Rows.Count > 0)
                AnsiConsole.Write(foundTable);
            else
                Console.WriteLine("No found items found.");

            Console.WriteLine("\nPress Enter to return...");
            Console.ReadLine();
        }



        public void ManageItemsMenu(string adminName)
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("Manage Lost and Found Items:");
                Console.WriteLine("[1] Add new item");
                Console.WriteLine("[2] Delete item");
                Console.WriteLine("[3] Edit item details");
                Console.WriteLine("[4] Archive item");
                Console.WriteLine("[5] Back to admin menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddNewItem(adminName); break;
                    case 2: DeleteItem(adminName); break;
                    case 3: EditItem(); break;
                    case 4: ArchiveItem(adminName); break;
                    case 5: return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.WriteLine("Press Enter to continue…");
                        Console.ReadLine();
                        break;
                }

            } while (choice != 5);
        }

        public void ViewArchivedItems()
        {
            Console.Clear();
            string file = "archived_items.txt";
            if (!File.Exists(file))
            {
                Console.WriteLine("No archived items.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                return;
            }

            var table = new Table();
            table.AddColumn("Item ID");
            table.AddColumn("Name");
            table.AddColumn("Desc");
            table.AddColumn("Location");
            table.AddColumn("Date");
            table.AddColumn("Action");
            table.AddColumn("Reason");
            table.AddColumn("Archived By");

            foreach (string line in File.ReadAllLines(file))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');


                if (parts.Length < 8) Array.Resize(ref parts, 8);
                for (int i = 0; i < parts.Length; i++)
                {
                    if (string.IsNullOrEmpty(parts[i])) parts[i] = "-";
                }

                table.AddRow(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7]);
            }

            AnsiConsole.Write(table);
            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }


        public void ManageClaimRequests()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("Managing claim requests:");
                Console.WriteLine("[1] View request list");
                Console.WriteLine("[2] Update request (approve/reject)");
                Console.WriteLine("[3] Return to admin menu");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

                switch (choice)
                {
                    case 1: ViewRequestList(); break;
                    case 2: UpdateRequest(); break;
                    case 3: return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.WriteLine("Press Enter to continue…");
                        Console.ReadLine();
                        break;
                }

            } while (choice != 3);
        }

        private void AddMatchingItems(string file, string keyword, Table table, bool includeReporter = false)
        {
            if (!File.Exists(file)) return;

            foreach (string line in File.ReadAllLines(file))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length < 5) continue;

                string reporter = parts.Length > 5 ? parts[5] : "-";
                if (parts[1].ToLower().Contains(keyword) || parts[3].ToLower().Contains(keyword) || parts[4].ToLower().Contains(keyword) || reporter.ToLower().Contains(keyword))
                {
                    if (includeReporter)
                        table.AddRow(parts[0], parts[1], parts[3], parts[4], reporter);
                    else
                        table.AddRow(parts[0], parts[1], parts[3], parts[4]);
                }
            }
        }

        private void RequestClaimItem(string username)
        {
            Console.Clear();
            Console.WriteLine("To request to claim an item, please answer the following:\n");

            Console.Write("Item number: ");
            string id = Console.ReadLine();

            Console.Write("Item name: ");
            string name = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            string requestFile = "requests.txt";

            int reqId = 1;
            if (File.Exists(requestFile))
            {
                using (StreamReader sr = new StreamReader(requestFile))
                {
                    int count = 0;
                    while (sr.ReadLine() != null)
                        count++;

                    reqId = count + 1;
                }
            }

            try
            {
                using (StreamWriter sw = new StreamWriter(requestFile, true))
                {
                    sw.WriteLine($"{reqId}|{username}|{id}|{name}|{desc}|pending|");
                }

                Console.WriteLine("\nYour request has been sent! Please wait for verification.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing request file: {ex.Message}");
            }

            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }


        private void ViewPendingRequests(string username)
        {
            Console.Clear();
            string requestFile = "requests.txt";
            if (!File.Exists(requestFile))
            {
                Console.WriteLine("No pending requests.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                return;
            }

            bool hasRequests = false;
            foreach (string line in File.ReadAllLines(requestFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length < 6 || parts[1] != username) continue;

                hasRequests = true;
                Console.WriteLine($"Request #: {parts[0]}");
                Console.WriteLine($"Item ID: {parts[2]}"); 
                Console.WriteLine($"Item Name: {parts[3]}");
                Console.WriteLine($"Description: {parts[4]}"); 
                Console.WriteLine($"Status: {parts[5]}");
                Console.WriteLine("----------------------");
            }

            if (!hasRequests) Console.WriteLine("You have no requests yet.");
            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }


        private void DeleteItem(string adminUsername)
        {
            ArchiveOrDelete("delete", adminUsername);
        }

        private void EditItem()
        {
            Console.Clear();
            Console.WriteLine("You are editing an existing record.");
            Console.WriteLine("[1] Lost items");
            Console.WriteLine("[2] Found items");
            Console.Write("Enter choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice)) return;

            string file = choice == 1 ? "lost_items.txt" : choice == 2 ? "found_items.txt" : "";
            if (string.IsNullOrEmpty(file)) return;

            Console.Write("Enter Item number: ");
            string itemId = Console.ReadLine();

            string[] lines = File.ReadAllLines(file);
            bool found = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts[0] != itemId) continue;

                found = true;
                Console.WriteLine("Enter which detail to edit (1 - name | 2 - description | 3 - location | 4 - date): ");
                if (!int.TryParse(Console.ReadLine(), out int detail)) return;
                Console.Write("Enter new value: ");
                string newValue = Console.ReadLine();

                switch (detail)
                {
                    case 1: parts[1] = newValue; break;
                    case 2: parts[2] = newValue; break;
                    case 3: parts[3] = newValue; break;
                    case 4: parts[4] = newValue; break;
                    default: return;
                }

                lines[i] = string.Join('|', parts);
                File.WriteAllLines(file, lines);
                Console.WriteLine("Item detail edited successfully!");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                break;
            }

            if (!found)
            {
                Console.WriteLine("Item not found.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
            }
        }

        private void ArchiveItem(string adminName)
        {
            ArchiveOrDelete("archive", adminName);
        }

        private void UpdateRequest()
        {
            Console.Clear();
            string requestFile = "requests.txt";
            if (!File.Exists(requestFile))
            {
                Console.WriteLine("No requests yet.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                return;
            }

            string[] lines = File.ReadAllLines(requestFile);
            Console.Write("Enter Request number: ");
            string reqNum = Console.ReadLine();

            bool found = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split('|');
                if (parts[0] != reqNum) continue;

                found = true;
                if (parts.Length < 7) Array.Resize(ref parts, 7);

                Console.Write("Status (approve/reject): ");
                string status = Console.ReadLine().ToLower();

                if (status == "approve")
                {
                    Console.Write("Enter item location: ");
                    string location = Console.ReadLine();

                    Console.Write("Remarks (any notes): ");
                    string remarks = Console.ReadLine();

                    if (parts.Length < 8) Array.Resize(ref parts, 8);

                    parts[5] = "approved";  
                    parts[6] = location;    
                    parts[7] = remarks;     
                }
                else if (status == "reject")
                {
                    Console.Write("Enter reason for rejection: "); string reason = Console.ReadLine();
                    parts[5] = "rejected"; parts[4] = reason;
                    Console.WriteLine("Item request is rejected.");
                }
                else { Console.WriteLine("Invalid status."); continue; }

                lines[i] = string.Join('|', parts);
                File.WriteAllLines(requestFile, lines);
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                break;
            }

            if (!found)
            {
                Console.WriteLine("Request not found.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
            }
        }

        private void ArchiveOrDelete(string action, string adminUsername)
        {
            Console.Clear();
            Console.WriteLine(action == "archive" ? "Archive item" : "Delete item");
            Console.WriteLine("[1] Lost items");
            Console.WriteLine("[2] Found items");
            Console.Write("Enter choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice)) return;

            string file = choice == 1 ? "lost_items.txt" : choice == 2 ? "found_items.txt" : "";
            if (string.IsNullOrEmpty(file)) return;

            Console.Write("Enter item ID: ");
            string itemId = Console.ReadLine();

            string[] lines;
            using (StreamReader sr = new StreamReader(file))
            {
                var list = new List<string>();
                string line;
                while ((line = sr.ReadLine()) != null)
                    list.Add(line);
                lines = list.ToArray();
            }

            bool found = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts[0] != itemId) continue;

                found = true;

                Console.Write("Enter reason for this action (optional): ");
                string reason = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(reason)) reason = action;

                string archivedLine = $"{parts[0]}|{parts[1]}|{parts[2]}|{parts[3]}|{parts[4]}|{action}|{reason}|{adminUsername}";

                using (StreamWriter sw = new StreamWriter("archived_items.txt", true))
                {
                    sw.WriteLine(archivedLine);
                }

                lines[i] = "";
                break;
            }

            using (StreamWriter sw = new StreamWriter(file, false))
            {
                foreach (var ln in lines)
                    if (!string.IsNullOrWhiteSpace(ln))
                        sw.WriteLine(ln);
            }

            Console.WriteLine(found ? $"Item {action}d successfully!" : "Item not found.");
            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }




        private void ViewRequestList()
        {
            Console.Clear();
            string requestFile = "requests.txt";

            if (!File.Exists(requestFile))
            {
                Console.WriteLine("No requests yet.");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                return;
            }

            Table table = new Table();
            table.AddColumn("Request #");
            table.AddColumn("Username");
            table.AddColumn("Item ID");
            table.AddColumn("Item Name");
            table.AddColumn("Description");
            table.AddColumn("Status");
            table.AddColumn("Location");
            table.AddColumn("Remarks");

            try
            {
                using (StreamReader sr = new StreamReader(requestFile))
                {
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] parts = line.Split('|');

                        if (parts.Length < 8)
                            Array.Resize(ref parts, 8);

                        table.AddRow(
                            parts[0] ?? "",
                            parts[1] ?? "",
                            parts[2] ?? "",
                            parts[3] ?? "",
                            parts[4] ?? "",
                            parts[5] ?? "",
                            parts[6] ?? "",
                            parts[7] ?? ""
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading request file: {ex.Message}");
                Console.WriteLine("Press Enter to continue…");
                Console.ReadLine();
                return;
            }

            AnsiConsole.Write(table);
            Console.WriteLine("Press Enter to continue…");
            Console.ReadLine();
        }

    }


}
