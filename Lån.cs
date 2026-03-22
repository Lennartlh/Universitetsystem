namespace Universitetssystem;


public class Lån
{
    public Bok Bok { get; set; }
    public Person Låner { get; set; }
    public bool Aktiv { get; set; } = true;
}
