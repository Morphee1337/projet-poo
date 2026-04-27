using System;

public class Projet
{
    private string libelle;
    private double note;
    public Projet(){}
    public void Init(string p_libelle, double p_note)
    {
        this.libelle = p_libelle;
        this.note = p_note;
    }

    public string GetLibelle()
    {
        return libelle;
    }

    public double GetNote()
    {
        return note;
    }
}