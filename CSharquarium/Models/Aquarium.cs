using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal class Aquarium
    {
        private List<Fish> _fishes;
        private List<Seaweed> _seaweeds;

        public Fish[] Fishes { get { return _fishes?.ToArray() ?? new Fish[0]; } }
        public Seaweed[] Seaweeds { get { return _seaweeds?.ToArray() ?? new Seaweed[0]; } }

        public event Action OnNewTurn;

        public Aquarium()
        {
            _fishes = new List<Fish>();
            _seaweeds = new List<Seaweed>();
        }

        public void AddFish(Fish fish)
        {
            if(fish is null) throw new ArgumentNullException(nameof(fish));
            _fishes.Add(fish);
            fish.Environement = this;
            fish.OnDeath += Remove;
            OnNewTurn += fish.BeOlder;
        }

        private void Remove(Alive dead)
        {
            if (dead is Fish) RemoveFish((Fish)dead);
            else RemoveSeaweed((Seaweed)dead);
        }

        private void RemoveFish(Fish fish)
        {
            if(!_fishes.Contains(fish)) throw new ArgumentException(nameof(fish));
            _fishes.Remove(fish);
            fish.Environement = null;
            OnNewTurn -= fish.BeOlder;
            fish.OnDeath -= Remove;
        }

        public void AddSeaweed(Seaweed seaweed)
        {
            if(seaweed is null) throw new ArgumentNullException(nameof(seaweed));
            _seaweeds.Add(seaweed);
            seaweed.Environement = this;
            seaweed.OnDeath += (s) => RemoveSeaweed((Seaweed)s);
            OnNewTurn += seaweed.BeOlder;
        }

        public void AddSeaweed()
        {
            Seaweed seaweed = new Seaweed();
            AddSeaweed(seaweed);
        }
        private void RemoveSeaweed(Seaweed seaweed)
        {
            if (!_seaweeds.Contains(seaweed)) throw new ArgumentException(nameof(seaweed));
            _seaweeds.Remove(seaweed);
            seaweed.Environement = null;
            OnNewTurn -= seaweed.BeOlder;
            seaweed.OnDeath -= Remove;
        }

        public void PassTurn()
        {
            OnNewTurn?.Invoke();
        }

        public override string ToString()
        {
            string info = $@"Informations Aquarium
------------------------
Algues : {((_seaweeds.Count <= 0) ? "Aucune algue..." : "")}
";
            foreach (Seaweed seaweed in _seaweeds)
            {
                info += $"Algue\t({seaweed.PV}/{seaweed.PVMax}) de {seaweed.DaysOld} jours\n";
            }
            info += @$"Poissons :
{((_fishes.Count <= 0)?"Aucun poisson...":"")}";
            foreach (Fish fish in _fishes)
            {
                info += $"{fish.Name}\t({fish.PV}/{fish.PVMax})\t:\t{((fish.IsFemale)?"Femelle":"Male")} de {fish.DaysOld} jours\n";
            }
            return info;
        }
    }
}
