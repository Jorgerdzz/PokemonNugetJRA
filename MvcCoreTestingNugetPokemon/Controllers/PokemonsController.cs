using Microsoft.AspNetCore.Mvc;
using PokemonNugetJRA.Repositories;
using PokemonNugetJRA.Models;
using System.Linq.Expressions;

namespace MvcCoreTestingNugetPokemon.Controllers
{
    public class PokemonsController : Controller
    {
        private RepositoryPokemon repo;

        public PokemonsController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<Pokemon> pokemons = this.repo.GetPokemons();
            return View(pokemons);
        }

        public IActionResult FindPokemonByName()
        {
            return View();
        }

        [HttpPost]
        public IActionResult FindPokemonByName(string name)
        {
            Pokemon pokemon = this.repo.SearchByName(name);
            return View(pokemon);
        }
    }
}
