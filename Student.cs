namespace Universitetssystem;


public class Student : Person
{
    public int StudentID { get; set; }
    public List<Kurs> Kurs { get; set; } = new List<Kurs>();

   
    }


    
   