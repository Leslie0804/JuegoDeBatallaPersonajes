using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoDeBatallaPersonajes
{
    public class Guerrero : Personaje
    {
        public Guerrero() : base("Guerrero", 120, 15)
        {
        }
        public override int Atacar()
        {
            return Ataque + 5;
        }
    }
}
