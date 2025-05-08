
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
    }
}
