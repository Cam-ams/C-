namespace CoursSupDeVinci;

public class Classe
{
    private string NomClasse;
    
    private string Ecole;
    
    private string Niveau;

    private List<Person> Eleves;

    public Classe(string nomClasse, string ecole, string niveau, List<Person> eleves)
    {
        NomClasse = nomClasse;
        Ecole = ecole;
        Niveau = niveau;
        Eleves = eleves;
    }

    public string nomClasse
    {
        get => NomClasse;
        set => NomClasse = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string ecole
    {
        get => Ecole;
        set => Ecole = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string niveau
    {
        get => Niveau;
        set => Niveau = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<Person> eleves
    {
        get => Eleves;
        set => Eleves = value ?? throw new ArgumentNullException(nameof(value));
    }
}