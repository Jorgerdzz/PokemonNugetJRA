using PokemonNugetJRA.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace PokemonNugetJRA.Repositories
{
    public class RepositoryPokemon
    {
        private XDocument document;

        public RepositoryPokemon()
        {
            string resourceName = "PokemonNugetJRA.pokemon.xml";
            Stream stream =
                this.GetType().Assembly
                .GetManifestResourceStream(resourceName);
            //EL FICHERO XML SE ALMACENA EN DOCUMENT MEDIANTE LOAD
            this.document = XDocument.Load(stream);
        }

        public List<Pokemon> GetPokemons()
        {
            var cards = from datos in this.document.Descendants("card")
                        select datos;

            List<Pokemon> pokemons = new List<Pokemon>();
            foreach (var tag in cards)
            {
                Pokemon p = new Pokemon();
                p.Nombre = (string)tag.Element("name");
                p.Puntos = (int?)tag.Element("prop")?.Element("pt") ?? 0;
                p.Tipo = (string)tag.Element("prop")?.Element("type");
                p.Rareza = (string)tag.Elements("set").Attributes("rarity").FirstOrDefault();
                p.Imagen = (string)tag.Elements("set").Attributes("picURL").FirstOrDefault();

                pokemons.Add(p);
            }
            return pokemons;
        }

        public Pokemon SearchByName(string name)
        {
            var cards = from datos in this.document.Descendants("card")
                        select datos;
            Pokemon p = new Pokemon();
            foreach (var tag in cards)
            {
                if (((string)tag.Element("name"))?.ToLower() == name.ToLower())
                {
                    p.Nombre = (string)tag.Element("name");
                    p.Puntos = (int?)tag.Element("prop")?.Element("pt") ?? 0;
                    p.Tipo = (string)tag.Element("prop")?.Element("type");

                    p.Rareza = (string)tag.Elements("set").Attributes("rarity").FirstOrDefault();
                    p.Imagen = (string)tag.Elements("set").Attributes("picURL").FirstOrDefault();
                }
            }
            return p;
        }

    }
}
