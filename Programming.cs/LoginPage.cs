using System;
using System.Numerics;

namespace LoginPage
{
    class LoginPage
    {
        static void Main(string [] args)
        {
            Console.WriteLine("Please enter your username:");
            string username = Console.ReadLine();

            Console.Clear();
            Console.WriteLine("Please enter your password:");
            string password = Console.ReadLine();

            if (username == "Ragnarok" && password == "Gamer123")
            {
                Console.Clear();
                Console.WriteLine("Home Page");
                Console.WriteLine("\n 1.New Game");
                Console.WriteLine("\n 2.Saved Game");
                Console.WriteLine("\n 3.Settings");
                Console.WriteLine("\n 4.Exit Game");
                
            }

            else if (username == "ServerHost" && password == "Host123")
            {
                Console.Clear();
                Console.WriteLine("Home Page");
                Console.WriteLine("\n 2.Server Lobby");
                Console.WriteLine("\n 3.Server Players");
                Console.WriteLine("\n 4.Settings");
                
            }

            else
            {
                Console.WriteLine("Incorrect details entered! Game will now close.");
            }

    
        }
    }
}