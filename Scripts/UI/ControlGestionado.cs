using Godot;

namespace Bonostar.UI;

/// <summary>
/// Base con ciclo de vida simétrico de suscripciones:
/// se conecta al estar listo o al volver a entrar en el árbol y se desconecta siempre al salir.
/// Así ningún delegado sobrevive al nodo, aunque se reparente o se libere.
/// </summary>
public abstract partial class ControlGestionado : Control
{
    private bool _conectado;

    public override void _Ready()
    {
        Construir();
        ConectarUnaVez();
    }

    public override void _EnterTree()
    {
        if (IsNodeReady())
            ConectarUnaVez();
    }

    public override void _ExitTree()
    {
        if (!_conectado)
            return;

        Desconectar();
        _conectado = false;
    }

    /// <summary>Crea nodos por código. Se ejecuta una sola vez, antes de <see cref="Conectar"/>.</summary>
    protected virtual void Construir() { }

    /// <summary>Suscribe señales y eventos.</summary>
    protected abstract void Conectar();

    /// <summary>Deshace exactamente lo que hizo <see cref="Conectar"/>.</summary>
    protected abstract void Desconectar();

    private void ConectarUnaVez()
    {
        if (_conectado)
            return;

        Conectar();
        _conectado = true;
    }
}
