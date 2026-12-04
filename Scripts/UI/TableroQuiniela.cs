using System;
using System.Globalization;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>
/// Tablero de La Quiniela: 14 partidos en dos columnas (aprovecha el formato horizontal)
/// y el Pleno al 15 con los goles de cada equipo.
/// </summary>
public sealed partial class TableroQuiniela : VBoxContainer, ITablero
{
    private const int ColumnasPartidos = 2;
    private const int FilasPartidos = (ReglasQuiniela.Partidos + ColumnasPartidos - 1) / ColumnasPartidos;
    private const int FilasPleno = 2;
    private const int ColumnasRejillaPartidos = ColumnasPartidos * (1 + ReglasQuiniela.Signos) + (ColumnasPartidos - 1);

    // Ancho de las etiquetas en "lados de casilla", para dimensionar sin medir texto.
    private const float UnidadesNumeroPartido = 1f;
    private const float UnidadesEtiquetaPleno = 2.6f;

    private readonly Label[] _casillasSignos = new Label[ReglasQuiniela.Partidos * ReglasQuiniela.Signos];
    private readonly Label[] _numerosPartido = new Label[ReglasQuiniela.Partidos];
    private readonly Label[] _casillasLocal = new Label[ReglasQuiniela.OpcionesGolesPleno];
    private readonly Label[] _casillasVisitante = new Label[ReglasQuiniela.OpcionesGolesPleno];
    private readonly Label[] _etiquetasPleno = new Label[FilasPleno];
    private readonly GridContainer _rejillaPartidos;

    private readonly SignoQuiniela[] _signos = new SignoQuiniela[ReglasQuiniela.Partidos];
    private GolesPleno _golesLocal;
    private GolesPleno _golesVisitante;
    private bool _hayCombinacion;

    public TableroQuiniela()
    {
        Alignment = AlignmentMode.Center;
        MouseFilter = MouseFilterEnum.Ignore;

        var columna = Utilidades.CrearColumnaCentrada(Medidas.SeparacionBloques);
        AddChild(columna);

        columna.AddChild(Utilidades.CrearEtiqueta(Estilos.Seccion, Textos.Partidos));
        _rejillaPartidos = CrearRejillaPartidos();
        columna.AddChild(_rejillaPartidos);

        columna.AddChild(Utilidades.CrearEtiqueta(Estilos.Seccion, Textos.PlenoAl15));
        columna.AddChild(CrearRejillaPleno());
    }

    public void Configurar(in ReglasSorteo reglas)
    {
        if (reglas.Formato != FormatoSorteo.Quiniela)
            throw new ArgumentException($"{reglas.Nombre} no es una quiniela.", nameof(reglas));

        foreach (var casilla in _casillasSignos)
            casilla.ThemeTypeVariation = Estilos.Cuadro;
        foreach (var casilla in _casillasLocal)
            casilla.ThemeTypeVariation = Estilos.Cuadro;
        foreach (var casilla in _casillasVisitante)
            casilla.ThemeTypeVariation = Estilos.Cuadro;

        _hayCombinacion = false;
    }

    public void GenerarSiguiente(Random rng)
    {
        if (_hayCombinacion)
            MarcarCombinacion(activa: false);

        GeneradorCombinaciones.GenerarQuiniela(_signos, out _golesLocal, out _golesVisitante, rng);
        MarcarCombinacion(activa: true);
        _hayCombinacion = true;
    }

    public string DescribirCombinacion()
        => _hayCombinacion ? Utilidades.FormatearQuiniela(_signos, _golesLocal, _golesVisitante) : string.Empty;

    public void AjustarA(Vector2 area)
    {
        // Ancho: dos columnas de [número + 1 X 2] o el pleno [etiqueta + 0 1 2 M], lo que sea mayor.
        const float unidadesFila = UnidadesNumeroPartido + ReglasQuiniela.Signos;
        const float unidadesPartidos = unidadesFila * ColumnasPartidos;
        const float unidadesPleno = UnidadesEtiquetaPleno + ReglasQuiniela.OpcionesGolesPleno;
        float unidadesAncho = MathF.Max(unidadesPartidos, unidadesPleno);

        float anchoUtil = area.X
            - Medidas.SeparacionCasillas * (ColumnasRejillaPartidos - 1)
            - Medidas.SeparacionColumnasQuiniela * (ColumnasPartidos - 1);

        const int filas = FilasPartidos + FilasPleno;
        float altoUtil = area.Y
            - Medidas.SeparacionCasillas * (filas - 2)
            - Medidas.SeparacionBloques * 3
            - Medidas.AltoTituloSeccion * 2;

        float lado = Utilidades.LadoQueCabe(anchoUtil, altoUtil, unidadesAncho, filas, Medidas.LadoMinimoCasilla, Medidas.LadoMaximoCasilla);
        var casilla = new Vector2(lado, lado);

        AplicarTamano(_casillasSignos, casilla);
        AplicarTamano(_casillasLocal, casilla);
        AplicarTamano(_casillasVisitante, casilla);
        AplicarTamano(_numerosPartido, new Vector2(lado * UnidadesNumeroPartido, lado));
        AplicarTamano(_etiquetasPleno, new Vector2(lado * UnidadesEtiquetaPleno, lado));
    }

    private void MarcarCombinacion(bool activa)
    {
        for (int i = 0; i < _signos.Length; i++)
            Utilidades.Marcar(_casillasSignos[i * ReglasQuiniela.Signos + (int)_signos[i]], activa, Estilos.CuadroActivo, Estilos.Cuadro);

        Utilidades.Marcar(_casillasLocal[(int)_golesLocal], activa, Estilos.CuadroActivo, Estilos.Cuadro);
        Utilidades.Marcar(_casillasVisitante[(int)_golesVisitante], activa, Estilos.CuadroActivo, Estilos.Cuadro);
    }

    private GridContainer CrearRejillaPartidos()
    {
        // Por fila: [nº, 1, X, 2] + hueco + [nº, 1, X, 2]. Partidos 1-7 a la izquierda y 8-14 a la derecha.
        var rejilla = new GridContainer { Columns = ColumnasRejillaPartidos, MouseFilter = MouseFilterEnum.Ignore };
        Utilidades.AplicarSeparacion(rejilla, Medidas.SeparacionCasillas, Medidas.SeparacionCasillas);

        for (int fila = 0; fila < FilasPartidos; fila++)
        {
            for (int bloque = 0; bloque < ColumnasPartidos; bloque++)
            {
                if (bloque > 0)
                    rejilla.AddChild(CrearHuecoColumnas());

                int partido = bloque * FilasPartidos + fila;
                var numero = Utilidades.CrearEtiqueta(
                    Estilos.Etiqueta,
                    (partido + 1).ToString(CultureInfo.InvariantCulture),
                    HorizontalAlignment.Right);
                _numerosPartido[partido] = numero;
                rejilla.AddChild(numero);

                for (int s = 0; s < ReglasQuiniela.Signos; s++)
                {
                    var casilla = Utilidades.CrearCasilla(Estilos.Cuadro, Utilidades.Texto((SignoQuiniela)s));
                    _casillasSignos[partido * ReglasQuiniela.Signos + s] = casilla;
                    rejilla.AddChild(casilla);
                }
            }
        }

        return rejilla;
    }

    private static Control CrearHuecoColumnas() => new()
    {
        CustomMinimumSize = new Vector2(Medidas.SeparacionColumnasQuiniela, 0f),
        MouseFilter = MouseFilterEnum.Ignore,
    };

    private GridContainer CrearRejillaPleno()
    {
        var rejilla = new GridContainer { Columns = 1 + ReglasQuiniela.OpcionesGolesPleno, MouseFilter = MouseFilterEnum.Ignore };
        Utilidades.AplicarSeparacion(rejilla, Medidas.SeparacionCasillas, Medidas.SeparacionCasillas);

        _etiquetasPleno[0] = AnadirFilaPleno(rejilla, Textos.Local, _casillasLocal);
        _etiquetasPleno[1] = AnadirFilaPleno(rejilla, Textos.Visitante, _casillasVisitante);
        return rejilla;
    }

    private static Label AnadirFilaPleno(GridContainer rejilla, string titulo, Label[] casillas)
    {
        var etiqueta = Utilidades.CrearEtiqueta(Estilos.Etiqueta, titulo);
        rejilla.AddChild(etiqueta);

        for (int g = 0; g < casillas.Length; g++)
        {
            casillas[g] = Utilidades.CrearCasilla(Estilos.Cuadro, Utilidades.Texto((GolesPleno)g));
            rejilla.AddChild(casillas[g]);
        }

        return etiqueta;
    }

    private static void AplicarTamano(Label[] controles, Vector2 tamano)
    {
        foreach (var control in controles)
            Utilidades.AplicarTamano(control, tamano, Medidas.ProporcionFuenteCasilla);
    }
}
