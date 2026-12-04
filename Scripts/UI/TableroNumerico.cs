using System;
using System.Globalization;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>
/// Tablero para sorteos de bombo (Bonoloto, Primitiva, Euromillones, El Gordo):
/// rejilla de números y fila de complementos. Crea todas las casillas una vez y las reutiliza.
/// </summary>
public sealed partial class TableroNumerico : VBoxContainer, ITablero
{
    private const int ColumnasNumeros = 10;

    private readonly Label _tituloNumeros;
    private readonly GridContainer _rejillaNumeros;
    private readonly Label _tituloComplementos;
    private readonly GridContainer _rejillaComplementos;

    private readonly Label[] _casillasNumeros;
    private readonly Label[] _casillasComplementos;

    private readonly int[] _numeros = new int[CatalogoSorteos.MaximoCantidadNumeros];
    private readonly int[] _complementos = new int[CatalogoSorteos.MaximoCantidadComplementos];

    private ReglasSorteo _reglas;
    private bool _hayCombinacion;

    public TableroNumerico()
    {
        Alignment = AlignmentMode.Center;
        MouseFilter = MouseFilterEnum.Ignore;

        var columna = Utilidades.CrearColumnaCentrada(Medidas.SeparacionBloques);
        AddChild(columna);

        _tituloNumeros = Utilidades.CrearEtiqueta(Estilos.Seccion, Textos.Numeros);
        _rejillaNumeros = CrearRejilla(ColumnasNumeros);
        _tituloComplementos = Utilidades.CrearEtiqueta(Estilos.Seccion, string.Empty);
        _rejillaComplementos = CrearRejilla(1);

        columna.AddChild(_tituloNumeros);
        columna.AddChild(_rejillaNumeros);
        columna.AddChild(_tituloComplementos);
        columna.AddChild(_rejillaComplementos);

        _casillasNumeros = CrearCasillas(_rejillaNumeros, CatalogoSorteos.MaximoTotalNumeros, Estilos.Casilla);
        _casillasComplementos = CrearCasillas(_rejillaComplementos, CatalogoSorteos.MaximoTotalComplementos, Estilos.Cuadro);
    }

    public void Configurar(in ReglasSorteo reglas)
    {
        if (reglas.Formato != FormatoSorteo.Numerico)
            throw new ArgumentException($"{reglas.Nombre} no es un sorteo numérico.", nameof(reglas));

        _reglas = reglas;
        _hayCombinacion = false;

        PrepararCasillas(_casillasNumeros, reglas.TotalNumeros, reglas.NumeroMinimo, Estilos.Casilla);
        PrepararCasillas(_casillasComplementos, reglas.TotalComplementos, reglas.ComplementoMinimo, Estilos.Cuadro);

        bool hayComplementos = reglas.CantidadComplementos > 0;
        _tituloComplementos.Text = reglas.NombreComplemento;
        _tituloComplementos.Visible = hayComplementos;
        _rejillaComplementos.Visible = hayComplementos;
        _rejillaComplementos.Columns = Math.Max(1, reglas.TotalComplementos);
    }

    public void GenerarSiguiente(Random rng)
    {
        Span<int> numeros = _numeros.AsSpan(0, _reglas.CantidadNumeros);
        Span<int> complementos = _complementos.AsSpan(0, _reglas.CantidadComplementos);

        if (_hayCombinacion)
            MarcarCombinacion(numeros, complementos, activa: false);

        GeneradorCombinaciones.GenerarNumerica(in _reglas, numeros, complementos, rng);
        MarcarCombinacion(numeros, complementos, activa: true);
        _hayCombinacion = true;
    }

    public string DescribirCombinacion()
    {
        if (!_hayCombinacion)
            return string.Empty;

        return Utilidades.FormatearCombinacion(
            in _reglas,
            _numeros.AsSpan(0, _reglas.CantidadNumeros),
            _complementos.AsSpan(0, _reglas.CantidadComplementos));
    }

    public void AjustarA(Vector2 area)
    {
        int totalNumeros = _reglas.TotalNumeros;
        if (totalNumeros == 0)
            return;

        int totalComplementos = _reglas.TotalComplementos;
        int filasNumeros = (totalNumeros + ColumnasNumeros - 1) / ColumnasNumeros;
        int filasComplementos = totalComplementos > 0 ? 1 : 0;
        int columnas = Math.Max(ColumnasNumeros, totalComplementos);
        int filas = filasNumeros + filasComplementos;
        int bloques = 2 + 2 * filasComplementos;

        float anchoUtil = area.X - Medidas.SeparacionCasillas * (columnas - 1);
        float altoUtil = area.Y
            - Medidas.SeparacionCasillas * (filas - 1)
            - Medidas.SeparacionBloques * (bloques - 1)
            - Medidas.AltoTituloSeccion * (1 + filasComplementos);

        float lado = Utilidades.LadoQueCabe(anchoUtil, altoUtil, columnas, filas, Medidas.LadoMinimoCasilla, Medidas.LadoMaximoCasilla);
        var tamano = new Vector2(lado, lado);

        AplicarTamano(_casillasNumeros, totalNumeros, tamano);
        AplicarTamano(_casillasComplementos, totalComplementos, tamano);
    }

    private void MarcarCombinacion(ReadOnlySpan<int> numeros, ReadOnlySpan<int> complementos, bool activa)
    {
        foreach (int numero in numeros)
            Utilidades.Marcar(_casillasNumeros[numero - _reglas.NumeroMinimo], activa, Estilos.CasillaActiva, Estilos.Casilla);

        foreach (int complemento in complementos)
            Utilidades.Marcar(_casillasComplementos[complemento - _reglas.ComplementoMinimo], activa, Estilos.CuadroComplementoActivo, Estilos.Cuadro);
    }

    private static GridContainer CrearRejilla(int columnas)
    {
        var rejilla = new GridContainer { Columns = columnas, MouseFilter = MouseFilterEnum.Ignore };
        Utilidades.AplicarSeparacion(rejilla, Medidas.SeparacionCasillas, Medidas.SeparacionCasillas);
        return rejilla;
    }

    private static Label[] CrearCasillas(GridContainer rejilla, int cantidad, StringName variacion)
    {
        var casillas = new Label[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            casillas[i] = Utilidades.CrearCasilla(variacion, string.Empty);
            rejilla.AddChild(casillas[i]);
        }

        return casillas;
    }

    private static void PrepararCasillas(Label[] casillas, int visibles, int primerValor, StringName variacion)
    {
        for (int i = 0; i < casillas.Length; i++)
        {
            var casilla = casillas[i];
            bool visible = i < visibles;
            casilla.Visible = visible;
            casilla.ThemeTypeVariation = variacion;

            if (visible)
                casilla.Text = (primerValor + i).ToString(CultureInfo.InvariantCulture);
        }
    }

    private static void AplicarTamano(Label[] casillas, int visibles, Vector2 tamano)
    {
        for (int i = 0; i < visibles; i++)
            Utilidades.AplicarTamano(casillas[i], tamano, Medidas.ProporcionFuenteCasilla);
    }
}
