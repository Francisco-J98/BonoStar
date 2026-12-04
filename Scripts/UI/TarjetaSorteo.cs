using System;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>Botón grande con el icono oficial y el nombre de un sorteo.</summary>
public sealed partial class TarjetaSorteo : Button
{
    public TipoSorteo Tipo { get; private set; }

    /// <summary>Se lanza al pulsar la tarjeta, con el sorteo que representa.</summary>
    public event Action<TipoSorteo>? Elegida;

    public void Configurar(in ReglasSorteo reglas)
    {
        Tipo = reglas.Tipo;
        Text = reglas.Nombre;
        TooltipText = reglas.Descripcion;
        Icon = GD.Load<Texture2D>(reglas.RutaIcono);
        ExpandIcon = true;
        IconAlignment = HorizontalAlignment.Center;
        VerticalIconAlignment = VerticalAlignment.Top;
        ThemeTypeVariation = Estilos.Tarjeta;
        TextureFilter = TextureFilterEnum.LinearWithMipmaps;
        FocusMode = FocusModeEnum.All;
    }

    // Sobrescribir el virtual evita conectar la señal Pressed: no hay suscripción que liberar.
    public override void _Pressed() => Elegida?.Invoke(Tipo);
}
