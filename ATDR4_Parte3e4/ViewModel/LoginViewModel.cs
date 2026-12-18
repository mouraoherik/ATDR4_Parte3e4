using System.ComponentModel.DataAnnotations;

namespace ATDR4_Parte3e4.ViewModel;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o Usuario")]
    [Display(Name = "Usuario")]
    public string Usuario { get; set; }
    
    [Required(ErrorMessage = "Informe a Senha")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; }
    
    public string? ReturnUrl { get; set; }
    
}