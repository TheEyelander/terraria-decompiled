using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary;

public class SpawnConditionDecorativeOverlayInfoElement : IBestiaryInfoElement, IBestiaryBackgroundOverlayAndColorProvider
{
	private string _overlayImagePath;

	private Nullable _overlayColor;

	public float DisplayPriority { get; set; }

	public SpawnConditionDecorativeOverlayInfoElement(string overlayImagePath = null, Nullable overlayColor = null)
	{
		_overlayImagePath = overlayImagePath;
		_overlayColor = overlayColor;
	}

	public Asset<Texture2D> GetBackgroundOverlayImage()
	{
		if (_overlayImagePath == null)
		{
			return null;
		}
		return Main.Assets.Request<Texture2D>(_overlayImagePath, (AssetRequestMode)1);
	}

	public Nullable GetBackgroundOverlayColor()
	{
		return _overlayColor;
	}

	public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
	{
		return null;
	}
}
