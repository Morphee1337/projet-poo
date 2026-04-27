using System.Threading.Channels;

class Etudiant
{
    private string nom;
    private string prenom;
    private Projet[] tabProjets = new Projet[20];
    private int nbProjets;

    public Etudiant(){}
    public void Init(string p_nom, string p_prenom)
    {
        this.nom = p_nom;
        this.prenom = p_prenom;
        nbProjets = 0;
    }

    public string GetNom()
    {
        return nom;
    }
    public string GetPrenom()
    {
        return prenom;
    }
    public int GetNbProjets()
    {
        return nbProjets;
    }
    public void AjouterProjet(Projet p_leProjet)
    {
        if (nbProjets < tabProjets.Length)
        {
            tabProjets[nbProjets] = p_leProjet;
            nbProjets++;
        }
        else
        {
            Console.WriteLine("Tableau plein !");
        }
    }
    public double GetMoyenne()
    {
        double somme = 0;

        for (int i = 0; i < nbProjets; i++)
        {
            somme += tabProjets[i].GetNote();
        }

        return somme / nbProjets;
    }
    public Projet MeilleurProjet()
    {
        Projet meilleur = tabProjets[0];

        for (int i = 1; i < nbProjets; i++)
        {
            if (tabProjets[i].GetNote() > meilleur.GetNote())
            {
                meilleur = tabProjets[i];
            }
        }
        return meilleur;
    }
}