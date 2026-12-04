using System;
using System.Globalization;
using Bonostar.Dominio;
using Bonostar.UI;
using Godot;

namespace Bonostar;

/// <summary>
/// Funciones compartidas de la aplicación. Toda lógica que se repita en más de un sitio vive aquí.
/// Ningún método reserva memoria en rutas de animación (se llaman decenas de veces por segundo).
/// Las regiones de aleatoriedad y formateo no tocan el motor y se pueden probar fuera de Godot.
/// </summary>
public static class Utilidades
{
    /// <summary>Por encima de este tamaño de bombo el buffer temporal va al heap en lugar de a la pila.</summary>
    private const int MaximoBomboEnPila = 256;

    /// <summary>Longitud máxima de cualquier combinación formateada.</summary>
    private const int LongitudMaximaTexto = 96;

    private const string SeparadorNumeros = " ";
    private const string SeparadorBloques = "  ";
    private const int TamanoGrupoQuiniela = 7;
    private const string PrefijoPleno = "P15 ";
    private const string FormatoDosCifras = "D2";
    private const string FormatoUnaCifra = "D1";

    private static readonly string[] TextosSignos = ["1", "X", "2"];
    private static readonly string[] TextosGoles = ["0", "1", "2", "M"];

    #region Aleatoriedad

    /// <summary>
    /// Fisher–Yates parcial: rellena <paramref name="destino"/> con valores distintos de [minimo, maximo].
    /// Sin asignaciones en el heap para bombos de hasta 256 valores.
    /// </summary>
    public static void MuestrearSinRepeticion(Span<int> destino, int minimo, int maximo, Random rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        int total = maximo - minimo + 1;
        ArgumentOutOfRangeException.ThrowIfLessThan(total, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(destino.Length, total);

        Span<int> bombo = total <= MaximoBomboEnPila ? stackalloc int[total] : new int[total];
        for (int i = 0; i < total; i++)
            bombo[i] = minimo + i;

        int restantes = total;
        for (int i = 0; i < destino.Length; i++)
        {
            int indice = rng.Next(restantes);
            destino[i] = bombo[indice];
            bombo[indice] = bombo[--restantes];
        }
    }

    #endregion

    #region Formateo

    /// <summary>Texto de un signo de la Quiniela sin reservar memoria.</summary>
    public static string Texto(SignoQuiniela signo) => TextosSignos[(int)signo];

    /// <summary>Texto de los goles del Pleno al 15 sin reservar memoria.</summary>
    public static string Texto(GolesPleno goles) => TextosGoles[(int)goles];

    /// <summary>Ejemplo: "03 12 25 31 40 47  R 5" o "04 18 22 37 50  E 03 11".</summary>
    public static string FormatearCombinacion(in ReglasSorteo reglas, ReadOnlySpan<int> numeros, ReadOnlySpan<int> complementos)
    {
        Span<char> buffer = stackalloc char[LongitudMaximaTexto];
        int pos = 0;

        EscribirSerie(buffer, ref pos, numeros, FormatoDosCifras);

        if (!complementos.IsEmpty)
        {
            Escribir(buffer, ref pos, SeparadorBloques);
            Escribir(buffer, ref pos, reglas.AbreviaturaComplemento);
            Escribir(buffer, ref pos, SeparadorNumeros);
            EscribirSerie(buffer, ref pos, complementos, reglas.ComplementoMaximo < 10 ? FormatoUnaCifra : FormatoDosCifras);
        }

        return new string(buffer[..pos]);
    }

    /// <summary>Ejemplo: "1X21X21 1X212X1  P15 2-M".</summary>
    public static string FormatearQuiniela(ReadOnlySpan<SignoQuiniela> signos, GolesPleno golesLocal, GolesPleno golesVisitante)
    {
        Span<char> buffer = stackalloc char[LongitudMaximaTexto];
        int pos = 0;

        for (int i = 0; i < signos.Length; i++)
        {
            if (i > 0 && i % TamanoGrupoQuiniela == 0)
                Escribir(buffer, ref pos, SeparadorNumeros);

            Escribir(buffer, ref pos, Texto(signos[i]));
        }

        Escribir(buffer, ref pos, SeparadorBloques);
        Escribir(buffer, ref pos, PrefijoPleno);
        Escribir(buffer, ref pos, Texto(golesLocal));
        Escribir(buffer, ref pos, "-");
        Escribir(buffer, ref pos, Texto(golesVisitante));

        return new string(buffer[..pos]);
    }

    private static void EscribirSerie(Span<char> buffer, ref int pos, ReadOnlySpan<int> valores, string formato)
    {
        for (int i = 0; i < valores.Length; i++)
        {
            if (i > 0)
                Escribir(buffer, ref pos, SeparadorNumeros);

            valores[i].TryFormat(buffer[pos..], out int escritos, formato, CultureInfo.InvariantCulture);
            pos += escritos;
        }
    }

    private static void Escribir(Span<char> buffer, ref int pos, ReadOnlySpan<char> texto)
    {
        texto.CopyTo(buffer[pos..]);
        pos += texto.Length;
    }

    #endregion

    #region Layout

    /// <summary>
    /// Mayor lado de casilla cuadrada que cabe en un área, medido en "unidades de casilla".
    /// El llamador descuenta antes los píxeles fijos (títulos, separaciones).
    /// </summary>
    public static float LadoQueCabe(float ancho, float alto, float unidadesAncho, float unidadesAlto, float minimo, float maximo)
    {
        if (unidadesAncho <= 0f || unidadesAlto <= 0f)
            return minimo;

        float lado = MathF.Min(ancho / unidadesAncho, alto / unidadesAlto);
        return MathF.Floor(Math.Clamp(lado, minimo, maximo));
    }

    /// <summary>Fija tamaño mínimo y tamaño de fuente proporcional en un control.</summary>
    public static void AplicarTamano(Control control, Vector2 tamano, float proporcionFuente)
    {
        control.CustomMinimumSize = tamano;
        control.AddThemeFontSizeOverride(Estilos.PropiedadTamanoFuente, Math.Max(1, (int)(tamano.Y * proporcionFuente)));
    }

    /// <summary>Separación horizontal y vertical de un <see cref="GridContainer"/>.</summary>
    public static void AplicarSeparacion(GridContainer grid, int separacionH, int separacionV)
    {
        grid.AddThemeConstantOverride(Estilos.PropiedadSeparacionH, separacionH);
        grid.AddThemeConstantOverride(Estilos.PropiedadSeparacionV, separacionV);
    }

    /// <summary>Separación entre hijos de un <see cref="BoxContainer"/>.</summary>
    public static void AplicarSeparacion(BoxContainer caja, int separacion)
        => caja.AddThemeConstantOverride(Estilos.PropiedadSeparacion, separacion);

    #endregion

    #region Construcción de nodos

    /// <summary>Etiqueta con estilo del Theme.</summary>
    public static Label CrearEtiqueta(StringName variacion, string texto, HorizontalAlignment alineacion = HorizontalAlignment.Left)
        => new()
        {
            Text = texto,
            ThemeTypeVariation = variacion,
            HorizontalAlignment = alineacion,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };

    /// <summary>Casilla visual (número, estrella o signo): una sola etiqueta centrada con su StyleBox.</summary>
    public static Label CrearCasilla(StringName variacion, string texto)
        => CrearEtiqueta(variacion, texto, HorizontalAlignment.Center);

    /// <summary>Contenedor vertical centrado que se ajusta al contenido.</summary>
    public static VBoxContainer CrearColumnaCentrada(int separacion)
    {
        var columna = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        };
        AplicarSeparacion(columna, separacion);
        return columna;
    }

    /// <summary>Marca o desmarca una casilla cambiando solo su variación de Theme (sin asignaciones).</summary>
    public static void Marcar(Control casilla, bool activa, StringName variacionActiva, StringName variacionInactiva)
        => casilla.ThemeTypeVariation = activa ? variacionActiva : variacionInactiva;

    /// <summary>Ocupa todo el rectángulo del padre (útil para hijos de un <see cref="Control"/> plano).</summary>
    public static void OcuparTodo(Control control)
        => control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

    #endregion
}
