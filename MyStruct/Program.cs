// See https://aka.ms/new-console-template for more information
using MyStruct;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("====== Робота із структурами ======\n");
/*
List<Animals> animals = new List<Animals>();

Console.WriteLine("=== Введення даних про тварин ===");
do
{
    Console.Write("Вкажіть ім'я тварини (або Enter для завершення): ");
    string name = Console.ReadLine();
    if (string.IsNullOrEmpty(name))
        break;

    Animals temp = new Animals();
    temp.name = name;

    Console.Write("Вкажіть вік: ");
    temp.age = int.Parse(Console.ReadLine());

    Console.Write("Вкажіть вагу: ");
    temp.weight = double.Parse(Console.ReadLine());

    animals.Add(temp);
    Console.WriteLine();
}
while (true);
*/
List<Cars> cars = new List<Cars>();

Console.WriteLine("\n=== Введення даних про автомобілі ===");
do
{
    Console.Write("Вкажіть марку автомобіля (або Enter для завершення): ");
    string make = Console.ReadLine();
    if (string.IsNullOrEmpty(make))
        break;

    Cars temp = new Cars();
    temp.make = make;

    Console.Write("Вкажіть модель: ");
    temp.model = Console.ReadLine();

    Console.Write("Вкажіть колір: ");
    temp.color = Console.ReadLine();

    cars.Add(temp);
    Console.WriteLine();
}
while (true);

Console.WriteLine("\nКуди вивести дані?");
Console.WriteLine("1. У файл");
Console.WriteLine("2. На екран");
Console.Write("-> ");
int action = int.Parse(Console.ReadLine());

if (action == 1)
{
    string filePath = "output.txt";
    using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
    {
        /*
        writer.WriteLine("====== Список тварин ======");
        foreach (Animals item in animals)
        {
            writer.WriteLine("Ім'я: {0}\tВік: {1}\tВага: {2}", item.name, item.age, item.weight);
        }*/

        writer.WriteLine("\n====== Список автомобілів ======");
        foreach (Cars item in cars)
        {
            writer.WriteLine("Марка: {0}\tМодель: {1}\tКолір: {2}", item.make, item.model, item.color);
        }
    }
    Console.WriteLine($"\nДані збережено у файл: {filePath}");
}
else if (action == 2)
{
    /*
    Console.WriteLine("\n====== Список тварин ======");
    foreach (Animals item in animals)
    {
        Console.WriteLine("Ім'я: {0}\tВік: {1}\tВага: {2}", item.name, item.age, item.weight);
    }
    */
    Console.WriteLine("\n====== Список автомобілів ======");
    foreach (Cars item in cars)
    {
        Console.WriteLine("Марка: {0}\tМодель: {1}\tКолір: {2}", item.make, item.model, item.color);
    }
}
else
{
    Console.WriteLine("Шось не те кляцнули");
}