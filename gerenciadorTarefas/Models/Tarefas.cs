using System.ComponentModel.DataAnnotations;

namespace gerenciadorTarefas.Models
{
    public class Tarefas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o título.")]
        [StringLength(120, ErrorMessage = "O título pode ter até 120 caracteres.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "A descrição pode ter até 1000 caracteres.")]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Prazo")]
        public DateTime? Prazo { get; set; }

        [Display(Name = "Criada em")]
        public DateTime CriadaEm { get; set; } = DateTime.Now;

        [Display(Name = "Concluída")]
        public bool Concluida { get; set; }

        public bool Atrasada(DateTime hoje) => !Concluida && Prazo.HasValue && Prazo.Value.Date < hoje.Date;
    }
}
