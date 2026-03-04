using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal class Sole : WeedEater
    {
        public Sole(string name, bool isFemale) : base(name, isFemale)
        {
        }

        protected override void Reproduce()
        {
            Fish partner = ChoosePartner();
            if (partner is null) return;
            if (!(partner is Sole)) return;
            if (partner.IsFemale == IsFemale) return;
            partner.IsBusy = true;
            Sole baby = new Sole($"{Name}'s baby", RNG.Next(2) == 1);
            Environement.AddFish(baby);
        }
    }
}
