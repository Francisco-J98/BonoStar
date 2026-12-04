using System;

namespace Bonostar.Dominio;

/// <summary>
/// Reglas inmutables de un sorteo. Para la Quiniela los campos numéricos son 0
/// y las reglas viven en <see cref="ReglasQuiniela"/>.
/// </summary>
/// <param name="AbreviaturaComplemento">Prefijo corto usado al formatear (p. ej. "R" para reintegro).</param>
public readonly record struct ReglasSorteo(
    TipoSorteo Tipo,
    FormatoSorteo Formato,
    string Nombre,
    string Descripcion,
    string RutaIcono,
    int CantidadNumeros,
    int NumeroMinimo,
    int NumeroMaximo,
    int CantidadComplementos,
    int ComplementoMinimo,
    int ComplementoMaximo,
    string NombreComplemento,
    string AbreviaturaComplemento)
{
    /// <summary>Cuántos números distintos hay en el bombo principal.</summary>
    public int TotalNumeros => Formato == FormatoSorteo.Numerico ? NumeroMaximo - NumeroMinimo + 1 : 0;

    /// <summary>Cuántos valores distintos hay en el bombo de complementos.</summary>
    public int TotalComplementos => CantidadComplementos > 0 ? ComplementoMaximo - ComplementoMinimo + 1 : 0;

    /// <summary>Lanza si las reglas son incoherentes. Se llama una vez al construir el catálogo.</summary>
    public void Validar()
    {
        if (Formato != FormatoSorteo.Numerico)
            return;

        if (CantidadNumeros <= 0 || CantidadNumeros > TotalNumeros)
            throw new InvalidOperationException($"{Nombre}: cantidad de números fuera de rango.");

        if (CantidadComplementos < 0 || CantidadComplementos > TotalComplementos)
            throw new InvalidOperationException($"{Nombre}: cantidad de complementos fuera de rango.");
    }
}

/// <summary>Reglas fijas de La Quiniela: 14 partidos 1/X/2 y el Pleno al 15 por goles.</summary>
public static class ReglasQuiniela
{
    public const int Partidos = 14;
    public const int Signos = 3;
    public const int OpcionesGolesPleno = 4;
}
