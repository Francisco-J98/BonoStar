using System;
using Godot;

namespace Bonostar.UI;

/// <summary>Portada: logo, nombre de la app, Empezar y Salir.</summary>
public sealed partial class PantallaInicio : Pantalla
{
    [Export] private Button _btnEmpezar = null!;
    [Export] private Button _btnSalir = null!;

    public event Action? EmpezarSolicitado;
    public event Action? SalirSolicitado;

    protected override void Conectar()
    {
        _btnEmpezar.Pressed += OnEmpezar;
        _btnSalir.Pressed += OnSalir;
    }

    protected override void Desconectar()
    {
        _btnEmpezar.Pressed -= OnEmpezar;
        _btnSalir.Pressed -= OnSalir;
    }

    public override void AlMostrar()
    {
        if (!DisplayServer.IsTouchscreenAvailable())
            _btnEmpezar.GrabFocus();
    }

    private void OnEmpezar() => EmpezarSolicitado?.Invoke();

    private void OnSalir() => SalirSolicitado?.Invoke();
}
