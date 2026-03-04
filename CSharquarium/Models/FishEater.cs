using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal abstract class FishEater : Fish
    {
        public FishEater(string name, bool isFemale) : base(name, isFemale)
        {
        }

        public override void Eat()
        {
            Fish meal = (Fish)ChooseMeal();
            if (meal is null) return;
            meal.IsBusy = true;
            this.PV += 5;
            meal.BeHurt(4);
        }

        protected override Alive ChooseMeal()
        {
            if (Environement is null || Environement.Fishes.Length <= 0) return null;
            Fish meal;
            do
            {
                int index = RNG.Next(Environement.Fishes.Length);
                meal = Environement.Fishes[index];
            } while (meal == this);
            return meal;
        }
    }
}
