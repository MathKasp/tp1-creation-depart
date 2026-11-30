using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur
public abstract class Conseiller
{
    protected abstract IFinancement CreerFinancement();
    
    public Proposition Proposer(string Client, decimal montantTtc)
    {
        var financement = CreerFinancement();
        return new Proposition(Client, financement.Nom, financement.DureeMois, financement.Mensualite(montantTtc), financement.CoutTotal(montantTtc));
    };
}

// Partie A.2 : les créateurs concrets
public class ConseillerParticulier : Conseiller
{
    public override IFinancement CreerFinancement() 
    {
        return new PaiementComptant(); 
    }
}

#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class ConseillerSociete(IParametresVente parametres) : Conseiller
#pragma warning restore CS9113
{
    public override IFinancement CreerFinancement() 
    {
        return new CreditClassique( decimal tauxAnnuel, string dureeMois); 
    }
}


// Partie A.3
public class ConseillerLoa : Conseiller
{
    public override IFinancement CreerFinancement() 
    {
        return new LocationAvecOptionAchat(); 
    }
}

