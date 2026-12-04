namespace Bonostar.Dominio;

/// <summary>
/// Sorteos soportados. El valor numérico es el índice en <see cref="CatalogoSorteos"/>.
/// </summary>
public enum TipoSorteo : byte
{
    Bonoloto,
    Primitiva,
    Euromillones,
    ElGordo,
    Quiniela,
}

/// <summary>Determina qué tablero visual y qué generador usa un sorteo.</summary>
public enum FormatoSorteo : byte
{
    Numerico,
    Quiniela,
}

/// <summary>Signo de un partido de la Quiniela.</summary>
public enum SignoQuiniela : byte
{
    Uno,
    Equis,
    Dos,
}

/// <summary>Goles de un equipo en el Pleno al 15 (0, 1, 2 o M = 3 o más).</summary>
public enum GolesPleno : byte
{
    Cero,
    Uno,
    Dos,
    Mas,
}
