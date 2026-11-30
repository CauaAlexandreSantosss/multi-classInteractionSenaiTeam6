using Microsoft.AspNetCore.Mvc;
using SENAIFlix.API.DTOs;

namespace SENAIFlix.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MoviesController : ControllerBase
{
    // MOCK: troque pela consulta ao banco (via Service/Repository) quando o esquema estiver pronto.
    private static readonly List<MovieResponse> Mock = new()
    {
        new(1, "Interestelar", "Uma equipe explora o espaço.",
            "https://exemplo.com/poster.jpg", 2014, 169, "Ficção científica")
    };

    [HttpGet]
    public ActionResult<PagedResponse<MovieResponse>> GetAll()
        => Ok(new PagedResponse<MovieResponse>(Mock, Mock.Count));

    [HttpGet("{id:int}")]
    public ActionResult<MovieResponse> GetById(int id)
    {
        var movie = Mock.FirstOrDefault(m => m.Id == id);
        return movie is null ? NotFound() : Ok(movie);
    }
}
