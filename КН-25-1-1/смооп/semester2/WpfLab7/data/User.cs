using System;

namespace WpfLab7.data;

public class User
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public string Gender { get; set; } = "";
    public LogInfo LoggedFrom { get; set; }

    public User() { }

    public User(string name, string email, string password, DateTime? birthDate, string gender, LogInfo loggedFrom) =>
        (Name, Email, Password, BirthDate, Gender, LoggedFrom) = (name, email, password, birthDate, gender, loggedFrom);
}