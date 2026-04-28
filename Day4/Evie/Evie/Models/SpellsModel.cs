using System.Text.Json;

namespace Evie.Models
{
    public class SpellsModel
    {
        public List<Spell> FetchSpells()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Spells.json");
            var json = File.ReadAllText(filePath);
            var spells = JsonSerializer.Deserialize<List<Spell>>(json);
            return spells;
        }
    }
}
