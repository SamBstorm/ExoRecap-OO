using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal abstract class Fish : Alive
    {
        private string _name;
        private bool _isFemale;

        public string Name { get { return _name; } }
        public bool IsFemale { get {  return _isFemale; } }

        public Fish(string name, bool isFemale, short pv = 10, short daysOld = 0) : base(pv, daysOld)
        {
            _name = name;
            _isFemale = isFemale;
        }
        protected override void Live()
        {
            if (PV <= 5) Eat();
            else Reproduce();
        }

        public abstract void Eat();

        protected abstract Alive ChooseMeal();
        protected Fish ChoosePartner() {
            if (Environement is null || Environement.Fishes.Length <= 0) return null;
            Fish partner;
            do
            {
                int index = RNG.Next(Environement.Fishes.Length);
                partner = Environement.Fishes[index];
            } while (partner == this);
            return partner;
        }

        protected override void Growing()
        {
            PV--;
        }
    }
}
