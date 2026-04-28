using Evie.Models;
using Evie.Services;


namespace Evie.Services
{
    public class SpellsService
    {
        private readonly SpellsModel _spells;

        public SpellsService(SpellsModel spells)
        {
            _spells = spells;
        }

        public List<Spell> GetAllSpells()
        {
            return _spells.FetchSpells();
        }
    }
}
