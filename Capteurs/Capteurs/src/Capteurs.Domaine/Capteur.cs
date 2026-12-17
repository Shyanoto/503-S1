
namespace Capteurs.Domaine;

public class Capteur
{
    private readonly List<Releve> _releves = new();

    public string Id { get; }

    public IReadOnlyList<Releve> Releves => _releves.AsReadOnly();

    public Capteur(string id, string nom, string unite,
        double valeurMin, double valeurMax, int intervalle)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException();

        Id = id.Trim().ToUpperInvariant();
    }
}
