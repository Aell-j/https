using Microsoft.AspNetCore.Mvc;
using MyCinemaAPI.Data;
using MyCinemaAPI.Models;

namespace MyFilmApi.Controllers
{
    [ApiController]
    [Route("call_api/films")]

    public class FilmController : Controller
    {
        private readonly DataBase db;
        public FilmController(DataBase DB)
        {
            db = DB;
        }

        [HttpGet("get")]
        public IActionResult GetAllFilms()
        {
            var films = db.GetAllFilms();
            return Ok(films);
        }


        [HttpGet("get/{id}")]
        public IActionResult GetByID(int id)
        {
           var film = db.GetFilmById(id);
            if (film == null)
            {
                return NotFound($"Фильм с ID : {id} , не нашёлся.");
            }
            return Ok(film);
        }

        [HttpPost("add")]
        public IActionResult Create([FromBody]Film newFilm)
        {
            if (newFilm == null)
                return BadRequest("Данные фильма не заполнены");

            db.AddFilm(newFilm);
            return Ok($"Фильм '{newFilm.Title}' добавлен!");
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateFilmById(int id, [FromBody] Film updatedFilm)
        {
            if (updatedFilm == null)
                return BadRequest("Данные фильма не заполнены");

            var film = db.GetFilmById(id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден");

            updatedFilm.Id = id;
            db.UpdateFilm(updatedFilm);
            return Ok($"Фильм с ID {id} обновлен!");
        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteFilmById(int id)
        {
            var film = db.GetFilmById(id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден");

            db.DeleteFilm(id);
            return Ok($"Фильм с ID {id} удален!");
        }
    }
}