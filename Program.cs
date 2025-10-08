namespace Skogen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool day = true;
            string time = "dagtid och solen skiner över";
            
            List<Animal> animals = new List<Animal>();
            animals.Add(new Animal("Fladdermus", true, "flyger runt"));
            animals.Add(new Animal("Varg", true, "smyger runt"));
            animals.Add(new Animal("Fisk", false, "simmar runt i kärnen"));
            animals.Add(new Animal("Örnen", false, "flyger över träden"));
            animals.Add(new Animal("Ormen", true, "slingrar runt i gräser"));
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Det är {time} himlen\n");

                foreach (Animal animal in animals)
                {
                    if (day == animal.Nocturnal)
                    {
                        Console.WriteLine(animal.Name + " sover i skogen");
                    }
                    else
                    {
                        Console.WriteLine(animal.Name + animal.Movement + " i skogen");
                    }
                    Console.WriteLine("---------------------------------------");
                }
                ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.Spacebar)
                {
                    day = !day;
                    time = day ? "dagtid och solen skiner över" : "natt och månen lyser upp";
                }
            }
        }
    }
}
