while (true)
{
    Console.WriteLine("1. Neuen Kontakt hinzufügen");
    Console.WriteLine("2. Kontaktliste anzeigen");
    Console.WriteLine("3. Kontakt löschen");
    Console.WriteLine("4. Beenden"); 
    Console.WriteLine("\n");
    string auswahl = Console.ReadLine();
    Console.WriteLine("Ihre Auswahl: " + auswahl);


    if (auswahl == "1")
    {
        Console.WriteLine("Neuen Kontakt hinzufügen:");
        Console.WriteLine("Vorname?");
        string vorname = Console.ReadLine();
        Console.WriteLine("\n");

        Console.WriteLine("Nachname?");
        string nachname = Console.ReadLine();
        Console.WriteLine("\n");

        Console.WriteLine("Telefonnummer?");
        string telefonnummer = Console.ReadLine();
        Console.WriteLine("\n");

        Console.WriteLine("Email?");
        string email = Console.ReadLine();
        Console.WriteLine("\n");

        string kontakt = vorname + ";" + nachname + ";" + telefonnummer + ";" + email;
        Console.WriteLine("Kontakt gespeichert: " + "\n" + "Vorname: " + vorname + "\n" + "Nachname: " + nachname + "\n" + "Telefonnummer: " + telefonnummer + "\n" + "E-Mail: " + email);
        File.AppendAllText("kontakte.txt", kontakt + Environment.NewLine);
        Console.WriteLine("\n");
    }


    if (auswahl == "2")
    {
        Console.WriteLine("Kontaktliste:");
        Console.WriteLine("\n");
        if (File.Exists("kontakte.txt"))
        {
            string[] kontakte = File.ReadAllLines("kontakte.txt");
            var nummer = 1;
            foreach (string k in kontakte)
            {
                Console.WriteLine(nummer + ". " + k);
                nummer++;
            }
            Console.WriteLine("\n");
        }
        else
        {
            Console.WriteLine("Keine Kontakte vorhanden.");
            Console.WriteLine("\n");
        }
    }

    if (auswahl == "3")
    {
        Console.WriteLine("Kontakt löschen:");
        Console.WriteLine("\n");
        if (File.Exists("kontakte.txt"))
        {
            string[] kontakte = File.ReadAllLines("kontakte.txt");
            var nummer = 1;
            foreach (string k in kontakte)
            {
                Console.WriteLine(nummer + ". " + k);
                nummer++;
            }
            Console.WriteLine("\n");
            Console.WriteLine("Welchen Kontakt löschen?");
            string eingabe = Console.ReadLine();
            if (int.TryParse(eingabe, out int nummerZumLoeschen)
                && nummerZumLoeschen >= 1
                && nummerZumLoeschen <= kontakte.Length)
            {
                List<string> kontaktliste = kontakte.ToList();
                kontaktliste.RemoveAt(nummerZumLoeschen - 1);
                File.WriteAllLines("kontakte.txt", kontaktliste);
                Console.WriteLine("Kontakt gelöscht.");
            }
            else
            {
                Console.WriteLine("Ungültige Kontaktnummer.");
            }

        }
        else
        {
            Console.WriteLine("Keine Kontakte vorhanden.");
            Console.WriteLine("\n");
        }

    }


    if (auswahl == "4")
    {
        Console.WriteLine("Programm wird beendet.");
        break;
    }

    if (auswahl != "1" && auswahl != "2" && auswahl != "3")
    {
        Console.WriteLine("Ungültige Auswahl. Bitte erneut versuchen.");
        Console.WriteLine("\n");
    }
}