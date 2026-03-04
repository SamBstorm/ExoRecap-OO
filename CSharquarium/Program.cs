using CSharquarium.Models;

static int ActionMenu()
{
    int choice;
    do
    {
        do
        {
            Console.Clear();
            Console.WriteLine("Que voullez-vous faire?");
            Console.WriteLine("1. Ajouter une aglue");
            Console.WriteLine("2. Ajouter un poisson");
            Console.WriteLine("3. Attendre");
            Console.WriteLine("4. Quitter");
        } while (!int.TryParse(Console.ReadLine(), out choice));
    } while (choice < 1 || choice > 4);
    return choice;
}
void AddSeaweed(Aquarium aquarium)
{
    aquarium.AddSeaweed();
}
static void AddFish(Aquarium aquarium)
{
    Console.Clear();
    Console.WriteLine("Quel est le nom du poisson?");
    string name = Console.ReadLine();
    string input;
    do
    {
        Console.WriteLine("Quel est le sexe du poisson?");
        Console.WriteLine("1. Femelle");
        Console.WriteLine("2. Mâle");
        input = Console.ReadLine();
    } while (input != "1" && input != "2");
    bool isFemale = input == "1";
    do
    {
        Console.WriteLine("Quel type de poisson?");
        Console.WriteLine("1. Poisson-clown");
        Console.WriteLine("2. Sole");
        input = Console.ReadLine();
    } while (input != "1" && input != "2");
    switch (input)
    {
        case "1":
            aquarium.AddFish(new ClownFish(name, isFemale));
            break;
        case "2":
            aquarium.AddFish(new Sole(name, isFemale));
            break;
    }
}

//Init Simulation
Aquarium aquarium = new Aquarium();
aquarium.OnNewTurn += () => Console.WriteLine(aquarium);
int choice;
do
{
    choice = ActionMenu();
    switch (choice)
    {
        case 1:
            AddSeaweed(aquarium);
            break;
        case 2:
            AddFish(aquarium);
            break;
        case 3:
            aquarium.PassTurn();
            Console.ReadKey();
            break;
    }
} while ( choice != 4);
