using System;
using Bonostar.Dominio;
using Godot;

namespace Bonostar.UI;

/// <summary>
/// Estrategia de visualización de un formato de sorteo.
/// <see cref="PantallaSorteo"/> trabaja solo con esta interfaz y no conoce el tipo de tablero.
/// </summary>
public interface ITablero
{
    /// <summary>Prepara las casillas para unas reglas y borra la combinación anterior.</summary>
    void Configurar(in ReglasSorteo reglas);

    /// <summary>Genera una combinación nueva y la marca. Se llama en cada paso de la animación: no debe reservar memoria.</summary>
    void GenerarSiguiente(Random rng);

    /// <summary>Texto de la combinación marcada, o vacío si aún no hay ninguna.</summary>
    string DescribirCombinacion();

    /// <summary>Recalcula el tamaño de las casillas para el área disponible.</summary>
    void AjustarA(Vector2 area);
}
