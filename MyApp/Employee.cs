using System;
using System.Net;

namespace MyApp;


public enum Gender
{
    Male,
    Female
}

public enum Status
{
    Active,
    Inactive
}
public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int  Age { get; set; }
    public Gender Gender { get; set; } 
    public Status Status { get; set; }
    public DateTime DateOfStart { get; set; }
    public DateTime DateOfFinish { get; set; }
}
