#nullable enable
using Godot;
using System;
using System.Threading;
using System.Collections.Generic;

namespace Juego.UI;

public partial class Sorteos : Node
{
    [Export] private Control _sorteoOrdinarios = null!;
    [Export] private Control _sorteoQuiniela = null!;
    [Export] private RichTextLabel _tituloSorteo = null!;
    [Export] private Panel[] _listaNumeros = [];
    [Export] private Label[] _listaNumTexto = [];
    [Export] private Panel[] _listaReitegros = [];
    [Export] private Label[] _listaReintTexto = [];
    [Export] private RichTextLabel[] _partidos = [];

    [Export] private Button _btnAtras = null!;

    [Export] private Button _btnGenerarNum = null!;
    [Export] private Button _btnGenerarReint = null!;
    [Export] private Button _btnPararGenNum = null!;
    [Export] private Button _btnPararGenReint = null!;

    [Export] private Button _btnGenQuiniela = null!;
    [Export] private Button _btnPararQuiniela = null!;

    private int _numSorteo;

    private CancellationTokenSource? _ctsNumeros;
    private CancellationTokenSource? _ctsReintegros;
    private CancellationTokenSource? _ctsQuiniela;

    [Signal] public delegate void VolverAlMenuEventHandler();

    private readonly RandomNumberGenerator _rng = new();
    private readonly List<int> _numerosDisponibles = [];
    private readonly List<int> _reintegrosDisponibles = [];
    private readonly List<int> _seleccionScratch = [];
    private bool _esEuromillones;

    private (TextureRect Uno, TextureRect Equis, TextureRect Dos)[] _partidosCache = [];

    private static readonly Color ColorBlanco = new(1, 1, 1);
    private static readonly Color ColorVerdeSel = new(0.2f, 1f, 0.2f);
    private static readonly Color ColorNegro = new(0, 0, 0);
    private static readonly Color ColorAzulSel = new(0.2f, 0.6f, 1f);
    private static readonly Color ColorBlancoTexto = new(1f, 1f, 1f);
    private static readonly Color ColorNaranjaSel = new(1f, 0.5f, 0.1f);

    public override void _Ready()
    {
        _btnAtras.Pressed += () => EmitSignal(SignalName.VolverAlMenu);
        _rng.Randomize();

        _partidosCache = new (TextureRect, TextureRect, TextureRect)[_partidos.Length];
        for (int i = 0; i < _partidos.Length; i++)
        {
            var p = _partidos[i];
            _partidosCache[i] = (
                p.GetNode<TextureRect>("1"),
                p.GetNode<TextureRect>("X"),
                p.GetNode<TextureRect>("2")
            );
        }
    }

    public void SetNombreSorteo(string nombreParam)
    {
        int maximoNumeros = 0, reintInicio = 0, reintMaximo = 0;

        _tituloSorteo.Text = nombreParam;
        string nombre = nombreParam.Trim().ToUpperInvariant();

        if (nombre == "LA QUINIELA")
        {
            _sorteoOrdinarios.Visible = false;
            _sorteoQuiniela.Visible = true;
            return;
        }

        _sorteoOrdinarios.Visible = true;
        _sorteoQuiniela.Visible = false;
        _esEuromillones = nombre == "EUROMILLONES";

        switch (nombre)
        {
            case "BONOLOTO":
                _numSorteo = 6; reintInicio = 0; reintMaximo = 9; maximoNumeros = 49;
                break;
            case "PRIMITIVA":
                _numSorteo = 6; reintInicio = 0; reintMaximo = 9; maximoNumeros = 49;
                break;
            case "GORDO PRIMITIVA":
                _numSorteo = 5; reintInicio = 0; reintMaximo = 9; maximoNumeros = 54;
                break;
            case "EUROMILLONES":
                _numSorteo = 5; reintInicio = 1; reintMaximo = 12; maximoNumeros = 50;
                break;
        }

        FormatearSorteo(reintInicio, reintMaximo, maximoNumeros);
    }

    private void FormatearSorteo(int reintInicioParam, int reintMaxParam, int maxNumParam)
    {

        for (int i = 0; i < _listaNumeros.Length; i++)
        {
            bool visible = i < maxNumParam;
            _listaNumeros[i].Visible = visible;

            if (visible && _listaNumeros[i].GetChildCount() > 0 && _listaNumeros[i].GetChild(0) is Label lblNum)
                lblNum.Text = (i + 1).ToString();
        }

        for (int i = 0; i < _listaReitegros.Length; i++)
        {
            int valorReal = reintInicioParam == 1 ? i + 1 : i;
            bool visible = valorReal <= reintMaxParam && valorReal >= reintInicioParam;

            _listaReitegros[i].Visible = visible;

            if (visible && _listaReitegros[i].GetChildCount() > 0 && _listaReitegros[i].GetChild(0) is Label lblReint)
                lblReint.Text = valorReal.ToString();
        }

        _numerosDisponibles.Clear();
        for (int i = 0; i < _listaNumeros.Length; i++)
        {
            if (_listaNumeros[i].Visible)
                _numerosDisponibles.Add(i + 1);
        }

        _reintegrosDisponibles.Clear();
        for (int i = 0; i < _listaReitegros.Length; i++)
        {
            if (_listaReitegros[i].Visible && _listaReitegros[i].GetChildCount() > 0 && _listaReitegros[i].GetChild(0) is Label lbl)
                _reintegrosDisponibles.Add(lbl.Text.ToInt());
        }
    }

    public async void GenerarNumeros()
    {
        if (_ctsNumeros is not null) return;

        _ctsNumeros = new CancellationTokenSource();
        var token = _ctsNumeros.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                GenerarNumerosUnaVez();
                await ToSignal(GetTree().CreateTimer(0.07f), Godot.Timer.SignalName.Timeout);
            }
        }
        catch (ObjectDisposedException)
        {

        }
        finally
        {
            _ctsNumeros?.Dispose();
            _ctsNumeros = null;
        }
    }

    public void PararNumeros() => _ctsNumeros?.Cancel();

    private void GenerarNumerosUnaVez()
    {
        _seleccionScratch.Clear();
        Span<int> pool = stackalloc int[_numerosDisponibles.Count];
        for (int i = 0; i < pool.Length; i++)
            pool[i] = _numerosDisponibles[i];

        int poolCount = pool.Length;
        for (int i = 0; i < _numSorteo; i++)
        {
            int index = _rng.RandiRange(0, poolCount - 1);
            _seleccionScratch.Add(pool[index]);
            pool[index] = pool[--poolCount];
        }

        MostrarNumerosSeleccionados(_seleccionScratch);
    }

    private void MostrarNumerosSeleccionados(List<int> seleccionados)
    {
        foreach (var panel in _listaNumeros)
            panel.Modulate = ColorBlanco;

        foreach (int num in seleccionados)
        {
            int index = num - 1;
            if ((uint)index < (uint)_listaNumeros.Length)
                _listaNumeros[index].Modulate = ColorVerdeSel;
        }
    }

    public async void GenerarReintegros()
    {
        if (_ctsReintegros is not null) return;

        _ctsReintegros = new CancellationTokenSource();
        var token = _ctsReintegros.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                GenerarReintegrosUnaVez();
                await ToSignal(GetTree().CreateTimer(0.07f), Godot.Timer.SignalName.Timeout);
            }
        }
        catch (ObjectDisposedException) { }
        finally
        {
            _ctsReintegros?.Dispose();
            _ctsReintegros = null;
        }
    }

    private void GenerarReintegrosUnaVez()
    {
        _seleccionScratch.Clear();
        Span<int> pool = stackalloc int[_reintegrosDisponibles.Count];
        for (int i = 0; i < pool.Length; i++)
            pool[i] = _reintegrosDisponibles[i];

        int poolCount = pool.Length;
        int cantidad = _esEuromillones ? 2 : 1;

        for (int i = 0; i < cantidad; i++)
        {
            int index = _rng.RandiRange(0, poolCount - 1);
            _seleccionScratch.Add(pool[index]);
            pool[index] = pool[--poolCount];
        }

        MostrarReintegrosSeleccionados(_seleccionScratch);
    }

    private void MostrarReintegrosSeleccionados(List<int> seleccionados)
    {
        for (int i = 0; i < _listaReitegros.Length; i++)
        {
            if (!_listaReitegros[i].Visible)
                continue;

            _listaReitegros[i].Modulate = ColorBlanco;

            if (_listaReitegros[i].GetChildCount() > 0 && _listaReitegros[i].GetChild(0) is Label lbl)
                lbl.Modulate = ColorNegro;
        }

        foreach (int valor in seleccionados)
        {
            for (int i = 0; i < _listaReitegros.Length; i++)
            {
                if (_listaReitegros[i].Visible && _listaReitegros[i].GetChildCount() > 0 && _listaReitegros[i].GetChild(0) is Label lbl && lbl.Text.ToInt() == valor)
                {
                    _listaReitegros[i].Modulate = ColorAzulSel;
                    lbl.Modulate = ColorBlancoTexto;
                }
            }
        }
    }

    public void PararReintegros() => _ctsReintegros?.Cancel();

    public async void GenerarQuiniela()
    {
        if (_ctsQuiniela is not null) return;

        _ctsQuiniela = new CancellationTokenSource();
        var token = _ctsQuiniela.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                GenerarQuinielaUnaVez();
                await ToSignal(GetTree().CreateTimer(0.07f), Godot.Timer.SignalName.Timeout);
            }
        }
        catch (ObjectDisposedException) { }
        finally
        {
            _ctsQuiniela?.Dispose();
            _ctsQuiniela = null;
        }
    }

    private void GenerarQuinielaUnaVez()
    {
        for (int i = 0; i < _partidosCache.Length; i++)
        {
            int resultado = _rng.RandiRange(0, 2);
            MostrarResultadoPartido(_partidosCache[i], resultado);
        }
    }

    private static void MostrarResultadoPartido(
        (TextureRect Uno, TextureRect Equis, TextureRect Dos) partido, int resultado)
    {
        partido.Uno.Modulate = ColorBlanco;
        partido.Equis.Modulate = ColorBlanco;
        partido.Dos.Modulate = ColorBlanco;

        (resultado switch
        {
            0 => partido.Uno,
            1 => partido.Equis,
            _ => partido.Dos
        }).Modulate = ColorNaranjaSel;
    }

    public void PararQuiniela() => _ctsQuiniela?.Cancel();

    public override void _ExitTree()
    {
        _ctsNumeros?.Cancel();
        _ctsReintegros?.Cancel();
        _ctsQuiniela?.Cancel();
        _rng.Dispose();
    }
}