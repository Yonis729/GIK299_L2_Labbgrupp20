namespace GIK299_L2_Labbgrupp20;

using System;

namespace GIK299_L2_Labbgrupp20
{
    public class TemperaturAnalys
    {
        // Array med 31 platser (index 0 = 1 maj, index 30 = 31 maj)
        private double[] temperaturer = new double[31];

        // Konstruktor som fyller arrayen när objektet skapas
        public TemperaturAnalys()
        {
            FyllMedSlumpadeTemperaturer();
        }

        // Motivering: Vi slumpar fram temperaturer mellan 8.0 och 22.0 grader.
        // Det ger rimliga värden för maj och gör det enkelt att testa programmet
        // utan att behöva skriva in 31 värden manuellt varje gång.
        private void FyllMedSlumpadeTemperaturer()
        {
            Random slump = new Random();

            for (int i = 0; i < temperaturer.Length; i++)
            {
                double temp = 8.0 + (slump.NextDouble() * 14.0);
                temperaturer[i] = Math.Round(temp, 1);
            }
        }

        // User Story 1: Skriv ut temperaturen för varje dag i maj
        public void SkrivUtAlla()
        {
            Console.WriteLine("\nTemperaturer i maj:");
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine("Dag " + (i + 1) + " maj: " + temperaturer[i] + " grader");
            }
        }

        // User Story 2: Räkna ut medeltemperaturen
        public double BeraknaMedel()
        {
            double summa = 0;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                summa = summa + temperaturer[i];
            }

            double medel = summa / temperaturer.Length;
            return Math.Round(medel, 1);
        }

        // User Story 3: Hitta högsta temperaturen och alla dagar som hade den
        public void HittaHogsta()
        {
            double hogsta = temperaturer[0];

            for (int i = 1; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] > hogsta)
                {
                    hogsta = temperaturer[i];
                }
            }

            Console.WriteLine("\nHögsta temperatur: " + hogsta + " grader");
            Console.Write("Dag(ar): ");

            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] == hogsta)
                {
                    Console.Write((i + 1) + " maj, ");
                }
            }
            Console.WriteLine();
        }

        // User Story 4: Hitta lägsta temperaturen och alla dagar som hade den
        public void HittaLagsta()
        {
            double lagsta = temperaturer[0];

            for (int i = 1; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] < lagsta)
                {
                    lagsta = temperaturer[i];
                }
            }

            Console.WriteLine("\nLägsta temperatur: " + lagsta + " grader");
            Console.Write("Dag(ar): ");

            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] == lagsta)
                {
                    Console.Write((i + 1) + " maj, ");
                }
            }
            Console.WriteLine();
        }

        // User Story 5: Räkna ut mediantemperaturen
        public double BeraknaMedian()
        {
            // Kopierar arrayen så originalet inte ändrar ordning
            double[] kopia = new double[temperaturer.Length];
            Array.Copy(temperaturer, kopia, temperaturer.Length);
            Array.Sort(kopia);

            // 31 dagar är udda, så mitten är index 15
            int mitten = kopia.Length / 2;
            return kopia[mitten];
        }

        // User Story 6: Sortera stigande eller fallande
        public void Sortera(bool stigande)
        {
            // Kopierar arrayen så User Story 1 och 8 fortfarande fungerar efteråt
            double[] kopia = new double[temperaturer.Length];
            Array.Copy(temperaturer, kopia, temperaturer.Length);
            Array.Sort(kopia);

            if (stigande == false)
            {
                Array.Reverse(kopia);
                Console.WriteLine("\nSorterade temperaturer (fallande):");
            }
            else
            {
                Console.WriteLine("\nSorterade temperaturer (stigande):");
            }

            for (int i = 0; i < kopia.Length; i++)
            {
                Console.WriteLine(kopia[i] + " grader");
            }
        }

        // User Story 7: Visa dagar över ett tröskelvärde
        public void FiltreraOver(double troskel)
        {
            Console.WriteLine("\nDagar med temperatur över " + troskel + " grader:");
            bool hittad = false;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] > troskel)
                {
                    Console.WriteLine("Dag " + (i + 1) + " maj: " + temperaturer[i] + " grader");
                    hittad = true;
                }
            }

            if (hittad == false)
            {
                Console.WriteLine("Inga dagar låg över tröskelvärdet.");
            }
        }

        // User Story 8: Visa vald dag samt dagen före och dagen efter
        public void VisaDag(int dag)
        {
            int index = dag - 1;
            Console.WriteLine("\nTemperaturer för " + dag + " maj:");

            if (dag == 1)
            {
                Console.WriteLine("Dagen före: Finns ingen dag före 1 maj.");
            }
            else
            {
                Console.WriteLine("Dagen före (" + (dag - 1) + " maj): " + temperaturer[index - 1] + " grader");
            }

            Console.WriteLine("Vald dag (" + dag + " maj): " + temperaturer[index] + " grader");

            if (dag == 31)
            {
                Console.WriteLine("Dagen efter: Finns ingen dag efter 31 maj.");
            }
            else
            {
                Console.WriteLine("Dagen efter (" + (dag + 1) + " maj): " + temperaturer[index + 1] + " grader");
            }
        }

        // User Story 9: Vanligast förekommande temperatur (avrundat till heltal)
        public void HittaVanligaste()
        {
            // Räknar hur många gånger varje heltal (0–30 grader) förekommer
            int[] raknare = new int[31];
            int flest = 0;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                int heltal = (int)Math.Round(temperaturer[i]);
                raknare[heltal] = raknare[heltal] + 1;

                if (raknare[heltal] > flest)
                {
                    flest = raknare[heltal];
                }
            }

            Console.WriteLine("\nVanligast förekommande temperatur (avrundat till heltal):");

            if (flest <= 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
            }
            else
            {
                Console.Write("Vanligaste temperatur(er) (" + flest + " gånger): ");
                for (int grad = 0; grad < raknare.Length; grad++)
                {
                    if (raknare[grad] == flest)
                    {
                        Console.Write(grad + " grader, ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}