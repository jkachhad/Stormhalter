# Lights

This guide explains how to place lights on a map in WorldForge: what a light does in the game, what each of its settings means, and how to move it into place.

## The Short Version

- Find the **Lights** category in the component palette and draw a **Light Source** (or one of the ready-made lights) onto a tile, as you would any other component.
- Pick the **Light** tool (the flame) and drag the light's square handle onto the spot where the light should appear, such as the flame of a torch sprite.
- Select the tile with the arrow tool to change the light's colour, brightness and reach in the component panel.
- Torches, braziers and campfires already give off light without one. To recolour such a light or put it out, add a Light Source with **Replace** ticked to the same tile.

## What a Light Does

The game client draws the world with light and shade. In daylight there are no lights. At dawn, sunrise and sundown they shine part way, and at night they shine at full strength. For now every region follows the time of day, underground ones included.

A light brightens the floor, walls, creatures and players around it in its colour, strongest close to it and fading out to the edge of its reach. Lights also shine through walls, so a light just behind a wall brightens the floor on the other side too. Keep that in mind near thin walls.

A light is sent to the player with its tile, so it shines only while its tile is on the player's screen.

Terrain that glows on its own gives off light wherever it is drawn: torches, braziers, campfires, fireplaces and the like. You don't need a Light Source for those. Their lights are set per terrain in `Content/Data/TerrainSurfaces-External.xml`, and the notes at the top of that file explain them. Use a Light Source for a light that belongs to one spot on one map, or to change a terrain's own light on one tile.

## Settings

Select the tile with the arrow tool. The component panel lists the Light Source with these settings:

| Setting | Default | What it does |
| --- | --- | --- |
| Color | white | The light's colour. The fourth slider (transparency) does nothing for a light. |
| Intensity | 1 | How bright the light is at its source. 0 gives no light at all. |
| Radius | 150 | How far the light reaches. A tile is 55 across, so 150 is a little under three tiles. |
| Height | 20 | How high above the ground the light stands. A low light makes a small, bright pool on the floor; a higher one spreads further and lights walls and figures more. |
| Flicker | 0 | How much the light flickers, from 0 (steady) to 1 (it can dim all the way at times). |
| X, Y | 27.5, 27.5 | Where the light stands on its tile, measured from the tile's top-left corner. 0 to 55 is inside the tile; 27.5 is the middle. |
| Replace | off | Turns off the light the tile's own terrain gives off, such as a torch's, so only the tile's Light Sources shine. |
| Comment | | A note for other authors, as on any component. |

Light falls off quickly. As a guide, the **Campfire Light** (intensity 3, radius 260, height 30) lights a pool about two tiles around the fire at night.

## Ready-made Lights

The **Lights** category has these, matched to the game's own fires:

| Name | Colour | Intensity | Radius | Height | Flicker |
| --- | --- | --- | --- | --- | --- |
| Light Source | white | 1 | 150 | 20 | 0 |
| Torch Light | warm orange | 2 | 220 | 33 | 0.25 |
| Campfire Light | orange | 3 | 260 | 30 | 0.25 |
| Brazier Light | orange | 1.8 | 200 | 20 | 0.25 |
| Green Brazier Light | green | 1.2 | 180 | 20 | 0.25 |
| Blue Brazier Light | blue | 1.2 | 180 | 20 | 0.25 |
| Candle Light | pale yellow | 1.6 | 180 | 22 | 0.12 |
| No Terrain Light | | 0 | | | |

**No Terrain Light** has Replace ticked and gives no light: put it on a tile to make the torch or brazier there unlit.

Drawing a Light Source onto a tile replaces any Light Source already on it. Hold Shift while drawing to add another one instead.

## Placing a Light

A light has no picture of its own, so WorldForge marks it on the map:

- a **square handle** where the light appears, in the light's colour,
- a **small dot** on the ground below it, with a line between the two,
- a **circle** around the dot showing how far the light reaches.

The handle sits up and to the left of the dot by the light's height, because that is where the game draws something that stands that high. So drag the handle onto the flame of the sprite. The game then lights the scene from that flame.

Two more marks:

- A ring around the handle means the light has Replace ticked and takes the place of the tile's own light.
- A grey, crossed-out handle with no circle is a light with intensity 0 (such as No Terrain Light). It only turns the tile's own light off.

To move a light, pick the **Light** tool and drag its handle or its dot. The light keeps its height and snaps to half units. It can stand outside its tile, up to a tile away on every side. A torch on an east-west wall, for example, stands just in front of the wall's face, below its tile: X 23, Y 62, Height 33. Right-drag pans the map, as with the arrow tool, and Escape goes back to the arrow tool. Each drag is one step to undo.

Only a Light Source placed on the tile itself can be dragged. One inside a segment component or a template is marked too, but it is shared by every tile that uses it, so change it in the component or template instead.

The **Mark light sources** button in the Visibility toolbar shows or hides the marks. They are shown while the Light tool is picked either way.

## Before You Use Them

A segment with Light Sources needs a game server and game client from the release that adds them. An older server can't load the segment, so don't merge segment changes that use Light Sources until that release is live.

An older WorldForge doesn't know Light Sources and leaves them out when it saves a segment. Update WorldForge before you edit a segment that has them.
