using System;
using System.Collections.Generic;


List<Player> players = new List<Player>
{
    new Player { Id = 1, Name = "Alice", Score = 100 },
    new Player { Id = 2, Name = "Bob", Score = 150 },
    new Player { Id = 3, Name = "Charlie", Score = 120 }
};

int counter = 4; 

while (true)
{ 
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Add Player");
    Console.WriteLine("2. List Players");
    Console.WriteLine("3. Find by Name");
    Console.WriteLine("4. Exit");
    Console.Write("Επιλέξτε: ");

    string choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Δώστε Όνομα: ");
        string name = Console.ReadLine();

        Console.Write("Δώστε Σκορ: ");
        int score = int.Parse(Console.ReadLine());

        Player newPlayer = new Player();
        newPlayer.Id = counter;
        newPlayer.Name = name;
        newPlayer.Score = score;

        players.Add(newPlayer);
        counter++; 

        Console.WriteLine("Ο παίκτης προστέθηκε επιτυχώς!");
    }
    else if (choice == "2")
    {
        Console.WriteLine("\n--- ΛΙΣΤΑ ΠΑΙΚΤΩΝ ---");
        foreach (var p in players)
        {
            Console.WriteLine($"ID: {p.Id}, Όνομα: {p.Name}, Σκορ: {p.Score}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("Δώστε το όνομα που ψάχνετε: ");
        string searchName = Console.ReadLine();

        Player found = null;

        foreach (var p in players)
        {
            if (p.Name == searchName)
            {
                found = p;
                break;
            }
        }

        if (found != null)
        {
            Console.WriteLine($"Βρέθηκε! -> ID: {found.Id}, Σκορ: {found.Score}");
        }
        else
        {
            Console.WriteLine("Δεν βρέθηκε παίκτης με αυτό το όνομα.");
        }
    }
    else if (choice == "4")
    {
        Console.WriteLine("Αντίο!");
        break;
    }
}
