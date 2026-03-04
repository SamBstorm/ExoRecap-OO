using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal class Seaweed : Alive
    {
        public Seaweed(short pv = 10, short daysOld = 0) : base(pv, daysOld)
        {
        }

        protected override void Growing()
        {
            PV++;
        }

        protected override void Live()
        {
            if (PV >= PVMax) Reproduce();
        }

        protected override void Reproduce()
        {
            PV = (short)(PV / 2);
            Environement.AddSeaweed(new Seaweed(PV));
        }
    }
}
