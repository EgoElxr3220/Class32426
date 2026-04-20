using System.Diagnostics.Tracing;
using System.Text.Json;

internal class Program
{
    private static void Main(string[] args)
    {
        string path = @"C:\Users\lance.boylan\source\repos\Class32426\Class32426\Data.json";
        List<Person> list = BabyMaker();
        //Person person = new Person("Bob", 4);

        // convert to JSON - serialize
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };

        string convert = JsonSerializer.Serialize(list, options);
        Console.WriteLine(convert);
        File.WriteAllText(path, convert);

        // convert from JSON - deserialize
        string text = File.ReadAllText(path);
        List<Person> imBack = JsonSerializer.Deserialize<List<Person>>(text);

        //JSON - under the hood, a string in a special format


    }

    public static List<Person> BabyMaker()
    {
        List<Person> people = new List<Person>()
        {
            new Person("Bob", 4),
            new Person("Jordan",12),
            new Person("Trey",15),
            new Person("Bob",45)
        };
        return people;
    }
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Person(string name, int age)
    {
        Age = age;
        Name = name;
    }
}

//class Student
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//    public bool IsStudent { get; set; }
//}