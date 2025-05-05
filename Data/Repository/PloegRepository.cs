
using System.Numerics;

namespace ITC2Wedstrijd.Data
{
    public class PloegRepository : BaseRepository, IPloegRepository
    {
        public IEnumerable<Ploeg> PloegOphalen()
        {
            // De juiste volgorde is belangrijk!!
            // Eerst categorie, dan club en dan sport
            string sql = @"SELECT P.*, C.*, CL.*, S.* 
                            FROM Ploeg P
                            INNER JOIN Categorie C ON P.categorieid = C.id
                            INNER JOIN Club CL ON P.clubid = CL.id
                            INNER JOIN Sport S ON P.sportid = S.id
                            Order by P.naam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var debugVar = db.Query<Ploeg, Categorie, Club, Sport, Ploeg>(
                sql,
                // Eerst categorie, dan club en dan sport
                (Ploeg, Categorie, Club, Sport) =>
                {
                    Ploeg.Categorie = Categorie;
                    Ploeg.Club = Club;
                    Ploeg.Sport = Sport;
                    return Ploeg;
               // Eerst categorieid, dan clubid en dan sportid
                }, splitOn: "id");
                // De debugVar is enkel toegevoegd om een breakpunt te kunnen zetten
                // en de inhoud van de variabele te kunnen bekijken.
                return debugVar;

            }
        }

        public bool ToevoegenPloeg(Ploeg ploeg)
        {
               string sql = @"INSERT INTO Ploeg (naam, categorieid, clubid, sportid)
                  VALUES (@naam, @categorieid, @clubid, @sportid)";

               var parameters = new
               {
                   naam = ploeg.Naam,
                   categorieid = ploeg.Categorie.Id,
                   clubid = ploeg.Club.Id,
                   sportid = ploeg.Sport.Id
               };

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql, parameters);

               return affectedRows == 1;
            }

        public bool VerwijderenPloeg(int id)
        {
                string sql = @"DELETE FROM SpelerPloeg WHERE ploegid = @id;
                                DELETE FROM Ploeg WHERE id = @id";

                 using IDbConnection db = new SqlConnection(ConnectionString);
                 var affectedRows = db.Execute(sql, new { id });

                 return affectedRows >= 1;

        }

        public bool WijzigenPloeg(Ploeg ploeg)
        {
               string sql = @"UPDATE Ploeg
                              SET naam = @naam,
                                  categorieid = @categorieid,
                                  clubid = @clubid,
                                  sportid = @sportid
                              WHERE id = @id";

               var parameters = new
               {
                   id = ploeg.Id,
                   naam = ploeg.Naam,
                   categorieid = ploeg.CategorieId,
                   clubid = ploeg.ClubId,
                   sportid = ploeg.SportId
               };

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql, parameters);

               return affectedRows == 1;
        }

        public IEnumerable<Ploeg> PloegenOphalenMetSpelers()
        {
            string sql = @"SELECT *
                           FROM Ploeg P
                           INNER JOIN SpelerPloeg SP ON P.id = SP.ploegid
                           INNER JOIN Speler S ON SP.spelerid = S.id 
                           ORDER BY P.naam, S.naam;";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var ploegen = db.Query<Ploeg, SpelerPloeg, Speler, Ploeg>(
                    sql,
                    (ploeg, spelerPloeg, speler) =>
                    {
                        speler.Ploeg = ploeg;
                        ploeg.Spelers = new List<Speler>() { speler };
                        return ploeg;
                    }
                );

                return GroepeerPloegen(ploegen);
            }
        }

        private static ICollection<Ploeg> GroepeerPloegen(IEnumerable<Ploeg> ploegen)
        {
            var gegroepeerd = ploegen.GroupBy(p => p.Id);
            return gegroepeerd.Select(g =>
            {
                var ploeg = g.First();
                ploeg.Spelers = g.Select(p => p.Spelers.Single()).ToList();
                return ploeg;
            }).ToList();
        }
    }
}