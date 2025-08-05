using System;

public enum CollisionLayerName
{
    Ball,
    LeftPaddle,
    RightPaddle,
    Wall,
    Goal
}

public static class CollisionLayers
{
    public static int GetLayerNum(CollisionLayerName layerName) =>
        layerName switch
        {
            CollisionLayerName.Ball => 1,
            CollisionLayerName.LeftPaddle => 2,
            CollisionLayerName.RightPaddle => 3,
            CollisionLayerName.Wall => 4,
            CollisionLayerName.Goal => 5,
            _ => throw new ArgumentOutOfRangeException(nameof(layerName), layerName, null)
        };
}