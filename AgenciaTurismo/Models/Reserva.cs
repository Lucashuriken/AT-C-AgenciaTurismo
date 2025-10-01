// Models/Reserva.cs
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int PacoteTuristicoId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DataReserva { get; set; } = DateTime.Now;

        [Required]
        [Range(1, 50, ErrorMessage = "Número de participantes deve estar entre 1 e 50")]
        public int NumeroParticipantes { get; set; } = 1;

        [DataType(DataType.Currency)]
        public decimal ValorTotal { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation Properties
        public Cliente Cliente { get; set; }
        public PacoteTuristico PacoteTuristico { get; set; }

        // PARTE 1.4 - Evento para Capacidade Atingida
        public static event EventHandler<CapacityReachedEventArgs>? CapacityReached;

        public void CheckCapacity(int totalReservas, int capacidadeMaxima)
        {
            if (totalReservas >= capacidadeMaxima)
            {
                OnCapacityReached(new CapacityReachedEventArgs
                {
                    PacoteTuristicoId = PacoteTuristicoId,
                    TotalReservas = totalReservas,
                    CapacidadeMaxima = capacidadeMaxima,
                    DataEvento = DateTime.Now
                });
            }
        }

        protected virtual void OnCapacityReached(CapacityReachedEventArgs e)
        {
            CapacityReached?.Invoke(this, e);
        }
    }

    // Classe para os argumentos do evento
    public class CapacityReachedEventArgs : EventArgs
    {
        public int PacoteTuristicoId { get; set; }
        public int TotalReservas { get; set; }
        public int CapacidadeMaxima { get; set; }
        public DateTime DataEvento { get; set; }
    }
}