using System.ComponentModel.DataAnnotations;

namespace TechChallenge;

public class RegisterViewModel
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    public string Email { get; set; }

    [Required(ErrorMessage = "A senha é obrigatória")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    public string Senha { get; set; }

    [Required(ErrorMessage = "A confirmação de senha é obrigatória")]
    [DataType(DataType.Password)]
    [Compare("Senha", ErrorMessage = "As senhas não conferem")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A confirmação deve ter entre 6 e 100 caracteres")]
    public string ConfirmarSenha { get; set; }

    [Required(ErrorMessage = "A função é obrigatória")]
    [StringLength(20, ErrorMessage = "A função deve ter no máximo 20 caracteres")]
    public string Role { get; set; } // Aluno ou Professor
}
