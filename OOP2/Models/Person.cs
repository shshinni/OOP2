using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OOP2.Models;

[Table("Persons")]
public abstract class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Surname { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public int Year { get; set; }

    public Person() { }

    public Person(string surname, string name, string lastname, int year)
    {
        Surname = surname;
        Name = name;
        Lastname = lastname;
        Year = year;
    }

    public virtual void Set(string surname, string name, string lastname, int year)
    {
        Surname = surname;
        Name = name;
        Lastname = lastname;
        Year = year;
    }

    public string Out()
    {
        char nameInitial = string.IsNullOrEmpty(Name) ? '?' : Name[0];
        char lastnameInitial = string.IsNullOrEmpty(Lastname) ? '?' : Lastname[0];
        return $"Информация: {Surname} {nameInitial}.{lastnameInitial}.";
    }

    public int Age()
    {
        return 2026 - Year;
    }

    public abstract double Salary();
    public abstract string PrintRole();
}