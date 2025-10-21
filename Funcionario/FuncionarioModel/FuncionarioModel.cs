namespace FuncionarioModel;
public class FuncionarioModel
{
    public string? Id { get; set; }
    public required string Nome { get; set; }
    public required string Partido { get; set; }
    public int Idade { get; set; }
    public FuncionarioModel()
    {
        Id = Guid.NewGuid().ToString();
    }
}