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

        //[Required(ErrorMessage ="O campo {0} é obrigatorio")]
        //[DataType(DataType.DateTime, ErrorMessage ="O campo {0} precisa ser uma data válida")]
        //[Display(Name ="Data de Nascimento")]
        //public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatorio")]
        [DataType(DataType.DateTime, ErrorMessage = "O campo {0} precisa ser uma data válida")]
        [Display(Name = "Data de Nascimento")]
        //[Range(typeof(DateTime), "01/01/1900", "31/12/9999", ErrorMessage = "Range Data Inválida!")]
        [CustomValidation(typeof(Aluno), nameof(ValidarDataNascimento))]
        public DateTime DataNascimento { get; set; }


        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [StringLength(60, ErrorMessage ="O campo {0} precisa ter no maximo {1} caracteres")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "O campo {0} está em formato inválido")]
        public string? Email { get; set; }

        //[Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [Display(Name ="Confirme o email")]
        [Compare("Email", ErrorMessage ="Os email informados não são identicos")]
        [NotMapped]
        public string? EmailConfirmacao { get; set; }

        [Required(ErrorMessage ="O campo {0} é obrigatorio")]
        [Range(1, 5, ErrorMessage ="O campo {0} precisa ser entre {1} e {2}")]
        public int Avaliacao { get; set; }

        public bool Ativo { get; set; }

        // Validação personalizada para data de nascimento
        public static ValidationResult? ValidarDataNascimento(DateTime data, ValidationContext context)
        {
            // Verifica se o ano tem 4 dígitos (1900-9999)
            if (data.Year < 1900 || data.Year > 9999)
            {
                return new ValidationResult("O ano deve ter 4 dígitos (1900-9999)");
            }

            // Verifica se a data não é futura
            if (data > DateTime.Now)
            {
                return new ValidationResult("A data de nascimento não pode ser futura");
            }

            // Verifica se a pessoa tem mais de 150 anos (opcional)
            if (data < DateTime.Now.AddYears(-150))
            {
                return new ValidationResult("Data de nascimento inválida");
            }

            return ValidationResult.Success;
        }
    }
}
