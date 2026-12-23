using System;
using System.Collections.Generic;
using System.Windows.Input;
using CommonServiceLocator;
using CommunityToolkit.Mvvm.Messaging;
using DigitalRune.Game.Input;
using DigitalRune.Mathematics.Algebra;
using Kesmai.WorldForge.Editor;
using Kesmai.WorldForge.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Kesmai.WorldForge;

/// <summary>
/// Moves light sources: drag a light's handle (at its flame) or its ground point to place it within its tile.
/// The light keeps its height. Right-drag pans the map.
/// </summary>
public class LightTool : Tool
{
	/// <summary>
	/// The farthest a light can stand outside its tile, in world units, so it can sit just in front of a wall.
	/// </summary>
	private const float MinimumOffset = -55f;
	private const float MaximumOffset = 110f;

	private readonly List<LightSource> _lights = new List<LightSource>();

	private LightSource _hovered;

	private LightSource _dragged;
	private SegmentTile _draggedTile;
	private Vector2 _grabOffset;
	private MapEdit _edit;

	private Vector2F _panStart;
	private Vector2F _panDelta;
	private bool _isPanning;

	/// <summary>
	/// Gets the light under the mouse, or the one being dragged.
	/// </summary>
	public LightSource Highlighted => _dragged ?? _hovered;

	public LightTool() : base("Light", @"Editor-Icon-Light")
	{
	}

	public override void OnDeactivate()
	{
		EndDrag();

		_hovered = null;
		_cursor = Cursors.Arrow;

		base.OnDeactivate();
	}

	public override void OnHandleInput(WorldPresentationTarget target, IInputService inputService)
	{
		base.OnHandleInput(target, inputService);

		if (inputService.IsMouseOrTouchHandled)
			return;

		var services = ServiceLocator.Current;
		var presenter = services.GetInstance<ApplicationPresenter>();
		var regionToolbar = services.GetInstance<RegionToolbar>();

		var worldScreen = target.WorldScreen;
		var region = target.Region;

		if (region is null)
			return;

		if (!inputService.IsKeyboardHandled && inputService.IsReleased(Keys.Escape))
		{
			regionToolbar.SelectTool(null);
			inputService.IsKeyboardHandled = true;
			return;
		}

		if (HandlePan(worldScreen, presenter, inputService))
			return;

		var mouse = new Vector2(_position.X, _position.Y);
		var viewRectangle = worldScreen.GetViewRectangle();

		if (_dragged != null)
		{
			if (inputService.IsDown(MouseButtons.Left))
			{
				var offset = LightMarkers.GetOffset(worldScreen, viewRectangle, _draggedTile.X, _draggedTile.Y,
					_dragged, mouse - _grabOffset);

				var x = Math.Clamp(MathF.Round(offset.X * 2f) / 2f, MinimumOffset, MaximumOffset);
				var y = Math.Clamp(MathF.Round(offset.Y * 2f) / 2f, MinimumOffset, MaximumOffset);

				if (x != _dragged.X || y != _dragged.Y)
				{
					_dragged.X = x;
					_dragged.Y = y;

					worldScreen.InvalidateRender();
				}
			}
			else
			{
				EndDrag();
				worldScreen.InvalidateRender();
			}

			inputService.IsMouseOrTouchHandled = true;
			return;
		}

		var (hovered, hoveredTile) = Pick(worldScreen, region, viewRectangle, mouse);

		if (!ReferenceEquals(hovered, _hovered))
		{
			_hovered = hovered;
			worldScreen.InvalidateRender();
		}

		_cursor = (hovered != null) ? Cursors.Hand : Cursors.Arrow;

		if (hovered != null && inputService.IsPressed(MouseButtons.Left, false))
		{
			_dragged = hovered;
			_draggedTile = hoveredTile;

			// keep the light where it was grabbed, relative to the mouse, measured from the flame.
			var (_, flame) = LightMarkers.GetPoints(worldScreen, viewRectangle, hoveredTile.X, hoveredTile.Y, hovered);

			_grabOffset = mouse - flame;

			_edit = presenter.History.Begin("Move light");
			_edit.Capture(region, hoveredTile.X, hoveredTile.Y);

			_cursor = Cursors.SizeAll;

			inputService.IsMouseOrTouchHandled = true;
		}
	}

	/// <summary>
	/// Finds the light whose handle or ground point is nearest the mouse. Only lights placed on the tile itself
	/// can be moved: one inside a segment component or template is shared by every tile that uses it.
	/// </summary>
	private (LightSource Light, SegmentTile Tile) Pick(WorldGraphicsScreen worldScreen,
		SegmentRegion region, Rectangle viewRectangle, Vector2 mouse)
	{
		var bestLight = default(LightSource);
		var bestTile = default(SegmentTile);
		var bestDistance = LightMarkers.PickDistance;

		// a light can stand outside its tile, so look a tile beyond the view on every side.
		for (var vx = viewRectangle.Left - 1; vx <= viewRectangle.Right + 1; vx++)
		for (var vy = viewRectangle.Top - 1; vy <= viewRectangle.Bottom + 1; vy++)
		{
			var tile = region.GetTile(vx, vy);

			if (tile is null)
				continue;

			_lights.Clear();

			foreach (var provider in tile.Providers)
			{
				if (provider is LightSource light)
					_lights.Add(light);
			}

			foreach (var light in _lights)
			{
				var (ground, flame) = LightMarkers.GetPoints(worldScreen, viewRectangle, vx, vy, light);
				var distance = Math.Min(Vector2.Distance(mouse, flame), Vector2.Distance(mouse, ground));

				if (distance <= bestDistance)
				{
					bestDistance = distance;
					bestLight = light;
					bestTile = tile;
				}
			}
		}

		_lights.Clear();

		return (bestLight, bestTile);
	}

	private void EndDrag()
	{
		if (_edit != null && _edit.Commit())
		{
			// the component panel shows the light's position; let it refresh like after an undo.
			WeakReferenceMessenger.Default.Send(new MapEditApplied(_edit));
		}

		_edit = null;
		_dragged = null;
		_draggedTile = null;
	}

	/// <summary>
	/// Pans the map while the right button is dragged, as the arrow tool does.
	/// </summary>
	private bool HandlePan(WorldGraphicsScreen worldScreen, ApplicationPresenter presenter, IInputService inputService)
	{
		var currentPosition = inputService.MousePosition;

		if (inputService.IsDown(MouseButtons.Right))
		{
			if (_panStart != Vector2F.Zero)
			{
				_panDelta = worldScreen.CameraDrag = currentPosition - _panStart;

				if (_panDelta.Magnitude > 2.0f)
					_isPanning = true;

				inputService.IsMouseOrTouchHandled = true;
				return true;
			}

			_panStart = currentPosition;
			return false;
		}

		var wasPanning = _isPanning;

		if (_isPanning)
		{
			var unit = presenter.UnitSize * worldScreen.ZoomFactor;

			worldScreen.CameraLocation -= new Vector2F(_panDelta.X / unit, _panDelta.Y / unit);
			worldScreen.CameraDrag = Vector2F.Zero;

			inputService.IsMouseOrTouchHandled = true;
		}

		_panStart = Vector2F.Zero;
		_panDelta = Vector2F.Zero;
		_isPanning = false;

		return wasPanning;
	}
}
