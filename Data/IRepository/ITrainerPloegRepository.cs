

namespace ITC2Wedstrijd.Data.IRepository
{
    internal interface ITrainerPloegRepository
    {
        public IEnumerable<Trainer> BeschikbareTrainerOphalen(Ploeg ploeg);

        public IEnumerable<Trainer> TrainerInPloegOphalen(Ploeg ploeg);

        public bool TrainerInPloegPlaatsen(Trainer trainer, Ploeg ploeg);
        public bool TrainerUitPloegHalen(Trainer trainer, Ploeg ploeg);
    }
}
