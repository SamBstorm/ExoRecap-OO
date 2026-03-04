using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal class ClownFish : FishEater
    {
        public ClownFish(string name, bool isFemale) : base(name, isFemale)
        {
        }

        protected override void Reproduce()
        {
            Fish partner = ChoosePartner();
            if (partner is null) return;
            if (!(partner is ClownFish)) return;
            if (partner.IsFemale == IsFemale) return;
            partner.IsBusy = true;
            ClownFish baby = new ClownFish($"{Name}'s baby", RNG.Next(2) == 1);
            Environement.AddFish(baby);
        }
    }
}
