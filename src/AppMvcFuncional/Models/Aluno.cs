using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppMvcFuncional.Models
{
    public class Aluno
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [StringLength(30, MinimumLength =2, ErrorMessage ="O campo {0} precisa ter entre {1} e {2} caracteres")]
        public string? Nome { get; set; }

        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [DataType(DataType.DateTime, ErrorMessage ="O campo {0} precisa ser uma data válida")]
        [Display(Name ="Data de Nascimento")]
        public DateTime DataNascimento { get; set; }


        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [StringLength(60, ErrorMessage ="O campo {0} precisa ter no maximo {1} caracteres")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "O campo {0} está em formato invalido")]
        public string? Email { get; set; }

        //[Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [Display(Name ="Confirme o email")]
        [Compare("Email", ErrorMessage ="Os email informados nao sao identicos")]
        [NotMapped]
        public string? EmailConfirmacao { get; set; }

        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [Range(1, 5, ErrorMessage ="O campo {0} precisa ser entre {1} e {2}")]
        public int Avaliacao { get; set; }

        public bool Ativo { get; set; }
    }
}
