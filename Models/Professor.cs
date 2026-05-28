namespace Academico.Models;

public class Professor : Pessoa
{
    public string Siape { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Titulacao { get; set; } = string.Empty;
    public string RegimeTrabalho { get; set; } = string.Empty;
}
