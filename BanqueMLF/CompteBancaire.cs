namespace BanqueMLF;

public class CompteBancaire
{
    private readonly string? _nomClient;
    private bool _bloqué = false;

    private CompteBancaire() { }

    public CompteBancaire(string nomClient, double solde)
    {
        _nomClient = nomClient;
        Solde = solde;
    }

    public double Solde { get; private set; }

    public void Débiter(double montant)
    {
        if (_bloqué)
        {
            throw new Exception("Compte Bloqué");
        }

        ArgumentOutOfRangeException.ThrowIfGreaterThan(montant, other: Solde);
        if (montant < 0)
        {
            throw new ApplicationException("Le montant retiré doit être Positif");
        }

        Solde -= montant;
    }

    public void Créditer(double montant)
    {
        if (_bloqué)
        {
            throw new Exception("Compte Bloqué");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montant);
        Solde += montant;
    }

    public void Virement(CompteBancaire destinataire, double montant)
    {
        if (destinataire == null)
            throw new ArgumentNullException(nameof(destinataire));

        this.Débiter(montant);
        destinataire.Créditer(montant);
    }

    private void BloquerCompte() { _bloqué = true; }

    private void DébloquerCompte() { _bloqué = false; }
}
