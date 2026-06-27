using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "PinballHero/LevelData")]
public class LevelData : ScriptableObject
{
    [System.Serializable]
    public class EnemySpawn
    {
        public Vector2 position;
        public int health = 1;
        public int scoreValue = 100;
    }

    [System.Serializable]
    public class WallSegment
    {
        public Vector2 start;
        public Vector2 end;
    }

    public string levelName = "Level 1";
    public int levelIndex = 1;
    public EnemySpawn[] enemies;
    public WallSegment[] walls;
    public Vector2 ballStartPosition = new Vector2(0, -7f);
}
