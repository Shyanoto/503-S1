namespace Capteurs.Domaine;

public class Capteur
{
    public string Id { get; }

    public Capteur(string id, string nom, string unite,
        double valeurMin, double valeurMax, int intervalle)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("L'identifiant est obligatoire.");

        Id = id.Trim().ToUpperInvariant();
    }
}