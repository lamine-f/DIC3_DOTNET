using BanqueMLF;

namespace BanqueMLFTests;

[TestClass]
public sealed class CompteBancaireTests
{
    [TestMethod]
    public void VérifierDébitCompteCorrect()
    {
        // Arrange
        double soldeInitial = 500000;
        double montantDébit = 400000;
        double soldeAttendu = 100000;
        CompteBancaire compte = new CompteBancaire("Pr Ibrahima Fall", soldeInitial);

        // Act
        compte.Débiter(montantDébit);

        // Assert
        Assert.AreEqual(soldeAttendu, compte.Solde, delta: 0.001, message: "Compte débité incorrectement");
    }

    [TestMethod]
    public void DébiterMontantNégatifSoulèveApplicationException()
    {
        // Arrange
        const double soldeInitial = 500000;
        const double montantDébit = -400000;
        var cb = new CompteBancaire(nomClient: "Pr Ibrahima NGom", soldeInitial);

        // Act
        void Action() => cb.Débiter(montantDébit);

        // Assert
        var ex = Assert.Throws<ApplicationException>(Action);
        Assert.AreEqual("Le montant retiré doit être Positif", ex.Message);
    }

    [TestMethod]
    public void Débiter_MontantSupérieurAuSolde_LèveException()
    {
        // Arrange
        CompteBancaire compte = new CompteBancaire("Pr Ibrahima NGom", 100.0);

        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => compte.Débiter(150.0));
        Assert.IsNotNull(exception);
    }


    [TestMethod]
    public void Débiter_MontantNégatif_LèveException()
    {
        // Arrange
        CompteBancaire compte = new CompteBancaire("Client1", 100.0);

        // Act & Assert
        var exception = Assert.ThrowsExactly<ApplicationException>(() => compte.Débiter(-10.0));
        Assert.AreEqual("Le montant retiré doit être Positif", exception.Message);
    }

    [TestMethod]
    public void Créditer_MontantValide_AugmenteSolde()
    {
        // Arrange
        CompteBancaire compte = new CompteBancaire("Client1", 100.0);

        // Act
        compte.Créditer(50.0);

        // Assert
        Assert.AreEqual(150.0, compte.Solde);
    }

    [TestMethod]
    public void Créditer_MontantNégatif_LèveException()
    {
        // Arrange
        CompteBancaire compte = new CompteBancaire("Client1", 100.0);

        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => compte.Créditer(-10.0));
        Assert.IsNotNull(exception);
    }

    [TestMethod]
    public void Virement_MontantValide_TransfèreCorrectement()
    {
        // Arrange
        CompteBancaire source = new CompteBancaire("Client1", 100.0);
        CompteBancaire destinataire = new CompteBancaire("Client2", 50.0);

        // Act
        source.Virement(destinataire, 30.0);

        // Assert
        Assert.AreEqual(70.0, source.Solde);
        Assert.AreEqual(80.0, destinataire.Solde);
    }

    [TestMethod]
    public void Virement_MontantSupérieurAuSolde_LèveException()
    {
        // Arrange
        CompteBancaire source = new CompteBancaire("Client1", 100.0);
        CompteBancaire destinataire = new CompteBancaire("Client2", 50.0);

        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.Virement(destinataire, 150.0));
        Assert.IsNotNull(exception);
    }

    [TestMethod]
    public void Virement_DestinataireNull_LèveException()
    {
        // Arrange
        CompteBancaire source = new CompteBancaire("Client1", 100.0);

        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentNullException>(() => source.Virement(null!, 30.0));
        Assert.IsNotNull(exception);
    }
}
