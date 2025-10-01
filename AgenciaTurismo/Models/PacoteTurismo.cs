// Models/PacoteTuristico.cs
using System.ComponentModel.DataAnnotations;
namespace AgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Título é obrigatório")]
        [MinLength(3, ErrorMessage = "Título deve ter pelo menos 3 caracteres")]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Data de início é obrigatória")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }

        [Required(ErrorMessage = "Capacidade máxima é obrigatória")]
        [Range(1, 1000, ErrorMessage = "Capacidade deve estar entre 1 e 1000")]
        public int CapacidadeMaxima { get; set; }

        [Required(ErrorMessage = "Preço é obrigatório")]
        [Range(0.01, 1000000, ErrorMessage = "Preço deve ser maior que zero")]
        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        [StringLength(1000)]
        public string? Descricao { get; set; }

        public int DuracaoDias { get; set; } = 1;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation Properties
        public List<Destino> Destinos { get; set; } = new List<Destino>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        // Propriedades calculadas (não vão para o banco)
        public int VagasDisponiveis => CapacidadeMaxima - Reservas.Count(r => !r.IsDeleted);
        public bool TemVagasDisponiveis => VagasDisponiveis > 0;
        public bool EstaDisponivel => DataInicio > DateTime.Now && TemVagasDisponiveis;
    }
}