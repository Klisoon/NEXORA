using NEXORA.Data.Services;
using NEXORA.Modules;

bool TEST_MODE = false;

if (TEST_MODE)
{
    test.MainTest();
    return;
}

bool alrChkd = false;

if (!alrChkd)
{
    //check services avalible
    static string getPath(string path1, string path2, string path3)
    {
        string resultPath = Path.Combine(path1, path2, path3);
        return resultPath;
    }

    List<string> services = new List<string>
{
    "CreateServer",
    "LoadFiles",
    "ParseJSON"
};

    foreach (string service in services)
    {
        string path = getPath("Data", "Services", service + ".cs");
        Console.Write($"\nChecking service {service} ... ");


        if (File.Exists(path))
        {
            Console.WriteLine("Done");
            Console.Write($"Testing service {service} ... ");

            string serviceTestName = "NEXORA.Data.Services." + service;
            Type? serviceType = Type.GetType(serviceTestName);

            if (serviceType == null)
            {
                Console.WriteLine($"Service class {service} not found.");
                return;
            }

            object? serviceTest = Activator.CreateInstance(serviceType);
            var testMethod = serviceType.GetMethod("test");

            if (testMethod == null)
            {
                Console.WriteLine($"Test method not found. Service {service} empty or not respond. Try to restart or reinstall the program and try again.");
                return;
            }

            object? result = testMethod.Invoke(serviceTest, null);

            if (result is true)
            {
                Console.WriteLine("Done");
            }
            else
            {
                Console.WriteLine($"Service {service} do not respond. Try to restart the program and try again.");
                return;
            }
        }
        else
        {
            Console.WriteLine("Error");
            Console.WriteLine($"Fatal error: {service} is missing. Reinstall the program and try again.");
            return;
        }

    }

    //ending checking cycle and clear console
    Console.WriteLine("\nPress any key...");
    Console.ReadKey();
    Console.Clear();

    alrChkd = true;
}

//load and display logo
static void displayLogo()
{
    string logoPath = Path.Combine("Data", "logo.txt");
    string logo = File.ReadAllText(logoPath);
    Console.WriteLine(logo + "\n" + "\n");
}
displayLogo();

//starting option loop
int currentOption = 0;
int maxOptions = 4;

Console.WriteLine("Choose option\n(Use arrows and enter to choose)");
while (true)
{
    switch (currentOption)
    {
        case 0:
            Console.SetCursorPosition(0, 12);
            displayMenu("Dashboard");
            break;
        case 1:
            Console.SetCursorPosition(0, 12);
            displayMenu("Create");
            break;
        case 2:
            Console.SetCursorPosition(0, 12);
            displayMenu("Edit");
            break;
        case 3:
            Console.SetCursorPosition(0, 12);
            displayMenu("Plugins");
            break;
        case 4:
            Console.SetCursorPosition(0, 12);
            displayMenu("Exit");
            break;
        default:
            currentOption = 0;
            break;
    }

    var optionChooseKey = Console.ReadKey(true);

    if (optionChooseKey.Key == ConsoleKey.UpArrow)
    {
        if (currentOption == 0)
        {
            currentOption = maxOptions;
        }
        else
        {
            currentOption--;
        }
    }
    else if (optionChooseKey.Key == ConsoleKey.DownArrow)
    {
        if (currentOption == maxOptions)
        {
            currentOption = 0;
        }
        else
        {
            currentOption++;
        }
    }
    else if (optionChooseKey.Key == ConsoleKey.Enter)
    {
        break;
    }
    else
    {
        continue;
    }
}

switch (currentOption)
{
    case 0:
        Console.Clear();
        displayLogo();
        Console.WriteLine("Heading to dashboard...");

        dashboardModule.MainDashboard();

        break;
};

static void displayMenu(string menuOption)
{
    string[] options =
    {
        "Dashboard",
        "Create",
        "Edit",
        "Plugins",
        "Exit"
    };
    string[] descriptions =
    {
        "Monitor and manage existing servers.",
        "Create a new server.",
        "Modify an existing server.",
        "Open plugin manager.",
        "Close or hide the program."
    };

    int optionIndex = -1;
    for (int i = 0; i < options.Length; i++)
    {
        if (options[i] == menuOption)
        {
            Console.WriteLine(">>" + options[i]);
            optionIndex = i;
        }
        else
        {
            Console.WriteLine("  " + options[i]);
        }
    }

    if (optionIndex == -1)
    {
        Console.WriteLine("Unable to display menu: Invalid menu parameters.");
        return;
    }

    Console.WriteLine(new string('-', 50));
    Console.Write(descriptions[optionIndex]);
    Console.WriteLine(new string(' ', Console.WindowWidth - descriptions[optionIndex].Length));
}