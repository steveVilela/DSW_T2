using System.Data;
using Microsoft.Data.SqlClient;
using DSW1_T2_LEZAMA_VILELA_SLY.Models;

namespace DSW1_T2_LEZAMA_VILELA_SLY.Data;

public class PasajesRepositorio
{
    private readonly string _cadena;

    public PasajesRepositorio(IConfiguration config)
    {
        _cadena = config.GetConnectionString("cn")!;
    }

    public List<Pasaje> ListarPasajes()
    {
        var lista = new List<Pasaje>();
        using var cn = new SqlConnection(_cadena);
        using var cmd = new SqlCommand("usp_ListarPasajes", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cn.Open();

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Pasaje
            {
                id_pasaje = Convert.ToInt32(dr["id_pasaje"]),
                fecha_compra = Convert.ToDateTime(dr["fecha_compra"]),
                precio_pagado = Convert.ToDecimal(dr["precio_pagado"]),
                estado = dr["estado"].ToString()!,
                id_pasajero = Convert.ToInt32(dr["id_pasajero"]),
                nompasajero = dr["nompasajero"].ToString(),
                id_vuelo = Convert.ToInt32(dr["id_vuelo"]),
                ruta = dr["ruta"].ToString(),
                aerolinea = dr["aerolinea"].ToString(),
                fecha_salida = Convert.ToDateTime(dr["fecha_salida"])
            });
        }
        return lista;
    }

    public List<Pasajero> ListarPasajeros()
    {
        var lista = new List<Pasajero>();
        using var cn = new SqlConnection(_cadena);
        using var cmd = new SqlCommand("usp_ListarPasajeros", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cn.Open();

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Pasajero
            {
                id_pasajero = Convert.ToInt32(dr["id_pasajero"]),
                nompasajero = dr["nompasajero"].ToString()!,
                documento = dr["documento"].ToString()!,
                telefono = dr["telefono"] == DBNull.Value ? null : dr["telefono"].ToString(),
                correo = dr["correo"] == DBNull.Value ? null : dr["correo"].ToString()
            });
        }
        return lista;
    }

    public Pasaje? ObtenerPasaje(int id)
    {
        Pasaje? item = null;
        using var cn = new SqlConnection(_cadena);
        using var cmd = new SqlCommand("usp_ObtenerPasaje", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_pasaje", id);
        cn.Open();

        using var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            item = new Pasaje
            {
                id_pasaje = Convert.ToInt32(dr["id_pasaje"]),
                fecha_compra = Convert.ToDateTime(dr["fecha_compra"]),
                precio_pagado = Convert.ToDecimal(dr["precio_pagado"]),
                estado = dr["estado"].ToString()!,
                id_pasajero = Convert.ToInt32(dr["id_pasajero"]),
                nompasajero = dr["nompasajero"].ToString(),
                id_vuelo = Convert.ToInt32(dr["id_vuelo"]),
                ruta = dr["ruta"].ToString(),
                aerolinea = dr["aerolinea"].ToString(),
                fecha_salida = Convert.ToDateTime(dr["fecha_salida"])
            };
        }
        return item;
    }

    public string ActualizarPasaje(Pasaje p)
    {
        using var cn = new SqlConnection(_cadena);
        using var cmd = new SqlCommand("usp_ActualizarPasaje", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_pasaje", p.id_pasaje);
        cmd.Parameters.AddWithValue("@id_pasajero", p.id_pasajero);
        cmd.Parameters.AddWithValue("@id_vuelo", p.id_vuelo);
        cmd.Parameters.AddWithValue("@fecha_compra", p.fecha_compra);
        cmd.Parameters.AddWithValue("@precio_pagado", p.precio_pagado);
        cmd.Parameters.AddWithValue("@estado", p.estado);
        cn.Open();

        int filas = cmd.ExecuteNonQuery();
        return filas > 0
            ? $"Pasaje #{p.id_pasaje} actualizado correctamente."
            : $"No se encontró el pasaje #{p.id_pasaje}.";
    }
}