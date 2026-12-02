using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using Kesmai.Server.Accounting;
using Kesmai.Server.Engines.Commands;
using Kesmai.Server.Engines.Gumps;
using Kesmai.Server.Game;
using Kesmai.Server.Network;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Server.Items;

public class Book : ItemEntity
{
	private string _publicationId;
	
	/// <inheritdoc />
	public override int Weight => 5;

	/// <inheritdoc />
	public override int LabelNumber => 6000011;

	/// <inheritdoc />
	public override int Category => ItemCategory.Miscellaneous.Id;

	/// <inheritdoc />
	/// <remarks>Its title and author show to anyone, so there's nothing to identify.</remarks>
	public override bool RequiresIdentification => false;

	/// <summary>
	/// Gets or sets the publication id, the publication's entry id in the library collection.
	/// </summary>
	[CommandProperty(AccessLevel.GameMaster)]
	public string PublicationId
	{
		get => _publicationId;
		set
		{
			var oldValue = _publicationId;
			var newValue = value;

			if (oldValue != newValue)
			{
				_publicationId = newValue;
				
				if (Library.TryGetPublication(_publicationId, out var libraryBook))
					Publication = libraryBook;
			}
		}
	}

	/// <summary>
	/// Gets the publication.
	/// </summary>
	[CommandProperty(AccessLevel.GameMaster)]
	public Publication Publication { get; set; }

	public override int ItemId
	{
		get
		{
			if (Publication is not null)
				return Publication.ItemId;

			return base.ItemId;
		}
		set => base.ItemId = value;
	}

	public override ItemQuality Quality
	{
		get
		{
			if (Publication is not null)
				return Publication.Quality;

			return base.Quality;
		}
		set => base.Quality = value;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Book"/> class.
	/// </summary>
	public Book(string publicationId) : base(152)
	{
		PublicationId = publicationId;
	}
	
	/// <summary>
	/// Initializes a new instance of the <see cref="Book"/> class.
	/// </summary>
	public Book(Serial serial) : base(serial)
	{
	}

	/// <inheritdoc />
	public override void GetDescription(List<LocalizationEntry> entries)
	{
		if (Publication is not null)
			entries.Add(new LocalizationEntry(
				6200259, Publication.Title, Publication.Author)); /* [You are looking at a book entitled '{0}' written by {1}.] */
	}

	/// <inheritdoc />
	public override void GetTooltipDescription(List<LocalizationEntry> entries)
	{
		if (Publication is not null)
			entries.Add(new LocalizationEntry(
				6200396, Publication.Title, Publication.Author)); /* a book entitled '{0}' written by {1}. */
	}

	/// <inheritdoc />
	public override ActionType GetAction()
	{
		var parent = Parent;

		if (parent is MobileEntity mobile)
			return ActionType.Look;

		return base.GetAction();
	}
	
	/// <inheritdoc />
	public override bool HandleInteraction(MobileEntity entity, ActionType action)
	{
		if (action != ActionType.Look)
			return base.HandleInteraction(entity, action);

		var publication = Publication;
		
		if (publication is null)
			return false;
		
		if (entity is PlayerEntity player)
		{
			Library.Read(player, publication);

			Delete();
		}

		return false;
	}

	/// <summary>
	/// Serializes this instance into binary data for persistence.
	/// </summary>
	public override void Serialize(SpanWriter writer)
	{
		base.Serialize(writer);

		writer.Write((short)2);	/* version */
		writer.Write(PublicationId);
	}

	/// <summary>
	/// Deserializes this instance from persisted binary data.
	/// </summary>
	public override void Deserialize(ref SpanReader reader)
	{
		base.Deserialize(ref reader);
			
		var version = reader.ReadInt16();

		switch (version)
		{
			case 2:
			{
				PublicationId = reader.ReadString();
				break;
			}
			case 1:
			{
				/* Version 1 saved a numeric publication id. No publication was released under one, so it's dropped. */
				reader.ReadUInt32();
				break;
			}
		}
	}
}

public class BookGump : Gump
{
	/* The rows of pictures already drawn larger. A book's pages are built once and shared by every reader. */
	private static readonly ConditionalWeakTable<GumpControl, string> _scaledRows = new();

	private readonly PlayerEntity _player;
	private readonly Publication _publication;
	private readonly PublicationRecord _record;

	private readonly int _currentPage;

	/// <summary>
	/// Gets the page on the left of the open book. The page on the right follows it.
	/// </summary>
	public int CurrentPage => _currentPage;

	/// <summary>
	/// Initializes a new instance of the <see cref="BookGump"/> class, open where the reader left it, or at
	/// <paramref name="page"/>.
	/// </summary>
	public BookGump(PlayerEntity player, Publication publication, PublicationRecord record = default, int? page = default)
	{
		_player = player;
		_publication = publication;

		_record = record ?? Library.GetRecord(player, publication);

		var pageCount = _publication.GetPages().Count();

		/* The book opens two pages at a time, so the left page is an even one, and within the book. */
		var currentPage = Math.Clamp(page ?? (_record is not null ? _record.CurrentPage : 0), 0, Math.Max(pageCount - 1, 0));

		_currentPage = currentPage - (currentPage % 2);

		if (_record is not null)
		{
			_record.CurrentPage = _currentPage;

			/* The book is read once it's open at its last page. */
			if (_currentPage + 2 >= pageCount)
				_record.Complete();
		}

		Style = "Client-Book-Frame-Default";
		
		Overlay = true;
		CanDrag = true;
		
		var stackPanel = new StackPanel
		{
			Style = "Client-Pages-Frame-Default",
			
			Orientation = Orientation.Horizontal,
			
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
		};
		
		var leftPanel = new StackPanel
		{
			Name = "leftPage",
			Style = "Client-Page-Left-Default",
		};
		var rightPanel = new StackPanel
		{
			Name = "rightPage",
			Style = "Client-Page-Right-Default",
		};
		
		stackPanel.Children.Add(leftPanel);
		stackPanel.Children.Add(rightPanel);
		
		Children.Add(stackPanel);
		
		/* get the right page. */
		var leftPage = _publication.GetPage(_currentPage);
		var rightPage = _publication.GetPage(_currentPage + 1);
		
		if (leftPage is not null)
			leftPanel.Children.Add(leftPage);
		
		if (rightPage is not null)
			rightPanel.Children.Add(rightPage);

		/* Book text is dark on the page, as a scroll's is, and paragraphs are nearly twice a scroll's size because the
		 * book is drawn at twice the size of its art. 20 still fits the longest page, the introduction's 147 words.
		 * Other text, such as a title on a page laid out by hand, keeps its size. */
		foreach (var shown in new[] { leftPage, rightPage })
		{
			if (shown is null)
				continue;

			foreach (var control in shown.Children)
			{
				/* Pictures in a row are drawn at twice their size too, or smaller when the row would be wider than a
				 * page. */
				if (control is StackPanel row)
				{
					var pictures = row.Children.Where(picture => picture is ItemSprite or BodySprite or TerrainImage).ToList();

					if (pictures.Count > 0 && _scaledRows.TryAdd(row, String.Empty))
					{
						var scale = Math.Min(2.0, 500.0 / pictures.Sum(picture => picture.Width));

						foreach (var picture in pictures)
						{
							picture.Width = (int)(picture.Width * scale);
							picture.Height = (int)(picture.Height * scale);
						}
					}

					continue;
				}

				if (control is not TextBlock text)
					continue;

				text.Stroke = default;
				text.Foreground = Color.Black;
				text.FontStyle = MSDFStyle.Regular;

				if (text.WrapText)
					text.FontSize = 20;
			}
		}

		/* The buttons sit over the pages, at the bottom corners of the book and in its top right corner. The book
		 * is drawn at twice the size of its art, so they are too. */
		if (_currentPage > 0)
		{
			Children.Add(new Button
			{
				Name = "previous",
				Style = "Cleric-Button-PageLeft",

				X = 100, Y = 930,
				Width = 54, Height = 72,

				Click = _ => Turn(_currentPage - 2),
			});
		}

		if (_currentPage + 2 < pageCount)
		{
			Children.Add(new Button
			{
				Name = "next",
				Style = "Cleric-Button-PageRight",

				X = 1250, Y = 930,
				Width = 54, Height = 72,

				Click = _ => Turn(_currentPage + 2),
			});
		}

		Children.Add(new TextureButton
		{
			Name = "close",
			Style = "Client-Scroll-Frame-Close",

			X = 1340, Y = 20,
			Width = 48, Height = 48,

			Click = _ => _player.CloseGump(this),
		});
	}

	/// <summary>
	/// Opens the book at another two pages, in place of this window.
	/// </summary>
	private void Turn(int page)
	{
		_player.CloseGump(this);
		_player.SendGump(new BookGump(_player, _publication, _record, page));
	}
}

public class ScrollGump : Gump
{
	private readonly PlayerEntity _player;
	private readonly Publication _publication;
	
	/// <summary>
	/// Initializes a new instance of the <see cref="ScrollGump"/> class.
	/// </summary>
	public ScrollGump(PlayerEntity player, Publication publication)
	{
		_player = player;
		_publication = publication;

		Style = "Client-Scroll-Frame-Default";
		
		Overlay = true;
		CanDrag = true;
		
		var stackPanel = new StackPanel
		{
			Height = 561 - 30,
		};
		
		Children.Add(stackPanel);
		
		// header panel
		var headerPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Stretch,
		};

		var titlePanel = new StackPanel
		{
			Style = "Client-Scroll-Frame-Header",
			HorizontalAlignment = HorizontalAlignment.Stretch,
		};

		var titleText = new TextBlock
		{
			Text = _publication.Title,

			FontSize = 14,
			Foreground = Color.Black,

			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Bottom,
		};

		var closeButton = new TextureButton
		{
			Name = "close",
			Style = "Client-Scroll-Frame-Close",
			
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,

			Click = _ => _player.CloseGump(this),
		};

		titlePanel.Children.Add(titleText);

		headerPanel.Children.Add(titlePanel);
		headerPanel.Children.Add(closeButton);
		
		// content
		var scrollViewer = new ScrollViewer
		{
			Style = "Client-Scroll-ScrollViewer",
			
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			
			HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
			VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
			
			Margin = new Rectangle(0, 10, 0, 10),
		};

		var contentPanel = new StackPanel
		{
			Width = 388 - 45,
		};
		
		// page
		var page = _publication.GetPage(0);

		if (page is not null)
		{
			foreach (var text in page.Children)
			{
				text.Stroke = default(Color);
				text.Foreground = Color.Black;
				text.FontStyle = MSDFStyle.Regular;
			}

			contentPanel.Children.Add(page);
		}
		
		scrollViewer.Content = contentPanel;
		
		stackPanel.Children.Add(headerPanel);
		stackPanel.Children.Add(scrollViewer);
	}
}