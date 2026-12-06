// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//string[] people = { "Tom", "Bob", "Sam", "Tim", "Tomas", "Bill" };

//var selectedPeople = people
//    .Where(p => p.ToUpper().StartsWith("T"))
//    .OrderBy(p => p);

//var selectedPeople = people
//    .Where(p => p.EndsWith("b"))
//    .OrderBy(p => p);

//var selectedPeople = people
//    .Skip(2)
//    .Take(2)
//    .OrderBy(p => p);

//foreach (string person in selectedPeople)
//    Console.WriteLine(person);4




var persons = new List<Person>
{
    new Person ("Tom", 23),
    new Person ("Bob", 27),
    new Person ("Sam", 29),
    new Person ("Alice", 24)
};

var names = persons
    .Select(p => p.Name);

var ages = persons
    .Select(p => p.Age);

//var names = from p in people select p.Name;

foreach (string n in names)
Console.WriteLine(n);

foreach (int a in ages)
Console.WriteLine(a);

var personel = persons
    .Select(p => new {
FirstName = p.Name,
Year = DateTime.Now.Year - p.Age
}
            );

//var personel = from p in people
//               select new
//               {
//                   FirstName = p.Name,
//                   Year = DateTime.Now.Year - p.Age
//               };

foreach (var p in personel)
Console.WriteLine($"{p.FirstName} - {p.Year}");



public class Person
{
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; set; }
    public int Age { get; set; }
}