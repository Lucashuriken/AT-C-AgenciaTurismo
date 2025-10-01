// Models/Destino.cs
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class Destino
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Cidade é obrigatória")]
        [StringLength(100)]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "País é obrigatório")]
        [StringLength(100)]
        public string Pais { get; set; }

        [StringLength(500)]
        public string? Descricao { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation Property - Relacionamento N:M com PacoteTuristico
        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new List<PacoteTuristico>();
    }
}