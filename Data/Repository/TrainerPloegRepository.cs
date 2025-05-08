
using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.Data.Repository
{
    public class TrainerPloegRepository : BaseRepository, ITrainerPloegRepository
    {
        public IEnumerable<Trainer> BeschikbareTrainerOphalen(Ploeg ploeg)
        {
            string sql = @"SELECT *
                           FROM Trainer
                           WHERE id NOT IN (SELECT trainerid FROM TrainerPloeg TP WHERE TP.ploegid = @ploegid)
                           Order by naam, voornaam;";

            var parameters = new
            {
                ploegid = ploeg.Id
            };

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Trainer = db.Query<Trainer>(sql, parameters);
                return Trainer;

            }
        }

        public IEnumerable<Trainer> TrainerInPloegOphalen(Ploeg ploeg)
        {
            string sql = @"SELECT *
                           FROM Trainer
                           WHERE id IN (SELECT trainerid FROM TrainerPloeg TP WHERE TP.ploegid = @ploegid)
                           Order by naam, voornaam;";

            var parameters = new
            {
                ploegid = ploeg.Id
            };

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Trainer = db.Query<Trainer>(sql, parameters);
                return Trainer;

            }
        }

        public bool TrainerInPloegPlaatsen(Trainer trainer, Ploeg ploeg)
        {
            string sql = @"INSERT INTO TrainerPloeg (trainerid, ploegid)
                           VALUES (@trainerid, @ploegid)";

            var parameters = new
            {
                trainerid = trainer.Id,
                ploegid = ploeg.Id
            };

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, parameters);

            return affectedRows == 1;
        }

        public bool TrainerUitPloegHalen(Trainer trainer, Ploeg ploeg)
        {
            string sql = @"DELETE FROM TrainerPloeg WHERE trainerid=@trainerid
                           AND ploegid=@ploegid";

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, new { trainerid = trainer.Id, ploegid = ploeg.Id });

            return affectedRows == 1;
        }
    }
}
