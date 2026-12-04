using System;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>
/// Pantalla de generación, común a todos los sorteos. Delega el tablero en un <see cref="ITablero"/>
/// y anima sin reservar memoria: un acumulador en <see cref="_Process"/> que solo corre mientras se genera.
/// </summary>
public sealed partial class PantallaSorteo : Pantalla
{
    /// <summary>Tiempo entre dos combinaciones durante la animación, en segundos.</summary>
    private const double IntervaloAnimacion = 0.07;
    private const int MaximoHistorial = 20;
    private const double DuracionAvisoCopiado = 1.5;

    [Export] private Button _btnVolver = null!;
    [Export] private TextureRect _icono = null!;
    [Export] private Label _titulo = null!;
    [Export] private Control _areaTablero = null!;
    [Export] private Label _descripcion = null!;
    [Export] private Label _resumen = null!;
    [Export] private Button _btnGenerar = null!;
    [Export] private ItemList _historial = null!;
    [Export] private Button _btnCopiar = null!;
    [Export] private Button _btnLimpiar = null!;

    private TableroNumerico? _tableroNumerico;
    private TableroQuiniela? _tableroQuiniela;
    private ITablero? _tablero;
    private Control? _nodoTablero;

    private bool _generando;
    private double _acumulado;
    private SceneTreeTimer? _temporizadorCopiado;

    private static Random Rng => Random.Shared;

    protected override void Construir()
    {
        SetProcess(false);
        ActualizarAcciones();
    }

    protected override void Conectar()
    {
        _btnVolver.Pressed += Retroceder;
        _btnGenerar.Pressed += OnGenerarPulsado;
        _btnCopiar.Pressed += OnCopiar;
        _btnLimpiar.Pressed += OnLimpiar;
        _areaTablero.Resized += AjustarTablero;
    }

    protected override void Desconectar()
    {
        _btnVolver.Pressed -= Retroceder;
        _btnGenerar.Pressed -= OnGenerarPulsado;
        _btnCopiar.Pressed -= OnCopiar;
        _btnLimpiar.Pressed -= OnLimpiar;
        _areaTablero.Resized -= AjustarTablero;
        DesconectarAvisoCopiado();
    }

    public override void _ExitTree()
    {
        Detener(registrar: false);
        base._ExitTree();
    }

    /// <summary>Prepara la pantalla para un sorteo. Siempre empieza parada y con el historial vacío.</summary>
    public void Abrir(TipoSorteo tipo)
    {
        Detener(registrar: false);

        ref readonly var reglas = ref CatalogoSorteos.Obtener(tipo);
        _titulo.Text = reglas.Nombre;
        _descripcion.Text = reglas.Descripcion;
        _icono.Texture = GD.Load<Texture2D>(reglas.RutaIcono);

        ActivarTablero(reglas.Formato);
        _tablero!.Configurar(in reglas);
        AjustarTablero();

        _resumen.Text = Textos.ResumenVacio;
        _historial.Clear();
        ActualizarAcciones();
    }

    public override void AlMostrar()
    {
        if (!DisplayServer.IsTouchscreenAvailable())
            _btnGenerar.GrabFocus();
    }

    public override void AlOcultar() => Detener(registrar: false);

    public override void _Process(double delta)
    {
        _acumulado += delta;
        if (_acumulado < IntervaloAnimacion)
            return;

        // Si un frame tarda mucho no se encadenan pasos atrasados: se da uno y se reinicia.
        _acumulado = 0;
        _tablero?.GenerarSiguiente(Rng);
    }

    private void OnGenerarPulsado()
    {
        if (_generando)
            Detener(registrar: true);
        else
            Iniciar();
    }

    private void Iniciar()
    {
        if (_tablero is null)
            return;

        _generando = true;
        _acumulado = 0;
        _tablero.GenerarSiguiente(Rng);
        _btnGenerar.Text = Textos.Parar;
        SetProcess(true);
    }

    private void Detener(bool registrar)
    {
        if (!_generando)
            return;

        _generando = false;
        SetProcess(false);
        _btnGenerar.Text = Textos.Generar;

        if (registrar)
            RegistrarResultado();
    }

    private void RegistrarResultado()
    {
        string texto = _tablero?.DescribirCombinacion() ?? string.Empty;
        if (texto.Length == 0)
            return;

        _resumen.Text = texto;

        int indice = _historial.AddItem(texto);
        _historial.MoveItem(indice, 0);
        if (_historial.ItemCount > MaximoHistorial)
            _historial.RemoveItem(_historial.ItemCount - 1);

        _historial.Select(0);
        ActualizarAcciones();
    }

    private void OnCopiar()
    {
        if (_historial.ItemCount == 0)
            return;

        int[] seleccion = _historial.GetSelectedItems();
        int indice = seleccion.Length > 0 ? seleccion[0] : 0;
        DisplayServer.ClipboardSet(_historial.GetItemText(indice));

        _btnCopiar.Text = Textos.Copiado;
        DesconectarAvisoCopiado();
        _temporizadorCopiado = GetTree().CreateTimer(DuracionAvisoCopiado);
        _temporizadorCopiado.Timeout += RestaurarTextoCopiar;
    }

    private void RestaurarTextoCopiar()
    {
        DesconectarAvisoCopiado();
        _btnCopiar.Text = Textos.Copiar;
    }

    private void DesconectarAvisoCopiado()
    {
        if (_temporizadorCopiado is null)
            return;

        if (IsInstanceValid(_temporizadorCopiado))
            _temporizadorCopiado.Timeout -= RestaurarTextoCopiar;

        _temporizadorCopiado = null;
    }

    private void OnLimpiar()
    {
        _historial.Clear();
        _resumen.Text = Textos.ResumenVacio;
        ActualizarAcciones();
    }

    private void ActualizarAcciones()
    {
        bool hayHistorial = _historial.ItemCount > 0;
        _btnCopiar.Disabled = !hayHistorial;
        _btnLimpiar.Disabled = !hayHistorial;
    }

    private void ActivarTablero(FormatoSorteo formato)
    {
        Control nodo = formato switch
        {
            FormatoSorteo.Numerico => _tableroNumerico ??= CrearTablero<TableroNumerico>(),
            FormatoSorteo.Quiniela => _tableroQuiniela ??= CrearTablero<TableroQuiniela>(),
            _ => throw new ArgumentOutOfRangeException(nameof(formato), formato, null),
        };

        if (_nodoTablero is not null && _nodoTablero != nodo)
            _nodoTablero.Visible = false;

        nodo.Visible = true;
        _nodoTablero = nodo;
        _tablero = (ITablero)nodo;
    }

    private T CrearTablero<T>() where T : Control, ITablero, new()
    {
        var tablero = new T();
        _areaTablero.AddChild(tablero);
        Utilidades.OcuparTodo(tablero);
        return tablero;
    }

    private void AjustarTablero() => _tablero?.AjustarA(_areaTablero.Size);
}
