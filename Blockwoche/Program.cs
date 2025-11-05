using System;
using System.Linq;

namespace Blockwoche
{
    class Program
    {
        static void Main()
        {
            bool exitProgram = false;


            do
            {
                Console.WriteLine("Welche Tabelle möchten Sie bearbeiten (1: Schueler, 2: Lehrer, 3: Buch, 4: Beenden):");

                int choice = GetIntInput();


                switch (choice)
                {
                    case 1:
                        SchuelerCRUD();
                        break;

                    case 2:
                        LehrerCRUD();
                        break;

                    case 3:
                        BuchCRUD();
                        break;

                    case 4:
                        exitProgram = true;
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe");
                        break;
                }

            } while (!exitProgram);
        }

        static int GetIntInput()
        {
            while (true)
            {
                try
                {
                    string? input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Eingabe darf nicht leer sein. Bitte erneut eingeben:");
                        continue;
                    }
                    return int.Parse(input);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben:");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Zahl ist zu groß. Bitte eine kleinere Zahl eingeben:");
                }
            }
        }

        static string GetStringInput()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Eingabe darf nicht leer sein. Bitte erneut eingeben:");
            }
        }

        static void SchuelerCRUD()
        {
            using (var dbContext = new BlockwocheContext())
            {
                Console.WriteLine("Schueler bearbeiten:");
                Console.WriteLine("1: Hinzufügen, 2: Anzeigen, 3: Aktualisieren, 4: Löschen, 5: Zurück");

                int schuelerAction = GetIntInput();


                switch (schuelerAction)
                {
                    case 1:
                        Console.WriteLine("Schueler hinzufügen");
                        Console.WriteLine("Name:");

                        string schuelerName = GetStringInput();

                        var newSchueler = new Schueler { Name = schuelerName };

                        dbContext.Schueler.Add(newSchueler);
                        dbContext.SaveChanges();
                        break;

                    case 2:
                        Console.WriteLine("Schueler anzeigen:");
                        foreach (var schueler in dbContext.Schueler)
                        {
                            Console.WriteLine($"ID: {schueler.Id}, Name: {schueler.Name}");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Schueler aktualisieren:");
                        Console.WriteLine("ID des zu aktualisierenden Schuelers:");

                        int schuelerIdToUpdate = GetIntInput();

                        var schuelerToUpdate = dbContext.Schueler.FirstOrDefault(s => s.Id == schuelerIdToUpdate);

                        if (schuelerToUpdate != null)
                        {
                            Console.WriteLine($"Aktueller Name: {schuelerToUpdate.Name}");
                            Console.WriteLine("Neuer Name:");

                            string newSchuelerName = GetStringInput();

                            schuelerToUpdate.Name = newSchuelerName;

                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Schueler nicht gefunden.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Schueler löschen:");
                        Console.WriteLine("ID des zu löschenden Schuelers:");

                        int schuelerIdToDelete = GetIntInput();

                        var schuelerToDelete = dbContext.Schueler.FirstOrDefault(s => s.Id == schuelerIdToDelete);

                        if (schuelerToDelete != null)
                        {
                            dbContext.Schueler.Remove(schuelerToDelete);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Schueler nicht gefunden.");
                        }
                        break;

                    case 5:
                        break;

                    default:
                        Console.WriteLine("Ungültige Aktion für Schueler.");
                        break;
                }
            }
        }


        static void LehrerCRUD()
        {
            using (var dbContext = new BlockwocheContext())
            {
                Console.WriteLine("Lehrer bearbeiten:");
                Console.WriteLine("1: Hinzufügen, 2: Anzeigen, 3: Aktualisieren, 4: Löschen, 5: Zurück");

                int lehrerAction = GetIntInput();


                switch (lehrerAction)
                {
                    case 1:
                        Console.WriteLine("Lehrer hinzufügen");
                        Console.WriteLine("Name:");

                        string lehrerName = GetStringInput();

                        var newLehrer = new Lehrer { Name = lehrerName };

                        dbContext.Lehrer.Add(newLehrer);
                        dbContext.SaveChanges();
                        break;

                    case 2:
                        Console.WriteLine("Lehrer anzeigen:");
                        foreach (var lehrer in dbContext.Lehrer)
                        {
                            Console.WriteLine($"ID: {lehrer.Id}, Name: {lehrer.Name}");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Lehrer aktualisieren:");
                        Console.WriteLine("ID des zu aktualisierenden Lehrers:");

                        int lehrerIdToUpdate = GetIntInput();

                        var lehrerToUpdate = dbContext.Lehrer.FirstOrDefault(l => l.Id == lehrerIdToUpdate);

                        if (lehrerToUpdate != null)
                        {
                            Console.WriteLine($"Aktueller Name: {lehrerToUpdate.Name}");
                            Console.WriteLine("Neuer Name:");

                            string newLehrerName = GetStringInput();

                            lehrerToUpdate.Name = newLehrerName;

                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Lehrer nicht gefunden.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Lehrer löschen:");
                        Console.WriteLine("ID des zu löschenden Lehrers:");

                        int lehrerIdToDelete = GetIntInput();

                        var lehrerToDelete = dbContext.Lehrer.FirstOrDefault(l => l.Id == lehrerIdToDelete);

                        if (lehrerToDelete != null)
                        {
                            dbContext.Lehrer.Remove(lehrerToDelete);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Lehrer nicht gefunden.");
                        }
                        break;

                    case 5:
                        break;

                    default:
                        Console.WriteLine("Ungültige Aktion für Lehrer.");
                        break;
                }
            }
        }

        static void BuchCRUD()
        {
            using (var dbContext = new BlockwocheContext())
            {
                Console.WriteLine("Buch bearbeiten:");
                Console.WriteLine("1: Hinzufügen, 2: Anzeigen, 3: Aktualisieren, 4: Löschen, 5: Zurück");

                int buchAction = GetIntInput();

                switch (buchAction)
                {
                    case 1:
                        Console.WriteLine("Buch hinzufügen");
                        Console.WriteLine("Name:");

                        string buchName = GetStringInput();

                        var newBuch = new Buch { Name = buchName };

                        dbContext.Buch.Add(newBuch);
                        dbContext.SaveChanges();
                        break;

                    case 2:
                        Console.WriteLine("Buch anzeigen:");
                        foreach (var buch in dbContext.Buch)
                        {
                            Console.WriteLine($"ID: {buch.Id}, Name: {buch.Name}");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Buch aktualisieren:");
                        Console.WriteLine("ID des zu aktualisierenden Buchs:");

                        int buchIdToUpdate = GetIntInput();

                        var buchToUpdate = dbContext.Buch.FirstOrDefault(b => b.Id == buchIdToUpdate);

                        if (buchToUpdate != null)
                        {
                            Console.WriteLine($"Aktueller Name: {buchToUpdate.Name}");
                            Console.WriteLine("Neuer Name:");

                            string newBuchName = GetStringInput();

                            buchToUpdate.Name = newBuchName;

                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Buch nicht gefunden.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Buch löschen:");
                        Console.WriteLine("ID des zu löschenden Buchs:");

                        int buchIdToDelete = GetIntInput();

                        var buchToDelete = dbContext.Buch.FirstOrDefault(b => b.Id == buchIdToDelete);

                        if (buchToDelete != null)
                        {
                            dbContext.Buch.Remove(buchToDelete);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            Console.WriteLine("Buch nicht gefunden.");
                        }
                        break;

                    case 5:
                        break;

                    default:
                        Console.WriteLine("Ungültige Aktion für Buch.");
                        break;
                }
            }
        }
    }
}
