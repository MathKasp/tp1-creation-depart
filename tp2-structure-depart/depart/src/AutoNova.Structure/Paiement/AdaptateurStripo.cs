using System.Security.Cryptography.X509Certificates;
using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        var requequete = new ChargeRequest((double)montantEuros, moyen, "paiement");
        if (stripo.CreateCharge(requequete).Status == "succeeded")
        {
            return new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté");
        }
        else
        {
            return new ResultatPaiement(StatutPaiement.Refuse, "Paiement refusé (card_declined)");
        }
    }
}
