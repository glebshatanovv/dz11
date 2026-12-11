using System;

class Person
{
    public string Name { get; }
    public string Hobby { get; }
    public string Reaction { get; }

    public Person(string name, string hobby, string reaction)
    {
        Name = name;
        Hobby = hobby;
        Reaction = reaction;
    }
}

class Program
{
    static void Main()
    {
        Person[] people =
        {
            new Person("Аня", "сериал", "Ура, наконец-то новая серия!"),
            new Person("Илья", "концерт", "Отлично, нужно купить билет!"),
            new Person("Маша", "футбол", "Надеюсь, моя команда победит!")
        };

        Console.Write("Какое событие вас интересует? ");
        string eventName = Console.ReadLine()?.Trim() ?? "";

        bool foundReaction = false;

        foreach (Person person in people)
        {
            if (string.Equals(
                    eventName,
                    person.Hobby,
                    StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{person.Name}: {person.Reaction}");
                foundReaction = true;
            }
        }

        if (!foundReaction)
            Console.WriteLine("Никто из участников не увлекается этим событием.");
    }
}