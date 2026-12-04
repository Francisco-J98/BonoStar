using System;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>Elección de sorteo: una tarjeta por cada entrada del catálogo, en una fila que se adapta al ancho.</summary>
public sealed partial class PantallaSeleccion : Pantalla
{
    [Export] private Button _btnVolver = null!;
    [Export] private Control _areaTarjetas = null!;
    [Export] private HBoxContainer _filaTarjetas = null!;

    private TarjetaSorteo[] _tarjetas = [];

    public event Action<TipoSorteo>? SorteoElegido;

    protected override void Construir()
    {
        var sorteos = CatalogoSorteos.Todos;
        _tarjetas = new TarjetaSorteo[sorteos.Length];

        for (int i = 0; i < sorteos.Length; i++)
        {
            var tarjeta = new TarjetaSorteo();
            tarjeta.Configurar(in sorteos[i]);
            _filaTarjetas.AddChild(tarjeta);
            _tarjetas[i] = tarjeta;
        }

        AjustarTarjetas();
    }

    protected override void Conectar()
    {
        _btnVolver.Pressed += Retroceder;
        _areaTarjetas.Resized += AjustarTarjetas;
        foreach (var tarjeta in _tarjetas)
            tarjeta.Elegida += OnTarjetaElegida;
    }

    protected override void Desconectar()
    {
        _btnVolver.Pressed -= Retroceder;
        _areaTarjetas.Resized -= AjustarTarjetas;
        foreach (var tarjeta in _tarjetas)
            tarjeta.Elegida -= OnTarjetaElegida;
    }

    public override void AlMostrar()
    {
        if (!DisplayServer.IsTouchscreenAvailable() && _tarjetas.Length > 0)
            _tarjetas[0].GrabFocus();
    }

    private void OnTarjetaElegida(TipoSorteo tipo) => SorteoElegido?.Invoke(tipo);

    private void AjustarTarjetas()
    {
        int cantidad = _tarjetas.Length;
        if (cantidad == 0)
            return;

        float separacion = _filaTarjetas.GetThemeConstant(Estilos.PropiedadSeparacion);
        Vector2 area = _areaTarjetas.Size;
        float anchoUtil = area.X - separacion * (cantidad - 1);

        float ancho = Utilidades.LadoQueCabe(
            anchoUtil, area.Y,
            unidadesAncho: cantidad, unidadesAlto: Medidas.RelacionAltoTarjeta,
            Medidas.AnchoMinimoTarjeta, Medidas.AnchoMaximoTarjeta);

        var tamano = new Vector2(ancho, MathF.Floor(ancho * Medidas.RelacionAltoTarjeta));
        float proporcionFuente = Medidas.ProporcionFuenteTarjeta / Medidas.RelacionAltoTarjeta;

        foreach (var tarjeta in _tarjetas)
            Utilidades.AplicarTamano(tarjeta, tamano, proporcionFuente);
    }
}
