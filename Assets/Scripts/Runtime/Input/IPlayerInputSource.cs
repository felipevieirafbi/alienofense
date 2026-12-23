using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public interface IPlayerInputSource
    {
        Vector2 MoveInput { get; }
        bool InteractPressed { get; }
        bool ReturnPressed { get; }
        bool CancelPressed { get; }
        bool SkillQPressed { get; }
        int DraftChoicePressed { get; }
    }
}
