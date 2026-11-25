using UnityEngine;

namespace AdventureGame.Player
{
    /// <summary>
    /// Decoupled interface defining player control inputs.
    /// Allows swapping between New Input System, Legacy Input, or AI bots without modifying player logic.
    /// </summary>
    public interface IPlayerInput
    {
        Vector2 MoveInput { get; }
        Vector2 LookInput { get; }
        bool JumpTriggered { get; }
        bool SprintHeld { get; }
    }
}
