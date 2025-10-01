// Data/AgenciaTurismoContext.cs
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Data
{
    public class AgenciaTurismoContext : DbContext
    {
        // Construtor que recebe as options
        public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }

        // DbSets - representa cada tabela do banco
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destino> Destinos { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

       //PARTE 3.10 - Modelagem e Relacionamentos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

       
            // CONFIGURAÇÃO DA ENTIDADE CLIENTE
             
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id); // Define chave primária
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telefone).HasMaxLength(20);

                // Índice único no email para performance e garantir unicidade
                entity.HasIndex(e => e.Email).IsUnique();

                // RELACIONAMENTO 1:N com Reserva
                entity.HasMany(e => e.Reservas)       // Cliente tem muitas Reservas
                    .WithOne(r => r.Cliente)          // Reserva tem um Cliente
                    .HasForeignKey(r => r.ClienteId)  // Chave estrangeira
                    .OnDelete(DeleteBehavior.Restrict); // Não permite deletar se tiver reservas
            });


            // CONFIGURAÇÃO DA ENTIDADE DESTINO

            modelBuilder.Entity<Destino>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Pais).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Descricao).HasMaxLength(500);
            });


            // CONFIGURAÇÃO DA ENTIDADE PACOTETURISTICO

            modelBuilder.Entity<PacoteTuristico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(e => e.DataInicio).IsRequired();
                entity.Property(e => e.CapacidadeMaxima).IsRequired();

                // Decimal precisa especificar precisão
                entity.Property(e => e.Preco).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Descricao).HasMaxLength(1000);

                // RELACIONAMENTO N:M com Destino (Muitos para Muitos)
                entity.HasMany(e => e.Destinos)
                    .WithMany(d => d.PacotesTuristicos)
                    .UsingEntity<Dictionary<string, object>>(
                        "PacoteDestinoRelacao",  // Nome da tabela de junção
                        j => j.HasOne<Destino>().WithMany().HasForeignKey("DestinoId"),
                        j => j.HasOne<PacoteTuristico>().WithMany().HasForeignKey("PacoteTuristicoId")
                    );

                // RELACIONAMENTO 1:N com Reserva
                entity.HasMany(e => e.Reservas)
                    .WithOne(r => r.PacoteTuristico)
                    .HasForeignKey(r => r.PacoteTuristicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // CONFIGURAÇÃO DA ENTIDADE RESERVA

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DataReserva).IsRequired();
                entity.Property(e => e.NumeroParticipantes).IsRequired();
                entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");

                // Índice composto para verificar duplicação
                entity.HasIndex(e => new { e.ClienteId, e.PacoteTuristicoId, e.DataReserva });
            });


            // PARTE 4.12 - QUERY FILTERS PARA SOFT DELETE

            // Estes filtros fazem com que queries normais não retornem registros deletados
            modelBuilder.Entity<Cliente>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Destino>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<PacoteTuristico>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Reserva>().HasQueryFilter(e => !e.IsDeleted);

            // Seed Data (dados iniciais para testes)
            SeedData(modelBuilder);
        }
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Inserir destinos iniciais
            modelBuilder.Entity<Destino>().HasData(
                new Destino { Id = 1, Cidade = "Rio de Janeiro", Pais = "Brasil", Descricao = "Cidade Maravilhosa" },
                new Destino { Id = 2, Cidade = "Paris", Pais = "França", Descricao = "Cidade Luz" },
                new Destino { Id = 3, Cidade = "Tóquio", Pais = "Japão", Descricao = "Metrópole Futurista" }
            );

            // Inserir pacotes turísticos iniciais
            modelBuilder.Entity<PacoteTuristico>().HasData(
                new PacoteTuristico
                {
                    Id = 1,
                    Titulo = "Rio de Janeiro Completo",
                    DataInicio = DateTime.Now.AddDays(30),
                    CapacidadeMaxima = 20,
                    Preco = 1500.00m,
                    DuracaoDias = 5,
                    Descricao = "Conheça as belezas do Rio"
                },
                new PacoteTuristico
                {
                    Id = 2,
                    Titulo = "Paris Romântica",
                    DataInicio = DateTime.Now.AddDays(60),
                    CapacidadeMaxima = 15,
                    Preco = 5000.00m,
                    DuracaoDias = 7,
                    Descricao = "A cidade do amor"
                }
            );

            // Inserir cliente inicial
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente
                {
                    Id = 1,
                    Nome = "João Silva",
                    Email = "joao@email.com",
                    Telefone = "(47) 99999-9999",
                    DataCadastro = DateTime.Now
                }
            );
        }
    }
}