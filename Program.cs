
using Universitetssystem;

//Opprettet lister for å lagre objekter i programmet
List<Kurs> kursListe = new List<Kurs>();
List<Student> studenter = new List<Student>();
List<Bok> bøker = new List<Bok>();
List<Lån> lånListe = new List<Lån>();
List<Person> brukere = new List<Person>();

//studenter eksempel
var student1 = new Student();
student1.Navn = "Ola Normann";
student1.Email = "ola.normann@uia.no";
student1.StudentID = 923001;

var student2 = new Student();
student2.Navn = "Eirik Johanson";
student2.Email = "eirik.johanson@uia.no";
student2.StudentID = 923002;

studenter.Add(student1);
studenter.Add(student2);

//ansatte eksempel
var ansatt1 = new Ansatt();
ansatt1.Navn = "Pål Gunnersen";
ansatt1.Email = "pål.gunnarsen@uia.no";
ansatt1.AnsattID = 000021;
ansatt1.Stilling = "Foreleser";
ansatt1.Avdeling = "Institutt for Helse og Sykepleievitenskap";

var ansatt2 = new Ansatt();
ansatt2.Navn = "Emma Abrahamsen";
ansatt2.Email = "Emma.abrahamsen@uia.no";
ansatt2.AnsattID = 000022;
ansatt2.Stilling = "Seksjonssjef";
ansatt2.Avdeling = "Økonomi";

brukere.Add(ansatt1);
brukere.Add(ansatt2);
brukere.Add(student1);
brukere.Add(student2);


//Utvekslingsstudent eksempel
var utvekslingsstudent1 = new Utvekslingsstudent();
utvekslingsstudent1.Navn = "Maria Lopez";
utvekslingsstudent1.Email = "maria.lopez@uia.no";
utvekslingsstudent1.StudentID = 923003;
utvekslingsstudent1.HjemUniversitet = "Universidad de Barcelona";
utvekslingsstudent1.Land = "Spania";
utvekslingsstudent1.Periode = "01.01.2026 – 30.06.2026";

studenter.Add(utvekslingsstudent1);
brukere.Add(utvekslingsstudent1);

//Kurs eksempel
var kurs1 = new Kurs();
kurs1.Kode = "IS-110";
kurs1.Navn = "Objektorientert Programering";
kurs1.Studiepoeng = 40;
kurs1.MaksPlasser = 160;

var kurs2 = new Kurs();
kurs2.Kode = "Syk-100";
kurs2.Navn = "Sykdomslære";
kurs2.Studiepoeng = 46;
kurs2.MaksPlasser = 65;

kursListe.Add(kurs1);
kursListe.Add(kurs2);

//Bok eksempel
var bok1 = new Bok();
bok1.BokId = 123;
bok1.Tittel = "Grunnleggende Psykologi";
bok1.Forfatter = "Peter Books";
bok1.År = 2014;
bok1.Antall = 105;

var bok2 = new Bok();
bok2.BokId = 321;
bok2.Tittel = "Programering";
bok2.Forfatter = "Jan Banan";
bok2.År = 2025;
bok2.Antall = 1;

bøker.Add(bok1);
bøker.Add(bok2);

//Melder studenter på kurs
kurs1.MeldPåStudent(student1);
kurs2.MeldPåStudent(student2);
kurs1.MeldPåStudent(utvekslingsstudent1);

//Menyen fortsetter å vise så lenge Kjør = true. 
bool kjør = true;
while (kjør)
{
    Console.WriteLine("Universitetssystem");
    Console.WriteLine("[1] Opprett kurs");
    Console.WriteLine("[2] Meld student til kurs");
    Console.WriteLine("[3] Print kurs og deltagere");
    Console.WriteLine("[4] Søk på kurs");
    Console.WriteLine("[5] Søk på bok");
    Console.WriteLine("[6] Lån bok");
    Console.WriteLine("[7] Returner bok");
    Console.WriteLine("[8] Registrer bok");
    Console.WriteLine("[0] Avslutt");
   
    string valg = Console.ReadLine();

    switch (valg)
        
 //Oppretter nytt kurs. (Kode, navn, studeipoeng og antall plasser) og legger det inn i programmet.
    { 
       
        case "1":

            Console.WriteLine("Skriv kurskode:");
            string kode = Console.ReadLine();

            Console.WriteLine("Skriv kursnavn:");
            string navn = Console.ReadLine();

            Console.WriteLine("Studiepoeng:");
            int studiepoeng;
            while (!int.TryParse(Console.ReadLine(), out studiepoeng))
            {
                Console.WriteLine("Ugyldig tall. Skriv inn et gyldig antall studiepoeng:");
            }
            
            Console.WriteLine("Maks antall plasser:");
            int maks;
            while (!int.TryParse(Console.ReadLine(), out maks))
            {
                Console.WriteLine("Ugyldig tall. Skriv inn et gyldig maksantall:");
            }
            var nyttKurs = new Kurs();
            nyttKurs.Kode = kode;
            nyttKurs.Navn = navn;
            nyttKurs.Studiepoeng = studiepoeng;
            nyttKurs.MaksPlasser = maks;

            kursListe.Add(nyttKurs);

            Console.WriteLine("Kurs opprettet!");

            break;
        
        //Melde studenter av eller på kurs
        case "2":

            Console.WriteLine("1: Meld på student");
            Console.WriteLine("2: Meld av student");
            string valg2 = Console.ReadLine();

            Console.WriteLine("Velg kurs:");

            for (int teller = 0; teller < kursListe.Count; teller++)
            {
                Console.WriteLine(teller + ": " + kursListe[teller].Navn);
            }

            int kursValg;
            Console.WriteLine("Skriv nummeret til kurset:");
            while (!int.TryParse(Console.ReadLine(), out kursValg) || kursValg < 0 || kursValg >= kursListe.Count)
            {
                Console.WriteLine("Ugyldig valg. Skriv et gyldig kursnummer:");
            }

            Console.WriteLine("Velg student:");

            for (int teller = 0; teller < studenter.Count; teller++)
            {
                Console.WriteLine(teller + ": " + studenter[teller].Navn);
            }

            int studentValg;
            Console.WriteLine("Skriv nummeret til studenten:");
            while (!int.TryParse(Console.ReadLine(), out studentValg) || studentValg < 0 || studentValg >= studenter.Count)
            {
                Console.WriteLine("Ugyldig valg. Skriv et gyldig studentnummer:");
            }


            if (valg2 == "1")
            {
                kursListe[kursValg].MeldPåStudent(studenter[studentValg]);
                Console.WriteLine("Student meldt på!");
            }
            else if (valg2 == "2")
            {
                kursListe[kursValg].MeldAvStudent(studenter[studentValg]);
                Console.WriteLine("Student meldt av!");
            } 
            else
            {
                Console.WriteLine("Ugyldig valg.");
            }
            
            break;

        //Programmet går gjennom alle kurs og skriver ut kursnavn og de studentene som er påmeldt        
        case "3":
            
            Console.WriteLine("Liste kurs og studenter");

            foreach (var kurs in kursListe)
            {
                Console.WriteLine("Kurs: " + kurs.Navn);

                foreach (var student in kurs.Studenter)
                {
                    Console.WriteLine(" - " + student.Navn);
                }
            }

            break;
       
        //Skriver inn kurskode eller kursnavn og viser kurs dersom de finnes
        case "4":

            Console.WriteLine("Skriv kurskode eller navn:");
            string kursSøk = Console.ReadLine();

            foreach (var kurs in kursListe)
            {
                if (kurs.Kode.Contains(kursSøk) || kurs.Navn.Contains(kursSøk))
                {
                    Console.WriteLine("Kurs funnet:");
                    Console.WriteLine(kurs.Kode + " - " + kurs.Navn);
                }
            }

            break;

        //Brukeren skriver inn tittel eller forfatter. Programmet søker i bøker og viser dersom det matcher.
        case "5":

            Console.WriteLine("Skriv boktittel eller forfatter:");
            string bokSøk = Console.ReadLine();

            foreach (var bok in bøker)
            {
                if (bok.Tittel.Contains(bokSøk) || bok.Forfatter.Contains(bokSøk))
                {
                    Console.WriteLine("Bok funnet:");
                    Console.WriteLine(bok.Tittel + " - " + bok.Forfatter);
                }
                Console.WriteLine("Aktive lån:");

                foreach (var lån in lånListe)
                {
                    if (lån.Bok == bok && lån.Aktiv)
                    {
                        Console.WriteLine(lån.Låner.Navn);
                    }
                }

                Console.WriteLine("Returnert:");

                foreach (var lån in lånListe)
                {
                    if (lån.Bok == bok && !lån.Aktiv)
                    {
                        Console.WriteLine(lån.Låner.Navn);
                    }
                }
            }

            break;
            
        //Skriver inn boktittel og navn på låner. Programmet finner riktig bok, sjekker om det finnes eksemplarer igjen
        //Oppretter nytt lån objekt og reduserer antall tilgjengelige bøker
        
        case "6":

            Console.WriteLine("Skriv boktittel:");
            string lånSøk = Console.ReadLine();

            Console.WriteLine("Ditt Navn:");
            string lånerNavn = Console.ReadLine();

            foreach (var bok in bøker)
            {
                if (bok.Tittel.Contains(lånSøk))
                {
                    if (bok.Antall > 0)
                    {
                        foreach (var bruker in brukere)
                        {
                            if (bruker.Navn.Contains(lånerNavn))
                            {
                                var lån = new Lån();
                                lån.Bok = bok;
                                lån.Låner = bruker;

                                lånListe.Add(lån);

                                bok.Antall--;

                                Console.WriteLine("Bok lånt av " + bruker.Navn);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ingen eksemplarer tilgjengelig.");
                    }
                }
            }

            break;    
        
        //Skriver inn boktittel og programmet øker antallet med 1.
        case "7":

            Console.WriteLine("Skriv boktittel:");
            string returnSøk = Console.ReadLine();

            foreach (var lån in lånListe)
            {
                if (lån.Bok.Tittel.Contains(returnSøk) && lån.Aktiv)
                {
                    lån.Aktiv = false;
                    lån.Bok.Antall++;

                    Console.WriteLine("Bok returnert av " + lån.Låner.Navn);
                }
            }

            break;
        
        //Skriver inn ny informajon om bok, og programmet lager et nytt Bok objekt.
        case "8":

            Console.WriteLine("Bok ID:");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Ugyldig tall. Skriv inn en gyldig bok-ID:");
            }

            Console.WriteLine("Tittel:");
            string tittel = Console.ReadLine();

            Console.WriteLine("Forfatter:");
            string forfatter = Console.ReadLine();

            Console.WriteLine("År:");
            int år;
            while (!int.TryParse(Console.ReadLine(), out år))
            {
                Console.WriteLine("Ugyldig tall. Skriv inn et gyldig årstall:");
            }

            Console.WriteLine("Antall eksemplarer:");
            int antall;
            while (!int.TryParse(Console.ReadLine(), out antall))
            {
                Console.WriteLine("Ugyldig tall. Skriv inn et gyldig antall:");
            }

            var nyBok = new Bok();
            nyBok.BokId = id;
            nyBok.Tittel = tittel;
            nyBok.Forfatter = forfatter;
            nyBok.År = år;
            nyBok.Antall = antall;

            bøker.Add(nyBok);

            Console.WriteLine("Bok registrert!");

            break;
        
        //kjør = false, stopper while løkka og avslutter programmet.
        case "0":
            kjør = false;
            break;

        default:
            Console.WriteLine("Ugyldig valg");
           
            break;
    }
}