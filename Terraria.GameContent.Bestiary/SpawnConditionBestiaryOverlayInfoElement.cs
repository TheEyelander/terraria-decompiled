using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary;

public class SpawnConditionBestiaryOverlayInfoElement : FilterProviderInfoElement, IBestiaryBackgroundOverlayAndColorProvider, IBestiaryPrioritizedElement
{
	private string _overlayImagePath;

	private Nullable _overlayColor;

	public float DisplayPriority { get; set; }

	public float OrderPriority { get; set; }

	public SpawnConditionBestiaryOverlayInfoElement(string nameLanguageKey, int filterIconFrame, string overlayImagePath = null, Nullable overlayColor = null)
		: base(nameLanguageKey, filterIconFrame)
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
}
