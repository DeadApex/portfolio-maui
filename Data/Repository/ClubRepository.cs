

namespace ITC2Wedstrijd.Data
{
    public class ClubRepository : BaseRepository, IClubRepository
    {
        public IEnumerable<Club> ClubOphalen()
        {
            string sql = @"SELECT * FROM Club Order By naam";
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Club = db.Query<Club>(sql).ToList();
                return Club;
            }
        }

        public bool ToevoegenClub(Club club)
        {
               string sql = @"INSERT INTO Club (naam) VALUES ('" + club.Naam + "')";

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql);

               return affectedRows == 1;
            }

        public bool VerwijderenClub(int id)
        {
                string sql = @"DELETE FROM Club WHERE id = @id";

                 using IDbConnection db = new SqlConnection(ConnectionString);
                 var affectedRows = db.Execute(sql, new { id });

                 return affectedRows == 1;
        }

        public bool WijzigenClub(Club club)
        {
               string sql = @"UPDATE Club
                              SET naam = '" + club.Naam + "' WHERE id = " + @club.Id;

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql);

               return affectedRows == 1;

        }

        public IEnumerable<Club> ClubsOphalenMetPloegen()
        {
            string sql = @"SELECT *
                           FROM Club C
                           JOIN Ploeg P ON C.id = P.clubid
                           ORDER BY C.naam;";

            using IDbConnection db = new SqlConnection(ConnectionString);
            var clubs = db.Query<Club, Ploeg, Club>(
                sql,
                (club, ploeg) =>
                {
                    ploeg.Club = club;
                    club.Ploegen = new List<Ploeg>() { ploeg };
                    return club;
                }
            );

            return GroepeerClubs(clubs);
        }

        private static ICollection<Club> GroepeerClubs(IEnumerable<Club> clubs)
        {
            var gegroepeerd = clubs.GroupBy(c => c.Id);
            return gegroepeerd.Select(g =>
            {
                var club = g.First();
                club.Ploegen = g.Select(k => k.Ploegen.Single()).ToList();
                return club;
            }).ToList();
        }
    }
}