namespace GIK299_L2_Labbgrupp20;

using System;

namespace GIK299_L2_Labbgrupp20
{
    class Program
    {
        static void Main(string[] args)
        {
            // Skapar objektet av klassen TemperaturAnalys
            TemperaturAnalys analys = new TemperaturAnalys();
            bool korProgram = true;

            while (korProgram)
            {
                Console.WriteLine("\n--- Disas temperaturanalys ---");
                Console.WriteLine("1. Visa alla dagar i maj");
                Console.WriteLine("2. Visa medeltemperatur");
                Console.WriteLine("3. Hitta varmaste dagen");
                Console.WriteLine("4. Hitta kallaste dagen");
                Console.WriteLine("5. Visa mediantemperatur");
                Console.WriteLine("6. Sortera temperaturer");
                Console.WriteLine("7. Filtrera dagar över tröskelvärde");
                Console.WriteLine("8. Sök dag (med dag före och efter)");
                Console.WriteLine("9. Visa vanligaste temperatur");
                Console.WriteLine("0. Avsluta");
                Console.Write("Välj: ");

                string val = Console.ReadLine();

                switch (val)
                {
                    case "1":
                        analys.SkrivUtAlla();
                        break;

                    case "2":
                        double medel = analys.BeraknaMedel();
                        Console.WriteLine("\nMedeltemperatur: " + medel + " grader");
                        break;

                    case "3":
                        analys.HittaHogsta();
                        break;

                    case "4":
                        analys.HittaLagsta();
                        break;

                    case "5":
                        double median = analys.BeraknaMedian();
                        Console.WriteLine("\nMediantemperatur: " + median + " grader");
                        break;

                    case "6":
                        Console.Write("Stigande (S) eller fallande (F)? ");
                        string ordning = Console.ReadLine().ToUpper();

                        if (ordning == "S")
                        {
                            analys.Sortera(true);
                        }
                        else if (ordning == "F")
                        {
                            analys.Sortera(false);
                        }
                        else
                        {
                            Console.WriteLine("Felaktigt val. Skriv S eller F.");
                        }
                        break;

                    case "7":
                        Console.Write("Ange tröskelvärde: ");
                        double troskel;
                        while (!double.TryParse(Console.ReadLine(), out troskel))
                        {
                            Console.Write("Ogiltigt tal, försök igen: ");
                        }
                        analys.FiltreraOver(troskel);
                        break;

                    case "8":
                        Console.Write("Ange dag i maj (1-31): ");
                        int dag;
                        while (!int.TryParse(Console.ReadLine(), out dag) || dag < 1 || dag > 31)
                        {
                            Console.Write("Ogiltig dag, ange ett tal mellan 1 och 31: ");
                        }
                        analys.VisaDag(dag);
                        break;

                    case "9":
                        analys.HittaVanligaste();
                        break;

                    case "0":
                        korProgram = false;
                        Console.WriteLine("Programmet avslutas.");
                        break;

                    default:
                        Console.WriteLine("Välj en siffra mellan 0 och 9.");
                        break;
                }
            }
        }
    }
}
