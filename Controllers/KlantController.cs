using KlantAPI.Data;
using KlantAPI.Dtos;
using KlantAPI.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KlantController : ControllerBase
    {
        //private static readonly List<Klant> klanten = new()
        //{
        //new Klant { Id = 1, Naam = "Lodewijk", Email = "lodewijk@test.nl", Leeftijd = 20 },
        //new Klant { Id = 2, Naam = "Marie-Claire", Email = "mariclaire@test.nl", Leeftijd = 25 },
        //new Klant { Id = 3, Naam = "Jan", Email = "jan@test.nl", Leeftijd = 30 }
        //};

        private readonly AppDbContext _context;

        public KlantController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KlantDto>>> GetKlanten()
        {
            var klanten = await _context.Klanten.Select(k => new KlantDto
            {
                Id = k.Id,
                Naam = k.Naam,
            }).ToListAsync();

            if (klanten == null)
            {
                return NotFound();
            }

            return Ok(klanten);
        }

        // klant op basis van ID
        [HttpGet("{id}")]
        public async Task<ActionResult<KlantDetailDto>> GetKlantById(int id)
        {
            var klant = await _context.Klanten
                .Include(k => k.Bestellingen)
                .Where(k => k.Id == id)
                .Select(k => new KlantDetailDto
                {
                    Id = k.Id,
                    Naam = k.Naam,
                    Bestellingen = k.Bestellingen.Select(b => new BestellingDto
                    {
                        Id = b.Id,
                        Omschrijving = b.Omschrijving,
                        Bedrag = b.Bedrag,
                    }).ToList()
                })
                .SingleOrDefaultAsync();

            if (klant == null)
            {
                return NotFound();
            }

            return Ok(klant);
        }

        [HttpPost]
        public async Task<ActionResult<KlantDto>> CreateKlant([FromBody] KlantCreateDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nextId = _context.Klanten.Any() ? _context.Klanten.Max(k => k.Id) + 1 : 1;

            var klant = new Klant
            {
                Id = nextId,
                Naam = dto.Naam,
                Email = dto.Email,
                Leeftijd = dto.Leeftijd
            };

            if (klant == null)
            {
                return NotFound();
            }

            _context.Klanten.Add(klant);
            await _context.SaveChangesAsync();

            var result = new KlantDto
            {
                Id = klant.Id,
                Naam = klant.Naam
            };

            return CreatedAtAction(nameof(GetKlantById), new { id = klant.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateKlant(int id, [FromBody] KlantUpdateDto dto)
        {
            var klant = _context.Klanten.FirstOrDefault(k => k.Id == id);

            if (klant == null)
            {
                return NotFound();
            }

            klant.Naam = dto.Naam;
            klant.Email = dto.Email;
            klant.Leeftijd = dto.Leeftijd;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<KlantDeleteDto>> DeleteKlant(int id)
        {
            var klant = await _context.Klanten.FirstOrDefaultAsync(k => k.Id == id);

            if (klant == null)
            {
                return NotFound();
            }

            _context.Klanten.Remove(klant);
            await _context.SaveChangesAsync();

            var result = new KlantDeleteDto
            {
                Id = klant.Id,
                Naam = klant.Naam
            };

            return Ok(result);
        }
    }
}
