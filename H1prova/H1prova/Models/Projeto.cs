using System.ComponentModel.DataAnnotations;

namespace H1prova.Models











{
    public class Projeto
    {
        #region Propriedades
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Nome do projeto é obrigatório")]
        [MinLength(3, ErrorMessage = "Nome do projeto deve ter ao menos 3 caracteres")]
        [MaxLength(50, ErrorMessage = "Nome do projeto deve ter no máximo 50 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Turma é obrigatória")]
        [Range(1, 8, ErrorMessage = "Turma deve ser entre 1 e 8")]
        public int Turma { get; set; }

        [Required(ErrorMessage = "Descrição é obrigatória")]
        [MaxLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "Número do projeto é obrigatório")]
        [Range(10, 99, ErrorMessage = "Número do projeto deve ser entre 10 e 99")]
        public int NumeroProjeto { get; set; }
        #endregion
    }
}
