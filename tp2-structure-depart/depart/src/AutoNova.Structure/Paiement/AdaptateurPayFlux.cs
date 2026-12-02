using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        var montantCentime = (long)decimal.Round(montantEuros * 100m);

        int code;

        try
        {
            code = payFlux.Debit(moyen, montantCentime, "EUR");

            return code switch
            {
                0  => new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"),
                51 => new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"),
                _  => new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})")
            };
        } catch (PayFluxException)
        {
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }
    }
}
