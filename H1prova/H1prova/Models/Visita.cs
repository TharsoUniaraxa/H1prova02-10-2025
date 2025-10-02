using System.ComponentModel.DataAnnotations;

namespace H1prova.Models











{
    public class Visita
    {
        #region Propriedades
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "RA é obrigatório")]
        public string RAAluno { get; set; }

        [Required(ErrorMessage = "Data da visita é obrigatório")]
        public DateTime DataVisita { get; set; }

        [Required(ErrorMessage = "Número do projeto é obrigatório")]
        [Range(10, 99, ErrorMessage = "Número deve ser entre 10 e 99")]
        public int NumeroProjeto { get; set; }

        [Required(ErrorMessage = "Nota é obrigatória")]
        [Range(0, 5, ErrorMessage = "Nota deve ser entre 0 e 5")]
        public int Nota { get; set; }
        #endregion
    }
}
