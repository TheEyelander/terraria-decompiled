using System;
using Microsoft.Xna.Framework;

namespace Terraria;

public struct SceneMetricsScanSettings
{
	public Nullable VisualScanArea;

	public Vector2 BiomeScanCenterPositionInWorld;

	public bool ScanNPCPositions;

	public Player PerspectivePlayer;
}
