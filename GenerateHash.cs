using BCrypt.Net;

class Program
{
    static void Main()
    {
        string password = "Password123";
        string hash = BCrypt.HashPassword(password, workFactor: 11);
        Console.WriteLine(hash);
    }
}
