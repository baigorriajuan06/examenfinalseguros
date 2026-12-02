namespace AccesoDatos.Entidades;

public class Poliza
{
    public int Id { get; set; }
    public long Numero { get; set; }
    public decimal MontoAsegurado { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
}
