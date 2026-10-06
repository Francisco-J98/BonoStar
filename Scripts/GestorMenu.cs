#nullable enable
using Godot;
using System.Threading.Tasks;

namespace Juego.UI;

public partial class GestorMenu : Node
{
    [Export] public Control? MenuPrincipal;
    [Export] public Control? MenuSorteo;

    [Export] private Button _btnBonoloto = null!;
    [Export] private Label _txtBonoloto = null!;
    [Export] private Button _btnPrimitiva = null!;
    [Export] private Label _txtPrimitiva = null!;
    [Export] private Button _btnEuromill = null!;
    [Export] private Label _txtEuromill = null!;
    [Export] private Button _btnGordoPrim = null!;
    [Export] private Label _txtGPrimitiva = null!;
    [Export] private Button _btnQuiniela = null!;
    [Export] private Label _txtQuiniela = null!;

    [Export] private Button _btnSeleccionar = null!;
    [Export] private Button _btnRegresar = null!;
    [Export] private TextureProgressBar _barraCarga = null!;
    [Export] private RichTextLabel _textoPorcenCarga = null!;
    [Export] private RichTextLabel _textoSorteoSeleccionado = null!;

    private Button[] _botones = [];
    private string? _sorteoSeleccionado;
    private bool _bloquearAtras;

    private PackedScene? _escenaNumerosSorteo;
    private Sorteos? _instanciaActual;

    public override void _Ready()
    {
        _botones =
        [
            _btnBonoloto, _btnPrimitiva,
            _btnEuromill, _btnGordoPrim,
            _btnQuiniela, _btnSeleccionar,
            _btnRegresar
        ];

        _btnBonoloto.Pressed += () => GuardarSorteo(_txtBonoloto.Text);
        _btnPrimitiva.Pressed += () => GuardarSorteo(_txtPrimitiva.Text);
        _btnEuromill.Pressed += () => GuardarSorteo(_txtEuromill.Text);
        _btnGordoPrim.Pressed += () => GuardarSorteo(_txtGPrimitiva.Text);
        _btnQuiniela.Pressed += () => GuardarSorteo(_txtQuiniela.Text);

        _btnSeleccionar.Pressed += async () => await SeleccionarSorteo();
        _btnRegresar.Pressed += RegresarAplicacion;
    }

    private void GuardarSorteo(string nombre)
    {
        _sorteoSeleccionado = nombre;
        _textoSorteoSeleccionado.Visible = true;
        _textoSorteoSeleccionado.Text = $"Sorteo seleccionado: {nombre}";
    }

    public void EntrarAplicacion()
    {
        MenuPrincipal?.SetVisible(false);
        MenuSorteo?.SetVisible(true);
    }

    public void RegresarAplicacion()
    {
        if (_bloquearAtras)
            return;

        if (MenuSorteo is { Visible: true })
        {
            ResetearMenu();
            MenuSorteo.SetVisible(false);
            _textoSorteoSeleccionado.Text = "";
            MenuPrincipal?.SetVisible(true);
        }
        else
        {
            SalirAplicacion();
        }
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMGoBackRequest)
            RegresarAplicacion();
    }

    private async Task SeleccionarSorteo()
    {
        if (string.IsNullOrEmpty(_sorteoSeleccionado))
        {
            GD.Print("No se ha seleccionado ningún sorteo.");
            return;
        }

        DeshabilitarBotones();
        _bloquearAtras = true;

        await IniciarCarga(_sorteoSeleccionado);
    }

    private void DeshabilitarBotones()
    {
        foreach (var btn in _botones)
            btn.Disabled = true;
    }

    private void HabilitarBotones()
    {
        foreach (var btn in _botones)
            btn.Disabled = false;
    }

    private void SalirAplicacion() => GetTree().Quit();

    private async Task IniciarCarga(string nombreSorteoParam)
    {
        _barraCarga.Visible = true;

        for (int i = 0; i <= 100; i++)
        {
            _barraCarga.Value = i;
            _textoPorcenCarga.Text = $"{i:D2}%";
            await Task.Delay(40);
        }

        await Task.Delay(100);
        _textoPorcenCarga.Text = "Carga completada";

        _escenaNumerosSorteo ??= ResourceLoader.Load<PackedScene>("res://Escenas/SorteoCuadro/NumerosSorteo.tscn");

        var instancia = _escenaNumerosSorteo.Instantiate<Sorteos>();
        _instanciaActual = instancia;

        instancia.SetNombreSorteo(nombreSorteoParam);
        instancia.VolverAlMenu += OnVolverAlMenu;

        GetTree().Root.AddChild(instancia);
        MenuPrincipal!.Visible = false;
    }

    private void OnVolverAlMenu()
    {
        if (_instanciaActual is null)
            return;

        _instanciaActual.VolverAlMenu -= OnVolverAlMenu;
        _instanciaActual.QueueFree();
        _instanciaActual = null;

        MenuPrincipal!.Visible = true;
        HabilitarBotones();
        ResetearMenu();
    }

    private void ResetearMenu()
    {
        _sorteoSeleccionado = null;
        _textoSorteoSeleccionado.Text = "";
        _textoSorteoSeleccionado.Visible = false;

        _barraCarga.Value = 0;
        _barraCarga.Visible = false;

        _textoPorcenCarga.Text = "";
        _bloquearAtras = false;
    }
}