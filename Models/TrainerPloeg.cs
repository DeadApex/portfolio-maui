
namespace ITC2Wedstrijd.Models
{
    public class TrainerPloeg
    {
        public int Id { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public int PloegId { get; set; }
        public Ploeg Ploeg { get; set; }
    }
}
