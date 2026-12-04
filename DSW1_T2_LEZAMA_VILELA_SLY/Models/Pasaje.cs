namespace DSW1_T2_LEZAMA_VILELA_SLY.Models;

public class Pasaje
{
    public int id_pasaje { get; set; }
    public DateTime fecha_compra { get; set; }
    public decimal precio_pagado { get; set; }
    public string estado { get; set; } = string.Empty;
    public int id_pasajero { get; set; }
    public string? nompasajero { get; set; }
    public int id_vuelo { get; set; }
    public string? ruta { get; set; }
    public string? aerolinea { get; set; }
    public DateTime? fecha_salida { get; set; }
}