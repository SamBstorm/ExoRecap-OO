using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharquarium.Models
{
    internal abstract class Alive
    {
        protected static Random RNG = new Random();
        private short _pv;
        private short _pvMax;
        private short _daysOld;
        private short _daysOldMax;
        private bool _isBusy;


        private Aquarium _environement;

        public virtual short PV { 
            get { return _pv; }
            protected set { 
                _pv = (short)((value > 0) ? value : 0);
                if (_pv == 0) this.OnDeath?.Invoke(this);
            }
        }
        public short PVMax { get { return _pvMax; } }
        public short DaysOld { 
            get { return _daysOld; }
            private set {
                _daysOld = value;
                if (value >= _daysOldMax) PV = 0;
            }
        }
        public short DaysOldMax { get { return _daysOldMax; } }

        public bool IsAlive { get { return PV > 0; } }

        public bool IsBusy
        {
            get { return _isBusy; }
            set { _isBusy = value; }
        }
        internal Aquarium Environement
        {
            get { return _environement; }
            set { _environement = value; }
        }

        public event Action<Alive> OnDeath;

        public Alive( short pv = 10, short daysOld = 0, short pvMax = 10, short daysOldMax = 20)
        {
            _isBusy = false;
            _pvMax = pvMax;
            _pv = pv;
            _daysOldMax = daysOldMax;
            _daysOld = daysOld;
        }

        protected abstract void Live();
        protected abstract void Reproduce();
        public void BeOlder()
        {
            DaysOld ++;
            Growing();
            if(!IsBusy) Live();
            IsBusy = false;
        }

        protected abstract void Growing();

        public void BeHurt(short damage)
        {
            PV -= damage;
        }
    }
}
