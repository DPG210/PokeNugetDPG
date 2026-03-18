using System;
using System.Collections.Generic;
using System.Text;

namespace PokeNugetDPG.Models
{
    public class Pokemon
    {
        public string Name { get; set; }
        public PropiedadesPokemon Propiedades { get; set; }
        public string Rarity { get; set; }
        public string Imagen { get; set; }
    }
}
