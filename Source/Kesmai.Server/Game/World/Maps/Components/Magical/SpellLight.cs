using System;
using System.Drawing;
using System.Linq;

namespace Kesmai.Server.Game;

/// <summary>
/// The light a Light spell leaves where it's cast, for a time. It changes nothing in the game: the game client draws
/// it, at night, as it draws a torch's light. By day lights don't show.
/// </summary>
public class SpellLight : LightSource
{
	/// <summary>
	/// The light's color: white, a little warm, so it shows beside the blue of night.
	/// </summary>
	private static readonly Color _lightColor = Color.FromArgb(255, 248, 230);

	/// <summary>
	/// Gets whether the light reaches the tiles around its own, as a stronger spell's does.
	/// </summary>
	public bool Wide { get; }

	/// <summary>
	/// Initializes a light that pools on its own tile, or, when <paramref name="wide"/>, stands higher and reaches the
	/// eight tiles around it.
	/// </summary>
	private SpellLight(bool wide) : base(_lightColor, wide ? 4.5f : 3.5f, wide ? 320 : 200, wide ? 100 : 60)
	{
		Wide = wide;
	}

	/// <summary>
	/// Lights <paramref name="segmentTile"/> for <paramref name="duration"/>. A light an earlier spell left on the
	/// tile goes out, so casting again starts the time again rather than adding light.
	/// </summary>
	public static void Shine(SegmentTile segmentTile, bool wide, TimeSpan duration)
	{
		PutOut(segmentTile);
		Place(segmentTile, new SpellLight(wide), duration);
	}

	/// <summary>
	/// Puts out the light a Light spell left on <paramref name="segmentTile"/>, as Darkness does.
	/// </summary>
	public static void PutOut(SegmentTile segmentTile)
	{
		foreach (var light in segmentTile.GetComponents<SpellLight>().ToList())
			segmentTile.Remove(light);
	}
}
