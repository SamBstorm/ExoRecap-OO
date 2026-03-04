using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal abstract class WeedEater : Fish
    {
        public WeedEater(string name, bool isFemale) : base(name, isFemale)
        {
        }

        public override void Eat()
        {
            Seaweed meal = (Seaweed)ChooseMeal();
            if (meal is null) return;
            meal.IsBusy = true;
            this.PV += 3;
            meal.BeHurt(2);
        }

        protected override Alive ChooseMeal()
        {
            if (Environement is null || Environement.Seaweeds.Length <= 0) return null;
            int index = RNG.Next(Environement.Seaweeds.Length);
            Seaweed meal = Environement.Seaweeds[index];
            return meal;
        }
    }
}
