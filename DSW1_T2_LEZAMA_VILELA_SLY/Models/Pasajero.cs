namespace DSW1_T2_LEZAMA_VILELA_SLY.Models;

public class Pasajero
{
    public int id_pasajero { get; set; }
    public string nompasajero { get; set; } = string.Empty;
    public string documento { get; set; } = string.Empty;
    public string? telefono { get; set; }
    public string? correo { get; set; }
}