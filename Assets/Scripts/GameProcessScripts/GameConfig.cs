using UnityEngine;

namespace Lines
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [field: SerializeField] public int InitialNumberOfBalls { get; private set; }
        [field: SerializeField] public int NumberOfBallsPerTurn { get; private set; }
        [field: SerializeField] public int MinimumBallsInLine { get; private set; }
        [field: SerializeField] public int WidthOfMap { get; private set; }
        [field: SerializeField] public int HeightOfMap { get; private set; }
        [field: SerializeField] public string[] SetNames { get; private set; }

        [field: SerializeField] public int InitialScoreForStraightLine { get; private set; }
        [field: SerializeField] public int InitialScoreForDiagonalLine { get; private set; }
        [field: SerializeField] public int ScoreForAdditionalBallInStraightLine { get; private set; }
        [field: SerializeField] public int ScoreForAdditionalBallInDiagonalLine { get; private set; }

    }
}
