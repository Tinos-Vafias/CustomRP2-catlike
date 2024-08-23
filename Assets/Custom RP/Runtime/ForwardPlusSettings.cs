using UnityEngine;

[System.Serializable]
public struct ForwardPlusSettings
{
	public enum TileSize
	{
		Default, _16 = 16, _32 = 32, _64 = 64, _128 = 128, _256 = 256
	}

	[Tooltip("Tile size in pixels per dimension, default is 64.")]
	public TileSize tileSize;
}
