using UnityEngine;

namespace Lines
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [field: SerializeField] public int InitialNumberOfBalls { get; private set; }
        [field: SerializeField] public int NumberOfBallsPerTurn { get; private set; }
        [field: SerializeField] public int WidthOfMap { get; private set; }
        [field: SerializeField] public int HeightOfMap { get; private set; }
    }
}
