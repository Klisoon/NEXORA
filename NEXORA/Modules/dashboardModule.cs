using NEXORA.Data.Lib.ServerCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace NEXORA.Modules
{
    internal class dashboardModule
    {
        public static void MainDashboard()
        {
            Console.Clear();


            string tryPath = NoxoraLib.getOptionKeyValue("home_path", "");
            if (tryPath == "inv")
            {
                Console.WriteLine("Failed to find servers main folder.\n1. Set new main server folder\n2. Continue with select folder for dashboard");
            }

            int input = NoxoraLib.getNumberFromInput(1, 2, true);

            if (input == 1)
            {
                Console.Write("Select path to home folder: ");

                while (true)
                {
                    string path = Console.ReadLine();

                    if (!Path.Exists(path))
                    {
                        Console.WriteLine("Invalid path. Try again.");
                        continue;
                    }
                    Console.WriteLine("Setting new folder path...");
                    NoxoraLib.createOptionKey("home_path", path, "");
                    break;
                }
            }
        }
    }
}
