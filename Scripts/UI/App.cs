using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>
/// Raíz de la aplicación: muestra una única pantalla cada vez y centraliza la navegación,
/// incluido el botón Atrás de Android y la tecla Escape.
/// </summary>
public sealed partial class App : ControlGestionado
{
    [Export] private PantallaInicio _inicio = null!;
    [Export] private PantallaSeleccion _seleccion = null!;
    [Export] private PantallaSorteo _sorteo = null!;

    private Pantalla? _actual;

    public override void _Ready()
    {
        base._Ready();
        _seleccion.Visible = false;
        _sorteo.Visible = false;
        Mostrar(_inicio);
    }

    protected override void Conectar()
    {
        _inicio.EmpezarSolicitado += IrASeleccion;
        _inicio.SalirSolicitado += Salir;
        _inicio.VolverSolicitado += Salir;
        _seleccion.VolverSolicitado += IrAInicio;
        _seleccion.SorteoElegido += AbrirSorteo;
        _sorteo.VolverSolicitado += IrASeleccion;
    }

    protected override void Desconectar()
    {
        _inicio.EmpezarSolicitado -= IrASeleccion;
        _inicio.SalirSolicitado -= Salir;
        _inicio.VolverSolicitado -= Salir;
        _seleccion.VolverSolicitado -= IrAInicio;
        _seleccion.SorteoElegido -= AbrirSorteo;
        _sorteo.VolverSolicitado -= IrASeleccion;
    }

    public override void _Notification(int what)
    {
        // Requiere application/config/quit_on_go_back=false para que Android no cierre la app directamente.
        if (what == NotificationWMGoBackRequest)
            _actual?.Retroceder();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // En escritorio Escape retrocede, pero nunca cierra la app desde la portada.
        if (_actual is null || _actual == _inicio || !@event.IsActionPressed("ui_cancel"))
            return;

        _actual.Retroceder();
        GetViewport().SetInputAsHandled();
    }

    private void IrAInicio() => Mostrar(_inicio);

    private void IrASeleccion() => Mostrar(_seleccion);

    private void AbrirSorteo(TipoSorteo tipo)
    {
        _sorteo.Abrir(tipo);
        Mostrar(_sorteo);
    }

    private void Mostrar(Pantalla destino)
    {
        if (_actual == destino)
            return;

        if (_actual is not null)
        {
            _actual.AlOcultar();
            _actual.Visible = false;
        }

        _actual = destino;
        destino.Visible = true;
        destino.AlMostrar();
    }

    private void Salir()
    {
        _actual?.AlOcultar();
        GetTree().Quit();
    }
}
