using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetroTrafficRacer.Models
{
    public class OwnedCar
    {
        public int PlayerProfileId { get; set; }
        public virtual PlayerProfile PlayerProfile { get; set; }

        public int CarId { get; set; }
        public virtual Car Car { get; set; }
    }


}
