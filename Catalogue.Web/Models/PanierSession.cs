using System.Text.Json;
using Catalogue.Data.Models;

namespace Catalogue.Web.Models
{
    public static class PanierSession
    {
        private const string Cle = "Panier";

        public static List<LignePanier> Lire(ISession session)
        {
            var contenu = session.GetString(Cle);
            return contenu == null
                ? new List<LignePanier>()
                : JsonSerializer.Deserialize<List<LignePanier>>(contenu) ?? new List<LignePanier>();
        }

        public static void Enregistrer(ISession session, List<LignePanier> panier)
        {
            if (panier.Count == 0)
            {
                session.Remove(Cle);
            }
            else
            {
                session.SetString(Cle, JsonSerializer.Serialize(panier));
            }
        }
    }
}
