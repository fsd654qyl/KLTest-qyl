public enum CellStatus
{
    None,
    O,
    X,
}

public enum GameState
{
    Playing,
    OWin,
    XWin,
    Draw,
}

public enum AiDifficulty
{
    Easy,
    Medium,
    Hard,
}

public enum GameMode
{
    Pvp,
    EasyAi,
    MediumAi,
    HardAi,
}

public static class GlobalConst
{
    public const int BoardSize = 9;

    public static readonly int[,] WinConditions =
    {
        { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, // 横方向
        { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, // 竖方向
        { 0, 4, 8 }, { 2, 4, 6 } // 斜方向
    };

    public const int Center = 4;

    public static readonly int[] Corners = { 0, 2, 6, 8 };
}