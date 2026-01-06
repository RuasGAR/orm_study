using Dometrain.EFCore.API.Data;
using Dometrain.EFCore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dometrain.EFCore.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MoviesController : Controller
{

    public readonly MoviesContext _context;


    [HttpGet]
    [ProducesResponseType(typeof(List<Movie>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
       return Ok(await _context.Movies.ToListAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        // This method don't consider the case in which multiple movies have the same id (which should not happen if
        // the database is properly designed with primary keys).

        //var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);

        // Though for studying sake, we'll also see SingleOrDefaultAsync
        // This method will throw an exception if more than one element is found

        //var movie = await _context.Movies.SingleOrDefaultAsync(m => m.Id == id);

        // The third option is FindAsync, which is more efficient when searching by primary key, but
        // servers match from memory tracked entities first, before querying the database.

        var movie = await _context.Movies.FindAsync(id);
        // 5 MIN 

        return movie is null 
            ? NotFound() 
            : Ok(movie);
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] Movie movie)
    {
        throw new NotImplementedException();
    }
    
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Movie movie)
    {
        throw new NotImplementedException();
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove([FromRoute] int id)
    {
        throw new NotImplementedException();
    }
}