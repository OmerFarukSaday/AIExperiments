using UnityEngine;

public static class Settings
{
    public enum Difficulties
    {
        Easy,
        Normal,
        Hard
    }
    public static int MazeWidth; //Recommended maximum value is 100, anything higher may cause lagging.
    public static int MazeHeight; //Recommended maximum value is 100, anything higher may cause lagging.
    public static Difficulties Difficulty;
}