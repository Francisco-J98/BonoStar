using System;

namespace Bonostar.UI;

/// <summary>Pantalla completa gestionada por <see cref="App"/>.</summary>
public abstract partial class Pantalla : ControlGestionado
{
    /// <summary>El usuario quiere retroceder (botón Volver, Atrás de Android o Escape).</summary>
    public event Action? VolverSolicitado;

    /// <summary>Se llama justo después de hacerse visible.</summary>
    public virtual void AlMostrar() { }

    /// <summary>Se llama justo antes de ocultarse. Debe detener cualquier trabajo en curso.</summary>
    public virtual void AlOcultar() { }

    /// <summary>Retrocede desde fuera (navegación del sistema).</summary>
    public void Retroceder() => VolverSolicitado?.Invoke();
}
