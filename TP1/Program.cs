// See https://aka.ms/new-console-template for more information

using CoursSupDeVinci;

String path = @"C:\Users\Cam\Desktop\SDV\B2\C#\TP1\donnees_perso 1.csv";

Dictionary<int,Person> persons = new Dictionary<int, Person>(); 

List<Person> lesEleves = new List<Person>();
var lignes = File.ReadAllLines(path);



for (int i = 1; i < lignes.Length; i++)
{
    String line = lignes[i];
    Person person = new Person();
    
    person.Lastname = line.Split(',')[1];
    person.Firstname = line.Split(',')[2];
    person.Size = Int32.Parse(line.Split(',')[5]);
    persons.Add(int.Parse(line.Split(',')[0]), person);
    
    List<String> details = line.Split(',')[4].Split(';').ToList(); 
    person.AdressDetails = new Detail(details[0], int.Parse(details[1]), details[2]); //ici on recupere les adresses pour séléctionner uniquement 

    
    lesEleves.Add(person); // on ajoute ici les person qu'il y a dans la classe
    
}


#region Taille

double tailleMoyenne = persons.Average(person => person.Value.Size);
double tailleMoyenneMetre = Math.Floor(tailleMoyenne) / 100;

Dictionary<int, Person> tallerPersons = persons.Where(person => person.Value.Size > tailleMoyenne)
    .ToDictionary(person => person.Key, person => person.Value);
#endregion

#region TP classes Eleve

/*class CLASSE */

Console.WriteLine("Quelle est le nom de ta classe ?");
string nomDeLaClasse = Console.ReadLine();

Console.WriteLine("Quelle est le nom de ton Ecole ?");
string Ecole = Console.ReadLine();

Console.WriteLine("Quelle est  ton niveau scolaire ?");
string Niveau = Console.ReadLine();

Classe Classe1 = new Classe(nomDeLaClasse, Ecole, Niveau,lesEleves); // les eleves est une liste contenant des objects person 


Console.WriteLine($"Il y a {Classe1.eleves.Count} éléves en  {Classe1.nomClasse} a {Classe1.ecole}, leur niveau est  {Classe1.niveau} ");

#endregion


#region Quatrieme Exercice

/*Ecrie le nom de la personne la plus grande de la classe et donné sont nom + ca taille par audre de grandeur  */

foreach (var student in Classe1.eleves.OrderBy(student=>student.Size ))  // ici on a le format prenom nom taille en cm verification 
{
    if (student.Size > tailleMoyenne && student.AdressDetails.City == "Nantes" )
       Console.WriteLine($" {student.Firstname} -   {(student.Size/100.00):F2} m"); // format affichage :  First - Size
}

#endregion


