
using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.Data
{
    public class WedstrijdRepository : BaseRepository, IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> OphalenWedstrijdenMetPloegen()
        {
            var sql = @"SELECT *
                        FROM Wedstrijd W 
                        JOIN Ploeg P1 ON W.ploeg1id = P1.id
                        JOIN Ploeg P2 ON W.ploeg2id = P2.id
                        ORDER BY W.datum DESC;";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                return db.Query<Wedstrijd, Ploeg, Ploeg, Wedstrijd>(
                    sql,
                    (wedstrijd, ploeg1, ploeg2) =>
                    {
                        wedstrijd.Ploeg1 = ploeg1;
                        wedstrijd.Ploeg2 = ploeg2;
                        return wedstrijd;
                    }).ToList();
            }
        }

        public bool ToevoegenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"INSERT INTO Wedstrijd (ploeg1id, ploeg2id, datum, uitslagploeg1, uitslagploeg2)
                  VALUES (@ploeg1id, @ploeg2id, @datum, @uitslagploeg1, @uitslagploeg2)";

            var parameters = new
            {
                ploeg1id = wedstrijd.Ploeg1.Id,
                ploeg2id = wedstrijd.Ploeg2.Id,
                datum = wedstrijd.Datum,
                uitslagploeg1 = wedstrijd.UitslagPloeg1,
                uitslagploeg2 = wedstrijd.UitslagPloeg2
            };

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, parameters);

            return affectedRows == 1;
        }

        public bool VerwijderenWedstrijd(int id)
        {
            string sql = @"DELETE FROM Wedstrijd WHERE id = @id;";

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, new { id });

            return affectedRows == 1;

        }

        public bool WijzigenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"UPDATE Wedstrijd
                              SET ploeg1id = @ploeg1id, 
                                  ploeg2id = @ploeg2id, 
                                  datum = @datum, 
                                  uitslagploeg1 = @uitslagploeg1, 
                                  uitslagploeg2 = @uitslagploeg2
                              WHERE id = @id";

            var parameters = new
            {
                id = wedstrijd.Id,
                ploeg1id = wedstrijd.Ploeg1.Id,
                ploeg2id = wedstrijd.Ploeg2.Id,
                datum = wedstrijd.Datum,
                uitslagploeg1 = wedstrijd.UitslagPloeg1,
                uitslagploeg2 = wedstrijd.UitslagPloeg2
            };

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, parameters);

            return affectedRows == 1;

        }
    }
}
