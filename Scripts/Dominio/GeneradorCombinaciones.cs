using System;

namespace Bonostar.Dominio;

/// <summary>
/// Genera combinaciones aleatorias sobre buffers que aporta el llamador:
/// no reserva memoria en el heap. Es puro y apto para cualquier hilo
/// siempre que cada hilo use su propio buffer (y <see cref="Random.Shared"/>, que es thread-safe).
/// </summary>
public static class GeneradorCombinaciones
{
    /// <summary>
    /// Rellena <paramref name="numeros"/> y <paramref name="complementos"/> con una combinación válida,
    /// ambos ordenados de menor a mayor.
    /// </summary>
    /// <param name="numeros">Debe medir exactamente <see cref="ReglasSorteo.CantidadNumeros"/>.</param>
    /// <param name="complementos">Debe medir exactamente <see cref="ReglasSorteo.CantidadComplementos"/>.</param>
    public static void GenerarNumerica(in ReglasSorteo reglas, Span<int> numeros, Span<int> complementos, Random rng)
    {
        if (reglas.Formato != FormatoSorteo.Numerico)
            throw new ArgumentException($"{reglas.Nombre} no es un sorteo numérico.", nameof(reglas));

        if (numeros.Length != reglas.CantidadNumeros || complementos.Length != reglas.CantidadComplementos)
            throw new ArgumentException("El tamaño de los buffers no coincide con las reglas del sorteo.");

        Utilidades.MuestrearSinRepeticion(numeros, reglas.NumeroMinimo, reglas.NumeroMaximo, rng);
        numeros.Sort();

        if (complementos.IsEmpty)
            return;

        Utilidades.MuestrearSinRepeticion(complementos, reglas.ComplementoMinimo, reglas.ComplementoMaximo, rng);
        complementos.Sort();
    }

    /// <summary>Rellena los 14 signos y los goles del Pleno al 15.</summary>
    public static void GenerarQuiniela(Span<SignoQuiniela> signos, out GolesPleno golesLocal, out GolesPleno golesVisitante, Random rng)
    {
        if (signos.Length != ReglasQuiniela.Partidos)
            throw new ArgumentException($"Se esperaban {ReglasQuiniela.Partidos} partidos.", nameof(signos));

        for (int i = 0; i < signos.Length; i++)
            signos[i] = (SignoQuiniela)rng.Next(ReglasQuiniela.Signos);

        golesLocal = (GolesPleno)rng.Next(ReglasQuiniela.OpcionesGolesPleno);
        golesVisitante = (GolesPleno)rng.Next(ReglasQuiniela.OpcionesGolesPleno);
    }
}
