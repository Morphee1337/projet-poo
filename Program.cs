namespace DEVOIR_POO;

class Program
{
    static void Main(string[] args)
    {
        Etudiant etu= new Etudiant();
        etu.Init("Martinez","Jean");

        Projet projet1 = new Projet();
        projet1.Init("Gestion des étudiants", 17.5);

        etu.AjouterProjet(projet1);

        Console.WriteLine($"Étudiant : {etu.GetPrenom()} {etu.GetNom()}");
        Console.WriteLine($"Nombre de projets : {etu.GetNbProjets()}");

        Projet meilleur = etu.MeilleurProjet();
        Console.WriteLine($"Meilleur projet : {meilleur.GetLibelle()} ({meilleur.GetNote()})");

        Console.WriteLine($"Moyenne : {etu.GetMoyenne()}");

    }
}
