using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Student
{
    public string Name { get; }
    public string Group { get; }

    public Student(string name, string group)
    {
        Name = name;
        Group = group;
    }

    public override string ToString()
    {
        return $"{Name} — {Group}";
    }
}

class EventRecord
{
    public string Name { get; }
    public DateTime Date { get; }
    public List<Student> Participants { get; }

    public EventRecord(string name, DateTime date, List<Student> participants)
    {
        Name = name;
        Date = date;
        Participants = participants;
    }
}

class Program
{
    private const string StudentsFile = "students.txt";
    private const string EventsFile = "events.txt";

    private static readonly Random Random = new Random();

    static void Main()
    {
        try
        {
            EnsureStudentsFileExists();

            List<Student> students = ReadStudents();

            if (students.Count == 0)
            {
                Console.WriteLine($"В файле {StudentsFile} пока нет студентов.");
                return;
            }

            List<EventRecord> history = ReadEvents();

            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(eventName))
            {
                Console.WriteLine("Название не может быть пустым.");
                return;
            }

            Console.Write("Дата мероприятия (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime eventDate))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }

            Console.Write("Сколько участников нужно от каждой группы? ");
            if (!int.TryParse(Console.ReadLine(), out int placesPerGroup)
                || placesPerGroup <= 0)
            {
                Console.WriteLine("Введите положительное целое число.");
                return;
            }

            var groups = students
                .GroupBy(student => student.Group)
                .OrderBy(group => group.Key)
                .ToList();

            if (groups.Count < 2)
            {
                Console.WriteLine("Розыгрыш проводится только при наличии минимум двух групп.");
                return;
            }

            Console.WriteLine("\nЖелающие участвовать.");
            Console.WriteLine("Вводи по одному в формате ФИО;Группа.");
            Console.WriteLine("Чтобы закончить ввод, нажми Enter.");

            List<Student> volunteers = ReadVolunteers(students, placesPerGroup);

            List<EventRecord> recentEvents = history
                .OrderByDescending(item => item.Date)
                .Take(3)
                .ToList();

            var recentlySelected = new HashSet<string>();

            foreach (EventRecord oldEvent in recentEvents)
            {
                foreach (Student participant in oldEvent.Participants)
                    recentlySelected.Add(StudentKey(participant));
            }

            List<Student> selected = new List<Student>();

            foreach (var group in groups)
            {
                List<Student> groupVolunteers = volunteers
                    .Where(student => student.Group == group.Key)
                    .ToList();

                if (groupVolunteers.Count > placesPerGroup)
                {
                    Console.WriteLine(
                        $"В группе «{group.Key}» желающих больше, чем мест.");
                    return;
                }

                selected.AddRange(groupVolunteers);

                int remainingPlaces = placesPerGroup - groupVolunteers.Count;

                List<Student> candidates = group
                    .Where(student => !groupVolunteers.Any(
                        volunteer => StudentKey(volunteer) == StudentKey(student)))
                    .ToList();

                if (candidates.Count < remainingPlaces)
                {
                    Console.WriteLine(
                        $"В группе «{group.Key}» не хватает студентов для заполнения мест.");
                    return;
                }

                List<Student> draw = DrawStudents(
                    candidates,
                    remainingPlaces,
                    recentlySelected);

                selected.AddRange(draw);
            }

            EventRecord newEvent = new EventRecord(eventName, eventDate, selected);

            AppendEvent(newEvent);

            Console.WriteLine($"\nМероприятие «{eventName}», {eventDate:dd.MM.yyyy}");
            Console.WriteLine("Выбранные участники:");

            foreach (var group in selected.GroupBy(student => student.Group).OrderBy(g => g.Key))
            {
                Console.WriteLine($"\nГруппа {group.Key}:");

                foreach (Student student in group)
                    Console.WriteLine($"- {student.Name}");
            }

            Console.WriteLine($"\nРезультат записан в файл {EventsFile}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Ошибка работы с файлом: {exception.Message}");
        }
    }

    private static void EnsureStudentsFileExists()
    {
        if (File.Exists(StudentsFile))
            return;

        File.WriteAllText(
            StudentsFile,
            "Иванов Иван;Группа 1\nПетров Пётр;Группа 1\nСидорова Анна;Группа 1\n" +
            "Смирнов Алексей;Группа 2\nКузнецова Мария;Группа 2\nОрлов Максим;Группа 2\n");

        Console.WriteLine(
            $"Создан файл {StudentsFile} с примерами. Замени их своими студентами и запусти программу снова.");
    }

    private static List<Student> ReadStudents()
    {
        List<Student> students = new List<Student>();

        foreach (string line in File.ReadAllLines(StudentsFile))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(';');

            if (parts.Length != 2
                || string.IsNullOrWhiteSpace(parts[0])
                || string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine($"Пропущена некорректная строка: {line}");
                continue;
            }

            students.Add(new Student(parts[0].Trim(), parts[1].Trim()));
        }

        return students;
    }

    private static List<EventRecord> ReadEvents()
    {
        List<EventRecord> events = new List<EventRecord>();

        if (!File.Exists(EventsFile))
            return events;

        EventRecord currentEvent = null;

        foreach (string line in File.ReadAllLines(EventsFile))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');

            if (parts[0] == "EVENT" && parts.Length == 4)
            {
                if (currentEvent != null)
                    events.Add(currentEvent);

                if (DateTime.TryParseExact(
                        parts[1],
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    currentEvent = new EventRecord(
                        parts[2],
                        date,
                        new List<Student>());
                }
            }
            else if (parts[0] == "STUDENT"
                     && parts.Length == 3
                     && currentEvent != null)
            {
                currentEvent.Participants.Add(
                    new Student(parts[1], parts[2]));
            }
        }

        if (currentEvent != null)
            events.Add(currentEvent);

        return events;
    }

    private static List<Student> ReadVolunteers(
        List<Student> students,
        int placesPerGroup)
    {
        List<Student> volunteers = new List<Student>();

        while (true)
        {
            Console.Write("Желающий: ");
            string line = Console.ReadLine()?.Trim() ?? "";

            if (line.Length == 0)
                break;

            string[] parts = line.Split(';');

            if (parts.Length != 2)
            {
                Console.WriteLine("Формат должен быть таким: ФИО;Группа");
                continue;
            }

            string name = parts[0].Trim();
            string group = parts[1].Trim();

            Student student = students.FirstOrDefault(item =>
                item.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                && item.Group.Equals(group, StringComparison.OrdinalIgnoreCase));

            if (student == null)
            {
                Console.WriteLine("Такого студента нет в students.txt.");
                continue;
            }

            if (volunteers.Any(item => StudentKey(item) == StudentKey(student)))
            {
                Console.WriteLine("Этот студент уже внесён в список желающих.");
                continue;
            }

            int volunteersInGroup = volunteers.Count(item => item.Group == student.Group);

            if (volunteersInGroup >= placesPerGroup)
            {
                Console.WriteLine("В этой группе уже заполнены все места.");
                continue;
            }

            volunteers.Add(student);
        }

        return volunteers;
    }

    private static List<Student> DrawStudents(
        List<Student> candidates,
        int count,
        HashSet<string> recentlySelected)
    {
        List<Student> pool = new List<Student>(candidates);
        List<Student> result = new List<Student>();

        for (int i = 0; i < count; i++)
        {
            int totalWeight = pool.Sum(student =>
                recentlySelected.Contains(StudentKey(student)) ? 1 : 3);

            int ticket = Random.Next(totalWeight);
            int currentWeight = 0;
            int selectedIndex = 0;

            for (int j = 0; j < pool.Count; j++)
            {
                int weight = recentlySelected.Contains(StudentKey(pool[j])) ? 1 : 3;
                currentWeight += weight;

                if (ticket < currentWeight)
                {
                    selectedIndex = j;
                    break;
                }
            }

            result.Add(pool[selectedIndex]);
            pool.RemoveAt(selectedIndex);
        }

        return result;
    }

    private static void AppendEvent(EventRecord eventRecord)
    {
        using StreamWriter writer = new StreamWriter(EventsFile, append: true);

        writer.WriteLine(
            $"EVENT|{eventRecord.Date:dd.MM.yyyy}|{eventRecord.Name}|{eventRecord.Participants.Count}");

        foreach (Student student in eventRecord.Participants)
            writer.WriteLine($"STUDENT|{student.Name}|{student.Group}");

        writer.WriteLine();
    }

    private static string StudentKey(Student student)
    {
        return $"{student.Name.Trim().ToUpperInvariant()}|{student.Group.Trim().ToUpperInvariant()}";
    }
}