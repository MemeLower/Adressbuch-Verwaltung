internal class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("1. Neuen Kontakt hinzufügen");
            Console.WriteLine("2. Kontaktliste anzeigen");
            Console.WriteLine("3. Kontakt löschen");
            //Console.WriteLine("5. Kontakt bearbeiten");
            Console.WriteLine("4. Beenden");
            Console.WriteLine("\n");
            string auswahl = Console.ReadLine();
            Console.WriteLine("Ihre Auswahl: " + auswahl);

            switch (auswahl)
            {
                // falls 1, Abfrage für Kontakt hinzufügen wird gestartet
                case "1":
                    {
                        hinzufgenKontakt();
                        break;
                    }

                case "2":
                    {
                        anzeigenKontakt();
                        break;
                    }

                case "3":
                    {
                        loeschenKontakt();
                        break;
                    }

                /*
                else if (auswahl == "5")
                {
                    Console.Clear();
                    Console.WriteLine("Kontakt bearbeiten:");
                }
                */

                case "4":
                    Console.Clear();
                    Console.WriteLine("Programm wird beendet.");
                    return;

                default:
                    Console.Clear();
                    Console.WriteLine("Ungültige Auswahl. Bitte erneut versuchen.");
                    Console.WriteLine("\n");
                    break;
            }
        }
    }

    static void hinzufgenKontakt()
    {
        Console.Clear();        //cleart alles davor, sieht sauberer aus
        Console.WriteLine("Neuen Kontakt hinzufügen:");
        Console.WriteLine("Vorname?");
        string vorname = Console.ReadLine();        //wartet auf userinput und speichert die eingabe als String
        Console.WriteLine("\n");        //absatz

        Console.WriteLine("Nachname?");
        string nachname = Console.ReadLine();
        Console.WriteLine("\n");

        Console.WriteLine("Telefonnummer?");
        string telefonnummer = Console.ReadLine();
        Console.WriteLine("\n");

        Console.WriteLine("Email?");
        string email = Console.ReadLine();
        Console.WriteLine("\n");

        Console.Clear();
        string kontakt = vorname + ";" + nachname + ";" + telefonnummer + ";" + email;      //führt die eingaben zusammen fürs speichern
        Console.WriteLine("Kontakt gespeichert: " + "\n" + "Vorname: " + vorname + "\n" + "Nachname: " + nachname + "\n" + "Telefonnummer: " + telefonnummer + "\n" + "E-Mail: " + email);
        File.AppendAllText("kontakte.txt", kontakt + Environment.NewLine);      //speichert das zusammengeführte in txt datei, bzw hängt den neuen kontakt als neue zeile in die datei
        Console.WriteLine("\n");
    }
    static void anzeigenKontakt()
    {
        Console.Clear();
        Console.WriteLine("Kontaktliste:");
        Console.WriteLine("\n");
        if (File.Exists("kontakte.txt"))
        {
            string[] kontakte = File.ReadAllLines("kontakte.txt");      //liest die kontakte.txt datei und speichert als string
            if (kontakte.Length == 0)       //falls die Datei leer ist = keine kontakte vorhanden
            {
                Console.Clear();
                Console.WriteLine("Keine Kontakte vorhanden.");
                Console.WriteLine();
            }

            var nummer = 1;
            foreach (string k in kontakte)      //für jede zeile in der kontakte datei
            {
                Console.WriteLine(nummer + ". " + k);       //gibt nummer aus pro zeile + jeweiligen Kontakt
                nummer++;       //erhöht die nummer pro zeile
            }
            Console.WriteLine("\n");
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Keine Kontakte vorhanden.");
            Console.WriteLine("\n");
        }

    }
    static void loeschenKontakt()
    {
        Console.Clear();
        Console.WriteLine("Kontakt löschen:");
        Console.WriteLine("\n");
        if (File.Exists("kontakte.txt"))        //check ob die datei existiert
        {
            string[] kontakte = File.ReadAllLines("kontakte.txt");
            if (kontakte.Length == 0)          //checkt ob die datei leer ist
            {
                Console.Clear();
                Console.WriteLine("Keine Kontakte vorhanden.");
                Console.WriteLine();
            }

            var nummer = 1;
            foreach (string k in kontakte)      //gibt wieder jeden Kontakt mit nummer davor aus
            {
                Console.WriteLine(nummer + ". " + k);
                nummer++;
            }
            Console.WriteLine("\n");
            Console.WriteLine("0 - Zurück zum Hauptmenü");
            Console.WriteLine("Welchen Kontakt löschen?");
            string eingabe = Console.ReadLine();        //usereingabe welche zeile gelöscht werden soll

            if (int.TryParse(eingabe, out int nummerZumLoeschen)     //wandelt die eingabe in eine zahl, bzw versucht es und speichert es als int
                && nummerZumLoeschen >= 1       //zahl muss größer gleich als 1 sein
                && nummerZumLoeschen <= kontakte.Length)        //zahl muss innerhalb der gesamt zeilen länge der datei sein
            {
                List<string> kontaktliste = kontakte.ToList();
                kontaktliste.RemoveAt(nummerZumLoeschen - 1);       //löscht die jeweilige zeile, +1 weil die liste theoretisch bei 0 beginnt
                File.WriteAllLines("kontakte.txt", kontaktliste);
                Console.Clear();
                Console.WriteLine("Kontakt gelöscht.");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Ungültige Kontaktnummer.");
            }

        }
        else
        {
            Console.Clear();
            Console.WriteLine("Keine Kontakte vorhanden.");
            Console.WriteLine("\n");
        }
    }
}