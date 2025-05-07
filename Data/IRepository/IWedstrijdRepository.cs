using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.Data.IRepository
{
    interface IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> OphalenWedstrijdenMetPloegen();
        public bool ToevoegenWedstrijd(Wedstrijd wedstrijd);
        public bool VerwijderenWedstrijd(int id);
        public bool WijzigenWedstrijd(Wedstrijd wedstrijd);
        
    }
}
