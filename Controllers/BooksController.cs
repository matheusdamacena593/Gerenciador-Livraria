using Livraria.Communication.Requests;
using Livraria.Communication.Responses;
using Livraria.Entities;
using Livraria.Entities.Enuns;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private static readonly List<Book> _livros = new();
        private static int _nextId = 1;

        [HttpGet("{id}")]
        public IActionResult Get([FromRoute] int id)
        {
            var response = new ReturnResponse<Book>();

            try
            {

                var book = _livros.FirstOrDefault(l => l.Id == id);

                if (book == null)
                {
                    response.Success = false;
                    response.Message = "Livro não encontrado.";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Livro encontrado.";
                response.Data = book;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Não foi possivel buscar o livro.";
                return StatusCode(500, response);
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] BookRequest request)
        {
            var response = new ReturnResponse<Book>();

            try
            {
                var validationResult = ValidateBookRequest(request);
                if (validationResult != null)
                    return validationResult;

                var book = new Book
                {
                    Id = _nextId,
                    Title = request.Title,
                    Author = request.Author,
                    Genre = request.Genre,
                    Price = request.Price,
                    Stock = request.Stock
                };

                _nextId++;
                _livros.Add(book);

                response.Success = true;
                response.Message = "Livro cadastrado.";
                response.Data = book;
                return Created(string.Empty, response);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Não foi possivel cadastrar o livro.";
                return StatusCode(500, response);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(
            [FromRoute] int id,
            [FromBody] BookRequest request)
        {
            var response = new ReturnResponse<Book>();

            try
            {
                var book = _livros.FirstOrDefault(l => l.Id == id);

                if (book == null)
                {
                    response.Success = false;
                    response.Message = "Livro não encontrado.";
                    return NotFound(response);
                }

                var validationResult = ValidateBookRequest(request, id);
                if (validationResult != null)
                    return validationResult;

                book.Title = request.Title;
                book.Author = request.Author;
                book.Genre = request.Genre;
                book.Price = request.Price;
                book.Stock = request.Stock;
                book.UpdatedAt = DateTime.UtcNow;

                response.Success = true;
                response.Message = "Livro atualizado.";
                response.Data = book;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Não foi possivel atualizar o livro.";
                return StatusCode(500, response);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var response = new ReturnResponse<Book>();

            try
            {
                var book = _livros.FirstOrDefault(l => l.Id == id);

                if (book == null)
                {
                    response.Success = false;
                    response.Message = "Livro não encontrado.";
                    return NotFound(response);
                }

                _livros.Remove(book);

                return NoContent();
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Não foi possivel deletar o livro.";
                return StatusCode(500, response);
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_livros.ToList());
        }

        private IActionResult? ValidateBookRequest(BookRequest request, int? id = null)
        {
            var response = new ReturnResponse<Book>();

            if (request == null)
            {
                response.Success = false;
                response.Message = "Requisição inválida.";
                return BadRequest(response);
            }


            if (string.IsNullOrWhiteSpace(request.Title))
            {
                response.Success = false;
                response.Message = "O título é obrigatório.";
                return BadRequest(response);
            }

            if (string.IsNullOrWhiteSpace(request.Author))
            {
                response.Success = false;
                response.Message = "O autor é obrigatório.";
                return BadRequest(response);
            }

            if (request.Price < 0)
            {
                response.Success = false;
                response.Message = "O preço não pode ser negativo.";
                return BadRequest(response);
            }

            if (request.Stock < 0)
            {
                response.Success = false;
                response.Message = "O estoque não pode ser negativo.";
                return BadRequest(response);
            }

            if (!Enum.IsDefined(typeof(GenreEnum), request.Genre))
            {
                response.Success = false;
                response.Message = "O gênero informado é inválido.";
                return BadRequest(response);
            }

            bool bookExists = id != null
                ? _livros.Any(l =>
                    l.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase) &&
                    l.Author.Equals(request.Author, StringComparison.OrdinalIgnoreCase) &&
                    l.Id != id)
                : _livros.Any(l =>
                    l.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase) &&
                    l.Author.Equals(request.Author, StringComparison.OrdinalIgnoreCase));

            if (bookExists)
            {
                response.Success = false;
                response.Message = "Já existe um livro com este título e autor.";
                return Conflict(response);
            }

            return null;
        }
    }
}
