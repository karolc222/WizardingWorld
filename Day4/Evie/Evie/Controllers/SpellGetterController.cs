using Microsoft.AspNetCore.Mvc;
using Evie.Services;
using Evie.Controllers;


namespace Evie.Controllers
{
    [ApiController]
    [Route("[controller]")] //"/Spells"
    public class SpellGetterController : ControllerBase
    {

        private readonly SpellsService _spellService;

        public SpellGetterController(SpellsService spellService)
        {
            _spellService = spellService; 
        }

        [HttpGet]
        public ActionResult GetAllSpells()
        {
            var spells = _spellService.GetAllSpells();
            return Ok(spells);
        }
        }
    }

