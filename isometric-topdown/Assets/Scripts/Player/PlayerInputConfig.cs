using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputConfig", menuName = "Input/Player Input Config")]
public sealed class PlayerInputConfig : ScriptableObject
{
    [SerializeField] private InputActionProperty moveAction;

    public InputAction MoveAction => moveAction.action;
}
