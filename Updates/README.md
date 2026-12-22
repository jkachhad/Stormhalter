# Updates

Stormhalter's patch notes, one file per patch. Players read them at https://www.stormhalter.com/updates/. The page is
rebuilt at every server start, and a patch shows once the server or client it ships is live, so notes merged before a
release stay hidden until the restart that releases it.

Each segment keeps its own notes in its own repository's `Updates/` folder, with a section per segment.

The notes are for players. Put in only what players will notice in the game: something they see, do or get
differently. Leave out everything else, however much work it was: tests, tools, documentation, how the servers run,
groundwork for later features, fixes for problems no player ran into, staff commands and changes for segment authors.

## A patch

Name the file after the patch's full version, for example `Updates/0.119.2.0.md`, and write it in the pull request
that raises the version:

```
---
version: 0.119.2.0
date: 2026-11-20
---
Tidier item tooltips, and class rings that work as soon as you absorb a ring.

## Client
- The item tooltip settings on the `UI` tab are now together on the `Item Tooltips` line.
  - `Delay` sets how long the mouse rests on an item before its tooltip opens.

## Server
- Absorbing a Dexterity Ring into a class ring now raises your Dexterity straight away, without putting the class ring on again.
```

`date` is the day the patch goes live, at the 22:00 Pacific restart.

The line under the front matter is the summary: the patch in one sentence, the way you'd tell another player. The
page shows it at the top of the patch, and the announcement in Discord uses it. Keep it to one line, under 200
characters.

The page labels each patch from its version; you never write a label:

| Version | Label |
| --- | --- |
| Ends in .0 (`0.119.2.0`) | **Release**: everyone updates |
| A revision with a `Client` or `WorldForge` section | **Optional**: a client revision you can skip |
| A revision with a `Server` section | **Hotfix**: a server revision, nothing to download |

## Content between patches

Content that goes live on its own gets a file named after the day and a short title, for example
`Updates/2026-11-02-winter-art.md`, with `title:` instead of `version:`. The page labels it an **Update**.

## Sections

One `## <section>` for each part that changed, in this order, leaving out the rest:

1. `Client`: windows, settings, chat, macros, the updater.
2. `Content`: art, sounds and other game content.
3. `WorldForge`: the map editor, which ships with the Windows client.
4. `Server`: gameplay (menus, NPCs, pets, spells, items, quests) and its fixes.

The page shows `Client`, `Content` and `Server` as one list of changes, in that order, so players don't need to know
which part a change came with. Put each change in the section of the part that ships it, and start each section with
what players will notice most. Older notes also have `Staff` and `Collaborators` sections; new notes leave them out.

## Screenshots

A change players can see (a window, a menu, a setting, an item or creature) can show it in a screenshot under its
bullet. Put the image in a folder named like the note, beside it (`Updates/0.119.2.0/` for `Updates/0.119.2.0.md`), and
write it on its own line under the change, indented two spaces:

```
## Client
- Right-clicking a chat tab opens a menu: `Rename...`, `Font Size ▸`, `Chat Settings...` and more.
  - `Chat Settings...` opens the chat settings at that tab.
  ![The menu on a chat tab, with `Font Size` open](0.119.2.0/chat-tab-menu.webp)
```

- The text in brackets is the caption players read under the image, and its alt text: say what it shows.
- The page shows it after the change's details. Two or more under one change sit side by side, and a click opens
  one at full size.
- Save it as WebP at quality 90 (`cwebp -q 90`), named in lower case with hyphens; flat windows are sometimes smaller
  lossless. A cropped window is 15–40 KB. The page takes at most 400 KB and 1920 pixels on each side, and every file
  in the folder has to be shown by the note.
- Show what players will see: the new look only, cropped to the change, with no staff windows, debug text or test
  characters' names. A few per patch is plenty.
- This repository is public, so a screenshot is visible here as soon as its note merges, before the patch goes live.

## Writing the notes

Write the way a player would tell another player, not the way a pull request describes the code.

- One change per `- ` bullet, on one line. Put details under it, indented two spaces, at most three levels deep.
- Say what's different now, in plain words. Most fixes read best as "… no longer …" or "… now …": "Searching your
  old corpse after you've been resurrected no longer drops all your gear on the ground." Leave the cause to the pull
  request.
- Name things the way the game shows them: spells, items, menus and NPCs as the game spells them.
- Put commands, menu entries, keys and typed text in backticks, for example `` `Sell ▸` ``. Write an example as
  `(i.e …)`.
- Thank the player who reported a problem or asked for a change, by the name in the report: "(Thanks Brick!)".
- Keep it short. A bullet that needs more than two details is usually two changes.
