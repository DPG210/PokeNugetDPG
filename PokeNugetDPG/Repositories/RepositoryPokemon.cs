using PokeNugetDPG.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace PokeNugetDPG.Repositories
{
    public class RepositoryPokemon
    {
        private XDocument document;

        public RepositoryPokemon()
        {
            string resourceName = "PokeNugetDPG.pokemon.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);

            // Medida de seguridad: Si el stream es nulo, el archivo no se encontró
            if (stream == null)
            {
                throw new Exception($"No se pudo encontrar el recurso incrustado: {resourceName}. Verifica las propiedades del archivo XML.");
            }

            this.document = XDocument.Load(stream);
        }

        public List<Pokemon> GetPokemons()
        {
            var consulta = from datos in this.document.Descendants("card")
                           select datos;

            List<Pokemon> pokemones = new List<Pokemon>();

            foreach (var tag in consulta)
            {
                Pokemon pok = new Pokemon();

                // 1. SOLUCIÓN AL ERROR DE OBJETO NULO: Inicializar la propiedad anidada
                pok.Propiedades = new PropiedadesPokemon();

                // 2. SOLUCIÓN AL ERROR DE LECTURA: Usar casteo (string) en lugar de .Value
                pok.Name = (string)tag.Element("name");

                // 3. SOLUCIÓN A LA JERARQUÍA XML: Los datos están dentro de <prop>
                var propTag = tag.Element("prop");
                if (propTag != null)
                {
                    pok.Propiedades.Color = (string)propTag.Element("colors");
                    pok.Propiedades.Evolves_From = (string)propTag.Element("Evolves_From");
                    pok.Propiedades.Evalves_To = (string)propTag.Element("Evolves_To");
                    pok.Propiedades.Maintype = (string)propTag.Element("maintype");
                    pok.Propiedades.Puntos = (int?)propTag.Element("pt") ?? 0;
                    pok.Propiedades.Type = (string)propTag.Element("type");
                    /*
                     pok.Type= tag.Elemt("prop").Element("type").Value; 
                    pok.Rarity= tag.Elemt("set").Element(0).Attribute("rarity").Value;
                     */
                }

                var nodoRareza = tag.Elements("set").FirstOrDefault(s => s.Attribute("rarity") != null);
                if (nodoRareza != null)
                {
                    pok.Rarity = (string)nodoRareza.Attribute("rarity");
                }

                var nodoImagen = tag.Elements("set").FirstOrDefault(s => s.Attribute("picURL") != null);
                if (nodoImagen != null)
                {
                    pok.Imagen = (string)nodoImagen.Attribute("picURL");
                }

                pokemones.Add(pok);
            }

            return pokemones;
        }
    }
}
