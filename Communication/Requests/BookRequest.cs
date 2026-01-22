using Livraria.Entities.Enuns;
using System.ComponentModel.DataAnnotations;

namespace Livraria.Communication.Requests
{
    public class BookRequest
    {
        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        public string Title { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        public string Author { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        public GenreEnum Genre { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        public int Stock { get; set; }
    }
}
