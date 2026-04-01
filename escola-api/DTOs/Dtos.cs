namespace EscolaApi.DTOs;

public class AlunoDTO
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string CPF { get; set; }
    public DateTime DataNascimento { get; set; }
    public string Telefone { get; set; }
}

public class AlunoResponseDTO
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; } 
    public string CPF { get; set; } 
    public DateTime DataNascimento { get; set; }
    public string Telefone { get; set; } 
    public DateTime DataCriacao { get; set; }
}

public class LoginDTO
{
    public string Email { get; set; }
    public string Senha { get; set; } 
}

public class RegisterDTO
{
    public string Nome { get; set; } 
    public string Email { get; set; } 
    public string Senha { get; set; } 
}

public class AuthResponseDTO
{
    public string Token { get; set; } 
    public string Nome { get; set; } 
    public string Email { get; set; } 
}
