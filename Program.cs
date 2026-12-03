bool korProgram = true;

while (korProgram)
{
    Console.WriteLine("\n--- Meny ---");
    Console.WriteLine("1. Beräkna wind chill");
    Console.WriteLine("2. Avsluta");
    Console.Write("Välj ett alternativ: ");
    string menyval = Console.ReadLine();

    switch (menyval)
    {
        case "1":
            double T = 0;
            double V = 0;

            Console.Write("Ange temperatur i Celsius: ");
            while (!double.TryParse(Console.ReadLine(), out T))
            {
                Console.Write("Ogiltig inmatning! Ange ett tal för temperatur: ");
            }

            Console.WriteLine("Välj enhet för vindhastighet:");
            Console.WriteLine("1. km/h");
            Console.WriteLine("2. m/s");
            Console.Write("Val: ");
            string enhetsval = Console.ReadLine();

            while (enhetsval != "1" && enhetsval != "2")
            {
                Console.Write("Ogiltigt val! Skriv 1 eller 2: ");
                enhetsval = Console.ReadLine();
            }

            Console.Write("Ange vindhastighet: ");
            while (!double.TryParse(Console.ReadLine(), out V) || V < 0)
            {
                Console.Write("Ogiltig vindhastighet! Ange ett positivt tal: ");
            }

            if (enhetsval == "2")
            {
                V = V * 3.6;
            }

            double windchill = 13.12 + (0.6215 * T) - (11.37 * Math.Pow(V, 0.16)) + (0.3965 * T * Math.Pow(V, 0.16));
            Console.WriteLine("Wind Chill: " + windchill.ToString("F1") + "°C");

            if (windchill > -25)
            {
                Console.WriteLine("Kallt");
            }
            else if (windchill >= -35)
            {
                Console.WriteLine("Mycket kallt");
            }
            else if (windchill >= -60)
            {
                Console.WriteLine("Risk för frostskada");
            }
            else
            {
                Console.WriteLine("Stor risk för frostskada");
            }
            break;

        case "2":
            korProgram = false;
            Console.WriteLine("Programmet avslutas...");
            break;

        default:
            Console.WriteLine("Ogiltigt menyval! Välj 1 eller 2.");
            break;
    }
}