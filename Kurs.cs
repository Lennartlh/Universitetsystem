namespace Universitetssystem;

public class Kurs
{
    public string Kode { get; set; }
    public string Navn { get; set; }
    public int Studiepoeng { get; set; }
    public int MaksPlasser { get; set; }
    
    public List<Student> Studenter { get; set; } = new List<Student>();
    public bool MeldPåStudent(Student student)
    {
        if (Studenter.Count >= MaksPlasser)
        {
            Console.WriteLine("Kurset er fullt");
            return false;
        } 
        Studenter.Add(student);
        return true;     
    }
    public void MeldAvStudent(Student student)
    {
        Studenter.Remove(student);
    }
}