using System.ComponentModel.DataAnnotations;

namespace TechChallenge.Models;

public class AlunoEquipe
{
    [Range(0, int.MaxValue, ErrorMessage = "Selecione um aluno válido")]
    public int AlunoId { get; set; }

    public Aluno? Aluno { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Selecione uma equipe válida")]
    public int EquipeId { get; set; }

    public Equipe? Equipe { get; set; }

    [Required(ErrorMessage = "A data de entrada é obrigatória")]
    [DataType(DataType.Date)]
    public DateTime DataEntrada { get; set; } = DateTime.Now;
}