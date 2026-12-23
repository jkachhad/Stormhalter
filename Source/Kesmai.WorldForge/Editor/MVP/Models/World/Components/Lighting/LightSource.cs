using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Xml.Linq;

namespace Kesmai.WorldForge.Models;

/// <summary>
/// A light placed on a tile. It has no sprite: the game client's lit renderer draws its light at dawn, dusk and
/// night. <see cref="TerrainComponent.Color"/> is the light's colour.
/// </summary>
public class LightSource : TerrainComponent
{
	public const float DefaultIntensity = 1f;
	public const float DefaultRadius = 150f;
	public const float DefaultHeight = 20f;
	public const float DefaultFlicker = 0f;
	public const float DefaultOffset = 27.5f;

	private float _intensity = DefaultIntensity;
	private float _radius = DefaultRadius;
	private float _height = DefaultHeight;
	private float _flicker = DefaultFlicker;
	private float _x = DefaultOffset;
	private float _y = DefaultOffset;
	private bool _replace;

	/// <summary>
	/// Gets or sets how bright the light is, from 0 (no light).
	/// </summary>
	[Browsable(true)]
	public float Intensity
	{
		get => _intensity;
		set => SetProperty(ref _intensity, Sanitize(value, 0f, float.MaxValue, DefaultIntensity));
	}

	/// <summary>
	/// Gets or sets how far the light reaches, in world units (55 to a tile).
	/// </summary>
	[Browsable(true)]
	public float Radius
	{
		get => _radius;
		set => SetProperty(ref _radius, (float.IsFinite(value) && value > 0f) ? value : DefaultRadius);
	}

	/// <summary>
	/// Gets or sets how high above the ground the light is, in world units.
	/// </summary>
	[Browsable(true)]
	public float Height
	{
		get => _height;
		set => SetProperty(ref _height, Sanitize(value, 0f, float.MaxValue, DefaultHeight));
	}

	/// <summary>
	/// Gets or sets how much the light flickers, from 0 (steady) to 1.
	/// </summary>
	[Browsable(true)]
	public float Flicker
	{
		get => _flicker;
		set => SetProperty(ref _flicker, Sanitize(value, 0f, 1f, DefaultFlicker));
	}

	/// <summary>
	/// Gets or sets where the light stands across the tile, in world units from the tile's left edge (0 to 55 is
	/// inside the tile).
	/// </summary>
	[Browsable(true)]
	public float X
	{
		get => _x;
		set => SetProperty(ref _x, Sanitize(value, float.MinValue, float.MaxValue, DefaultOffset));
	}

	/// <summary>
	/// Gets or sets where the light stands down the tile, in world units from the tile's top edge (0 to 55 is
	/// inside the tile).
	/// </summary>
	[Browsable(true)]
	public float Y
	{
		get => _y;
		set => SetProperty(ref _y, Sanitize(value, float.MinValue, float.MaxValue, DefaultOffset));
	}

	/// <summary>
	/// Gets or sets whether this tile's own terrain lights (such as a torch's) are turned off, so only the tile's
	/// light sources shine.
	/// </summary>
	[Browsable(true)]
	public bool Replace
	{
		get => _replace;
		set => SetProperty(ref _replace, value);
	}

	/// <summary>
	/// Gets a value indicating whether the light gives no light, only turning off the tile's terrain lights.
	/// </summary>
	public bool IsOff => _intensity <= 0f;

	public LightSource()
	{
	}

	public LightSource(XElement element) : base(element)
	{
		Intensity = GetNumber(element, "intensity", DefaultIntensity);
		Radius = GetNumber(element, "radius", DefaultRadius);
		Height = GetNumber(element, "height", DefaultHeight);
		Flicker = GetNumber(element, "flicker", DefaultFlicker);
		X = GetNumber(element, "x", DefaultOffset);
		Y = GetNumber(element, "y", DefaultOffset);

		var replaceElement = element.Element("replace");

		if (replaceElement != null && bool.TryParse(replaceElement.Value, out var replace))
			Replace = replace;
	}

	/// <summary>
	/// A light has no sprite, so it renders nothing; the region view marks it instead.
	/// </summary>
	public override IEnumerable<ComponentRender> GetRenders()
	{
		yield break;
	}

	public override XElement GetSerializingElement()
	{
		var element = base.GetSerializingElement();

		AddNumber(element, "intensity", _intensity, DefaultIntensity);
		AddNumber(element, "radius", _radius, DefaultRadius);
		AddNumber(element, "height", _height, DefaultHeight);
		AddNumber(element, "flicker", _flicker, DefaultFlicker);
		AddNumber(element, "x", _x, DefaultOffset);
		AddNumber(element, "y", _y, DefaultOffset);

		if (_replace)
			element.Add(new XElement("replace", true));

		return element;
	}

	public override TerrainComponent Clone() => new LightSource(GetSerializingElement());

	private static float GetNumber(XElement element, string name, float defaultValue)
	{
		var numberElement = element.Element(name);

		if (numberElement != null && float.TryParse(numberElement.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
			return value;

		return defaultValue;
	}

	private static void AddNumber(XElement element, string name, float value, float defaultValue)
	{
		if (value != defaultValue)
			element.Add(new XElement(name, value.ToString(CultureInfo.InvariantCulture)));
	}

	private static float Sanitize(float value, float minimum, float maximum, float defaultValue)
	{
		if (!float.IsFinite(value))
			return defaultValue;

		return Math.Clamp(value, minimum, maximum);
	}
}
