using System;

namespace Bonostar.Dominio;

/// <summary>
/// Fuente única de verdad de los sorteos disponibles. Sin dependencias de la UI.
/// </summary>
public static class CatalogoSorteos
{
    private const string CarpetaIconos = "res://Graficos/iconos_sorteos/";

    private static readonly ReglasSorteo[] Sorteos =
    [
        new(TipoSorteo.Bonoloto, FormatoSorteo.Numerico, "Bonoloto",
            "6 números del 1 al 49 y reintegro del 0 al 9",
            CarpetaIconos + "icono_bonoloto.png",
            CantidadNumeros: 6, NumeroMinimo: 1, NumeroMaximo: 49,
            CantidadComplementos: 1, ComplementoMinimo: 0, ComplementoMaximo: 9,
            NombreComplemento: "Reintegro", AbreviaturaComplemento: "R"),

        new(TipoSorteo.Primitiva, FormatoSorteo.Numerico, "Primitiva",
            "6 números del 1 al 49 y reintegro del 0 al 9",
            CarpetaIconos + "icono_primitiva.png",
            CantidadNumeros: 6, NumeroMinimo: 1, NumeroMaximo: 49,
            CantidadComplementos: 1, ComplementoMinimo: 0, ComplementoMaximo: 9,
            NombreComplemento: "Reintegro", AbreviaturaComplemento: "R"),

        new(TipoSorteo.Euromillones, FormatoSorteo.Numerico, "Euromillones",
            "5 números del 1 al 50 y 2 estrellas del 1 al 12",
            CarpetaIconos + "icono_euromillones.png",
            CantidadNumeros: 5, NumeroMinimo: 1, NumeroMaximo: 50,
            CantidadComplementos: 2, ComplementoMinimo: 1, ComplementoMaximo: 12,
            NombreComplemento: "Estrellas", AbreviaturaComplemento: "E"),

        new(TipoSorteo.ElGordo, FormatoSorteo.Numerico, "El Gordo",
            "5 números del 1 al 54 y número clave del 0 al 9",
            CarpetaIconos + "icono_gordoprimitiva.png",
            CantidadNumeros: 5, NumeroMinimo: 1, NumeroMaximo: 54,
            CantidadComplementos: 1, ComplementoMinimo: 0, ComplementoMaximo: 9,
            NombreComplemento: "Número clave", AbreviaturaComplemento: "C"),

        new(TipoSorteo.Quiniela, FormatoSorteo.Quiniela, "La Quiniela",
            "14 partidos con 1, X o 2 y el Pleno al 15 por goles",
            CarpetaIconos + "icono_quiniela.png",
            CantidadNumeros: 0, NumeroMinimo: 0, NumeroMaximo: 0,
            CantidadComplementos: 0, ComplementoMinimo: 0, ComplementoMaximo: 0,
            NombreComplemento: "", AbreviaturaComplemento: ""),
    ];

    /// <summary>Mayor cantidad de números que se extraen en cualquier sorteo.</summary>
    public static int MaximoCantidadNumeros { get; }

    /// <summary>Mayor tamaño de bombo principal de cualquier sorteo.</summary>
    public static int MaximoTotalNumeros { get; }

    /// <summary>Mayor cantidad de complementos que se extraen en cualquier sorteo.</summary>
    public static int MaximoCantidadComplementos { get; }

    /// <summary>Mayor tamaño de bombo de complementos de cualquier sorteo.</summary>
    public static int MaximoTotalComplementos { get; }

    static CatalogoSorteos()
    {
        for (int i = 0; i < Sorteos.Length; i++)
        {
            ref readonly var reglas = ref Sorteos[i];

            if ((int)reglas.Tipo != i)
                throw new InvalidOperationException($"El catálogo no sigue el orden de {nameof(TipoSorteo)} en {reglas.Nombre}.");

            reglas.Validar();

            MaximoCantidadNumeros = Math.Max(MaximoCantidadNumeros, reglas.CantidadNumeros);
            MaximoTotalNumeros = Math.Max(MaximoTotalNumeros, reglas.TotalNumeros);
            MaximoCantidadComplementos = Math.Max(MaximoCantidadComplementos, reglas.CantidadComplementos);
            MaximoTotalComplementos = Math.Max(MaximoTotalComplementos, reglas.TotalComplementos);
        }
    }

    /// <summary>Todos los sorteos en el orden en que se muestran.</summary>
    public static ReadOnlySpan<ReglasSorteo> Todos => Sorteos;

    /// <summary>Reglas de un sorteo concreto, sin copias.</summary>
    public static ref readonly ReglasSorteo Obtener(TipoSorteo tipo) => ref Sorteos[(int)tipo];
}
