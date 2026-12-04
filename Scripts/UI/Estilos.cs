using Godot;

namespace Bonostar.UI;

/// <summary>
/// Nombres de las variaciones de tipo definidas en res://Tema/TemaBonostar.tres.
/// Se cachean como <see cref="StringName"/> para que cambiar de estado no reserve memoria.
/// </summary>
public static class Estilos
{
    public static readonly StringName Seccion = "Seccion";
    public static readonly StringName Etiqueta = "Subtitulo";

    public static readonly StringName Casilla = "Casilla";
    public static readonly StringName CasillaActiva = "CasillaActiva";
    public static readonly StringName Cuadro = "Cuadro";
    public static readonly StringName CuadroActivo = "CuadroActivo";
    public static readonly StringName CuadroComplementoActivo = "CuadroComplementoActivo";

    public static readonly StringName Tarjeta = "Tarjeta";

    public static readonly StringName PropiedadTamanoFuente = "font_size";
    public static readonly StringName PropiedadSeparacion = "separation";
    public static readonly StringName PropiedadSeparacionH = "h_separation";
    public static readonly StringName PropiedadSeparacionV = "v_separation";
}

/// <summary>Medidas de layout que se calculan en código (el resto vive en las escenas).</summary>
public static class Medidas
{
    public const int SeparacionCasillas = 8;
    public const int SeparacionBloques = 16;
    public const int SeparacionColumnasQuiniela = 40;
    public const float AltoTituloSeccion = 24f;

    public const float LadoMinimoCasilla = 28f;
    public const float LadoMaximoCasilla = 84f;
    public const float ProporcionFuenteCasilla = 0.42f;

    public const float AnchoMinimoTarjeta = 120f;
    public const float AnchoMaximoTarjeta = 240f;
    public const float RelacionAltoTarjeta = 1.25f;
    public const float ProporcionFuenteTarjeta = 0.085f;
}

/// <summary>Textos visibles de la interfaz.</summary>
public static class Textos
{
    public const string Generar = "Generar";
    public const string Parar = "Parar";
    public const string Copiar = "Copiar";
    public const string Copiado = "Copiado";
    public const string ResumenVacio = "Pulsa Generar para empezar.";
    public const string Numeros = "Números";
    public const string Partidos = "Partidos";
    public const string PlenoAl15 = "Pleno al 15";
    public const string Local = "Local";
    public const string Visitante = "Visitante";
}
