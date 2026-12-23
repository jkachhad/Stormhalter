using System;
using System.Collections.Generic;
using Kesmai.WorldForge.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Kesmai.WorldForge;

/// <summary>
/// Marks the light sources of a region on the map: where each light stands, how high it is and how far it
/// reaches, laid out as the game client draws them.
/// </summary>
/// <remarks>
/// A tile's on-screen bounds are the client's 55-unit cell, so a light's ground point is the tile's top-left
/// corner plus its <see cref="LightSource.X"/> and <see cref="LightSource.Y"/>. The client draws a point that
/// stands <see cref="LightSource.Height"/> units high that many units up and to the left of its ground point,
/// which is where the flame appears on a sprite.
/// </remarks>
public static class LightMarkers
{
	private const int MaxProviderNesting = 8;

	/// <summary>
	/// Gets the distance, in pixels, within which a press picks a light's handle.
	/// </summary>
	public const float PickDistance = 8f;

	private static readonly Color _outline = Color.Black;
	private static readonly Color _offColor = Color.FromNonPremultiplied(160, 160, 160, 255);

	/// <summary>
	/// Gets the light sources on the tile, including those wrapped by segment components and templates.
	/// </summary>
	public static void GetLights(IList<IComponentProvider> providers, List<LightSource> lights)
	{
		for (var index = 0; index < providers.Count; index++)
			GetLights(providers[index], 0, lights);
	}

	private static void GetLights(IComponentProvider provider, int depth, List<LightSource> lights)
	{
		if (provider is LightSource light)
		{
			lights.Add(light);
			return;
		}

		// terrain components hold no others, and wrappers only nest a few levels; the limit guards
		// against a template that contains itself.
		if (provider is TerrainComponent || depth >= MaxProviderNesting)
			return;

		// only descend into wrappers. brushes, like terrain components, yield themselves from GetComponents.
		foreach (var component in provider.GetComponents())
		{
			if (!ReferenceEquals(component, provider))
				GetLights(component, depth + 1, lights);
		}
	}

	/// <summary>
	/// Gets the screen positions of the light's ground point and of its flame, for the tile at (x, y).
	/// </summary>
	public static (Vector2 Ground, Vector2 Flame) GetPoints(WorldGraphicsScreen screen, Rectangle viewRectangle,
		int x, int y, LightSource light)
	{
		var zoom = screen.ZoomFactor;
		var tileBounds = screen.GetRenderRectangle(viewRectangle, x, y);

		var ground = new Vector2(tileBounds.X + (light.X * zoom), tileBounds.Y + (light.Y * zoom));
		var flame = ground - new Vector2(light.Height * zoom);

		return (ground, flame);
	}

	/// <summary>
	/// Gets the light's position within the tile at (x, y) that puts its flame at the screen position.
	/// </summary>
	public static Vector2 GetOffset(WorldGraphicsScreen screen, Rectangle viewRectangle, int x, int y,
		LightSource light, Vector2 flame)
	{
		var zoom = screen.ZoomFactor;
		var tileBounds = screen.GetRenderRectangle(viewRectangle, x, y);

		return new Vector2(((flame.X - tileBounds.X) / zoom) + light.Height,
			((flame.Y - tileBounds.Y) / zoom) + light.Height);
	}

	/// <summary>
	/// Draws the light's marker: its reach, its ground point, and a handle at its flame.
	/// </summary>
	public static void Draw(SpriteBatch spriteBatch, WorldGraphicsScreen screen, Vector2 ground, Vector2 flame,
		LightSource light, bool highlighted)
	{
		var color = light.IsOff ? _offColor : new Color(light.Color.R, light.Color.G, light.Color.B);

		if (!light.IsOff)
		{
			// whole pixels, so the circle cache keeps one outline per radius on screen.
			var radius = (float)Math.Round(light.Radius * screen.ZoomFactor);

			if (radius >= 2f)
			{
				var sides = Math.Clamp((int)(radius / 4f), 16, 64);

				spriteBatch.DrawCircle(ground, radius, sides, color * 0.6f);
			}
		}

		spriteBatch.DrawLine(ground, flame, color * 0.9f);
		spriteBatch.FillRectangle(new Rectangle((int)ground.X - 2, (int)ground.Y - 2, 4, 4), color);

		var handle = new Rectangle((int)flame.X - 4, (int)flame.Y - 4, 9, 9);

		spriteBatch.FillRectangle(handle, light.IsOff ? Color.Black : color);
		spriteBatch.DrawRectangle(handle, highlighted ? Color.White : _outline);

		if (light.IsOff)
		{
			// an unlit light only turns off the tile's terrain lights: cross out its handle.
			spriteBatch.DrawLine(new Vector2(handle.Left, handle.Top), new Vector2(handle.Right, handle.Bottom), _offColor);
			spriteBatch.DrawLine(new Vector2(handle.Left, handle.Bottom), new Vector2(handle.Right, handle.Top), _offColor);
		}
		else if (light.Replace)
		{
			// a ring shows the light takes the place of the tile's terrain lights.
			var ring = new Rectangle(handle.X - 3, handle.Y - 3, handle.Width + 6, handle.Height + 6);

			spriteBatch.DrawRectangle(ring, color);
		}
	}
}
