// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace NeoAxis
{
	/// <summary>
	/// Standard UI element for text drawing.
	/// </summary>
	public class UIText : UIControl, UIText.ISelectionAndCaretData
	{
		//!!!!add CanvasRenderer or Viewport as a key?
		[Browsable( false )]
		public RectangleF[] LastCharacterRectangles { get; set; }

		bool mouseSelecting;
		int mouseSelectingCaretStart;

		///////////////////////////////////////////////

		/// <summary>
		/// The font of rendered text.
		/// </summary>
		[DefaultValue( null )]
		public Reference<FontComponent> Font
		{
			get { if( _font.BeginGet() ) Font = _font.Get( this ); return _font.value; }
			set { if( _font.BeginSet( this, ref value ) ) { try { FontChanged?.Invoke( this ); } finally { _font.EndSet(); } } }
		}
		public event Action<UIText> FontChanged;
		ReferenceField<FontComponent> _font = null;

		/// <summary>
		/// Font size of rendered text.
		/// </summary>
		[DefaultValue( "Screen 0.02" )]
		public Reference<UIMeasureValueDouble> FontSize
		{
			get { if( _fontSize.BeginGet() ) FontSize = _fontSize.Get( this ); return _fontSize.value; }
			set { if( _fontSize.BeginSet( this, ref value ) ) { try { FontSizeChanged?.Invoke( this ); } finally { _fontSize.EndSet(); } } }
		}
		public event Action<UIText> FontSizeChanged;
		ReferenceField<UIMeasureValueDouble> _fontSize = new UIMeasureValueDouble( UIMeasure.Screen, 0.02 );

		/// <summary>
		/// The horizontal alignment of the text.
		/// </summary>
		[DefaultValue( EHorizontalAlignment.Center )]
		[Serialize]
		[Category( "Text" )]
		public Reference<EHorizontalAlignment> TextHorizontalAlignment
		{
			get { if( _textHorizontalAlignment.BeginGet() ) TextHorizontalAlignment = _textHorizontalAlignment.Get( this ); return _textHorizontalAlignment.value; }
			set { if( _textHorizontalAlignment.BeginSet( this, ref value ) ) { try { TextHorizontalAlignChanged?.Invoke( this ); } finally { _textHorizontalAlignment.EndSet(); } } }
		}
		public event Action<UIText> TextHorizontalAlignChanged;
		ReferenceField<EHorizontalAlignment> _textHorizontalAlignment = EHorizontalAlignment.Center;

		/// <summary>
		/// The vertical alignment of the text.
		/// </summary>
		[DefaultValue( EVerticalAlignment.Center )]
		[Serialize]
		[Category( "Text" )]
		public Reference<EVerticalAlignment> TextVerticalAlignment
		{
			get { if( _textVerticalAlignment.BeginGet() ) TextVerticalAlignment = _textVerticalAlignment.Get( this ); return _textVerticalAlignment.value; }
			set { if( _textVerticalAlignment.BeginSet( this, ref value ) ) { try { TextVerticalAlignChanged?.Invoke( this ); } finally { _textVerticalAlignment.EndSet(); } } }
		}
		public event Action<UIText> TextVerticalAlignChanged;
		ReferenceField<EVerticalAlignment> _textVerticalAlignment = EVerticalAlignment.Center;

		/// <summary>
		/// The color of the text.
		/// </summary>
		[DefaultValue( "1 1 1" )]
		[Serialize]
		[Category( "Text" )]
		public Reference<ColorValue> Color
		{
			get { if( _color.BeginGet() ) Color = _color.Get( this ); return _color.value; }
			set { if( _color.BeginSet( this, ref value ) ) { try { ColorChanged?.Invoke( this ); } finally { _color.EndSet(); } } }
		}
		public event Action<UIText> ColorChanged;
		ReferenceField<ColorValue> _color = ColorValue.One;

		/// <summary>
		/// Extra offset added to the text position.
		/// </summary>
		[DefaultValue( "Units 0 0" )]
		[Serialize]
		[Category( "Text" )]
		public Reference<UIMeasureValueVector2> Offset
		{
			get { if( _offset.BeginGet() ) Offset = _offset.Get( this ); return _offset.value; }
			set { if( _offset.BeginSet( this, ref value ) ) { try { OffsetChanged?.Invoke( this ); } finally { _offset.EndSet(); } } }
		}
		public event Action<UIText> OffsetChanged;
		ReferenceField<UIMeasureValueVector2> _offset = new UIMeasureValueVector2( UIMeasure.Units, 0, 0 );

		/// <summary>
		/// Word-wrap the text to fit within the control's width and support multiline mode.
		/// </summary>
		[DefaultValue( false )]
		[Serialize]
		[Category( "Text" )]
		public Reference<bool> WordWrap
		{
			get { if( _wordWrap.BeginGet() ) WordWrap = _wordWrap.Get( this ); return _wordWrap.value; }
			set { if( _wordWrap.BeginSet( this, ref value ) ) { try { WordWrapChanged?.Invoke( this ); } finally { _wordWrap.EndSet(); } } }
		}
		public event Action<UIText> WordWrapChanged;
		ReferenceField<bool> _wordWrap = false;

		/// <summary>
		/// Vertical space between the margin of control and the start of text.
		/// </summary>
		[DefaultValue( "Units 0" )]
		[Serialize]
		[Category( "Text" )]
		public Reference<UIMeasureValueDouble> VerticalIndention
		{
			get { if( _verticalIndention.BeginGet() ) VerticalIndention = _verticalIndention.Get( this ); return _verticalIndention.value; }
			set { if( _verticalIndention.BeginSet( this, ref value ) ) { try { VerticalIndentionChanged?.Invoke( this ); } finally { _verticalIndention.EndSet(); } } }
		}
		public event Action<UIText> VerticalIndentionChanged;
		ReferenceField<UIMeasureValueDouble> _verticalIndention = new UIMeasureValueDouble( UIMeasure.Units, 0 );

		////!!!!в каких единицах указывается?
		///// <summary>
		///// Vertical space between the margin of control and the start of text.
		///// </summary>
		//[DefaultValue( 0.0 )]
		//[Serialize]
		//[Category( "Text" )]
		//public Reference<double> VerticalIndention
		//{
		//	get { if( _verticalIndention.BeginGet() ) VerticalIndention = _verticalIndention.Get( this ); return _verticalIndention.value; }
		//	set { if( _verticalIndention.BeginSet( this, ref value ) ) { try { VerticalIndentionChanged?.Invoke( this ); } finally { _verticalIndention.EndSet(); } } }
		//}
		//public event Action<UIText> VerticalIndentionChanged;
		//ReferenceField<double> _verticalIndention = 0.0;

		///// <summary>
		///// Automatically adjust the size of control to the length of the text.
		///// </summary>
		//[DefaultValue( false )]
		//[Serialize]
		//[Category( "Text" )]
		//public Reference<bool> AutoSize
		//{
		//	get { if( _autoSize.BeginGet() ) AutoSize = _autoSize.Get( this ); return _autoSize.value; }
		//	set { if( _autoSize.BeginSet( this, ref value ) ) { try { AutoSizeChanged?.Invoke( this ); } finally { _autoSize.EndSet(); } } }
		//}
		//public event Action<UIText> AutoSizeChanged;
		//ReferenceField<bool> _autoSize = false;

		/// <summary>
		/// Draw the shadow behind the text.
		/// </summary>
		[DefaultValue( false )]
		[Serialize]
		[Category( "Text" )]
		public Reference<bool> Shadow
		{
			get { if( _shadow.BeginGet() ) Shadow = _shadow.Get( this ); return _shadow.value; }
			set { if( _shadow.BeginSet( this, ref value ) ) { try { ShadowChanged?.Invoke( this ); } finally { _shadow.EndSet(); } } }
		}
		public event Action<UIText> ShadowChanged;
		ReferenceField<bool> _shadow = false;

		/// <summary>
		/// Extra offset added to the text shadow position.
		/// </summary>
		[DefaultValue( "Units 1 1" )]
		[Serialize]
		[Category( "Text" )]
		public Reference<UIMeasureValueVector2> ShadowOffset
		{
			get { if( _shadowOffset.BeginGet() ) ShadowOffset = _shadowOffset.Get( this ); return _shadowOffset.value; }
			set { if( _shadowOffset.BeginSet( this, ref value ) ) { try { ShadowOffsetChanged?.Invoke( this ); } finally { _shadowOffset.EndSet(); } } }
		}
		public event Action<UIText> ShadowOffsetChanged;
		ReferenceField<UIMeasureValueVector2> _shadowOffset = new UIMeasureValueVector2( UIMeasure.Units, 1, 1 );

		/// <summary>
		/// The color of the text shadow.
		/// </summary>
		[DefaultValue( "0 0 0" )]
		[Serialize]
		[Category( "Text" )]
		public Reference<ColorValue> ShadowColor
		{
			get { if( _shadowColor.BeginGet() ) ShadowColor = _shadowColor.Get( this ); return _shadowColor.value; }
			set { if( _shadowColor.BeginSet( this, ref value ) ) { try { ShadowColorChanged?.Invoke( this ); } finally { _shadowColor.EndSet(); } } }
		}
		public event Action<UIText> ShadowColorChanged;
		ReferenceField<ColorValue> _shadowColor = new ColorValue( 0, 0, 0 );

		//!!!!
		///// <summary>
		///// Does the text support localization.
		///// </summary>
		//[DefaultValue( true )]
		//[Serialize]
		//[Category( "Text" )]
		//public Reference<bool> SupportLocalization
		//{
		//	get { if( _supportLocalization.BeginGet() ) SupportLocalization = _supportLocalization.Get( this ); return _supportLocalization.value; }
		//	set { if( _supportLocalization.BeginSet( this, ref value ) ) { try { SupportLocalizationChanged?.Invoke( this ); } finally { _supportLocalization.EndSet(); } } }
		//}
		//public event Action<UIText> SupportLocalizationChanged;
		//ReferenceField<bool> _supportLocalization = true;

		//!!!!here?
		/// <summary>
		/// Restrict text to a rectangular region.
		/// </summary>
		[DefaultValue( false )]
		[Serialize]
		[Category( "Text" )]
		public Reference<bool> ClipRectangle
		{
			get { if( _clipRectangle.BeginGet() ) ClipRectangle = _clipRectangle.Get( this ); return _clipRectangle.value; }
			set { if( _clipRectangle.BeginSet( this, ref value ) ) { try { ClipRectangleChanged?.Invoke( this ); } finally { _clipRectangle.EndSet(); } } }
		}
		public event Action<UIText> ClipRectangleChanged;
		ReferenceField<bool> _clipRectangle = false;

		/// <summary>
		/// Whether to select the text.
		/// </summary>
		[DefaultValue( false )]
		public Reference<bool> Selection
		{
			get { if( _selection.BeginGet() ) Selection = _selection.Get( this ); return _selection.value; }
			set { if( _selection.BeginSet( this, ref value ) ) { try { SelectionChanged?.Invoke( this ); } finally { _selection.EndSet(); } } }
		}
		/// <summary>Occurs when the <see cref="Selection"/> property value changes.</summary>
		public event Action<UIText> SelectionChanged;
		ReferenceField<bool> _selection = false;

		[DefaultValue( 0 )]
		public Reference<int> SelectionStart
		{
			get { if( _selectionStart.BeginGet() ) SelectionStart = _selectionStart.Get( this ); return _selectionStart.value; }
			set { if( _selectionStart.BeginSet( this, ref value ) ) { try { SelectionStartChanged?.Invoke( this ); } finally { _selectionStart.EndSet(); } } }
		}
		/// <summary>Occurs when the <see cref="SelectionStart"/> property value changes.</summary>
		public event Action<UIText> SelectionStartChanged;
		ReferenceField<int> _selectionStart = 0;

		[DefaultValue( 0 )]
		public Reference<int> SelectionLength
		{
			get { if( _selectionLength.BeginGet() ) SelectionLength = _selectionLength.Get( this ); return _selectionLength.value; }
			set { if( _selectionLength.BeginSet( this, ref value ) ) { try { SelectionLengthChanged?.Invoke( this ); } finally { _selectionLength.EndSet(); } } }
		}
		/// <summary>Occurs when the <see cref="SelectionLength"/> property value changes.</summary>
		public event Action<UIText> SelectionLengthChanged;
		ReferenceField<int> _selectionLength = 0;

		[DefaultValue( -1 )]
		public Reference<int> CaretPosition
		{
			get { if( _caretPosition.BeginGet() ) CaretPosition = _caretPosition.Get( this ); return _caretPosition.value; }
			set { if( _caretPosition.BeginSet( this, ref value ) ) { try { CaretPositionChanged?.Invoke( this ); } finally { _caretPosition.EndSet(); } } }
		}
		/// <summary>Occurs when the <see cref="CaretPosition"/> property value changes.</summary>
		public event Action<UIText> CaretPositionChanged;
		ReferenceField<int> _caretPosition = -1;

		/////////////////////////////////////////

		public struct CharacterItem
		{
			public char Character;
			public int Index;
			public double Width;

			public CharacterItem( char character, int index, double width )
			{
				this.Character = character;
				this.Index = index;
				this.Width = width;
			}
		}

		/////////////////////////////////////////

		public class TextItem
		{
			public List<CharacterItem> Characters;
			public int CharacterIndexStart;

			//

			public TextItem( int capacity, int characterIndexStart )
			{
				Characters = new List<CharacterItem>( capacity );
				CharacterIndexStart = characterIndexStart;
			}

			public TextItem( List<CharacterItem> characters, int characterIndexStart )
			{
				Characters = characters;
				CharacterIndexStart = characterIndexStart;
			}

			public void Add( CharacterItem item )
			{
				Characters.Add( item );
			}

			public void AddRange( ICollection<CharacterItem> items )
			{
				Characters.AddRange( items );
			}

			public void AddRange( TextItem text )
			{
				Characters.AddRange( text.Characters );
			}

			public int Count
			{
				get { return Characters.Count; }
			}

			public void Clear()
			{
				Characters.Clear();
			}

			public string GetText()
			{
				var builder = new StringBuilder( Characters.Count + 1 );
				foreach( var item in Characters )
					builder.Append( item.Character );
				return builder.ToString();
			}

			public double GetWidth()
			{
				var result = 0.0;
				foreach( var item in Characters )
					result += item.Width;
				return result;
			}
		}

		/////////////////////////////////////////

		public struct LineItem
		{
			public TextItem Text;
			public bool AlignByWidth;
			public int CharacterIndexStart;

			//

			public LineItem( TextItem text, bool alignByWidth, int characterIndexStart )
			{
				Text = text;
				AlignByWidth = alignByWidth;
				CharacterIndexStart = characterIndexStart;
			}

			public LineItem( List<TextItem> texts, bool alignByWidth, int characterIndexStart )
			{
				if( texts.Count > 1 )
				{
					Text = texts[ 0 ];
					for( int n = 1; n < texts.Count; n++ )
						Text.AddRange( texts[ n ] );
				}
				else if( texts.Count == 1 )
					Text = texts[ 0 ];
				else
					Text = new TextItem( 4, characterIndexStart );

				AlignByWidth = alignByWidth;
				CharacterIndexStart = characterIndexStart;
			}
		}

		/////////////////////////////////////////

		public interface ISelectionAndCaretData
		{
			RectangleF[] LastCharacterRectangles { get; set; }
			bool Focused { get; }
			void GetSelection( out int start, out int length );
			int GetCaretPosition();
		}

		public class RenderSelectionAndCaretData
		{
			public ISelectionAndCaretData SelectionAndCaretData;
			public ColorValue SelectionColor;
			public ColorValue CaretColor;
		}

		/////////////////////////////////////////

		public UIText()
		{
			Size = new UIMeasureValueVector2( UIMeasure.Units, 400, 30 );
		}

		protected override void OnMetadataGetMembersFilter( Metadata.GetMembersContext context, Metadata.Member member, ref bool skip )
		{
			base.OnMetadataGetMembersFilter( context, member, ref skip );

			var p = member as Metadata.Property;
			if( p != null )
			{
				switch( p.Name )
				{
				case nameof( ShadowOffset ):
				case nameof( ShadowColor ):
					if( !Shadow )
						skip = true;
					break;

				case nameof( SelectionStart ):
				case nameof( SelectionLength ):
				case nameof( CaretPosition ):
					if( !Selection )
						skip = true;
					break;
				}
			}
		}

		protected override void OnBeforeRenderUIWithChildren( CanvasRenderer renderer )
		{
			if( ClipRectangle )
				ScreenClipRectangle = GetScreenRectangle();
			else
				ScreenClipRectangle = null;

			base.OnBeforeRenderUIWithChildren( renderer );
		}

		protected virtual string GetTextOverride()
		{
			return Text.Value;
		}

		public virtual void RenderDefaultStyle( CanvasRenderer renderer, RenderSelectionAndCaretData renderSelectionAndCaretData )
		{
			string text;
			//!!!!
			//if( SupportLocalization )
			//	localizedText = LanguageManager.Instance.Translate( "UISystem", Text );
			//else
			text = GetTextOverride() ?? "";

			if( !WordWrap || string.IsNullOrEmpty( text ) )
			{
				var text2 = text.Replace( '\n', ' ' );
				NoWordWrapRenderUI( renderer, renderSelectionAndCaretData, text2 );
			}
			else
				WordWrapRenderUI( renderer, renderSelectionAndCaretData, text );
		}

		protected virtual void RenderSelectionAndCaret( CanvasRenderer renderer, RenderSelectionAndCaretData parentEditData, TextItem text, double fontSize, double screenVerticalIndention, Vector2 screenPos )
		{
			var font = Font.Value ?? renderer.DefaultFont;

			var start = 0;
			var length = 0;
			if( parentEditData.SelectionAndCaretData.Focused )
				parentEditData.SelectionAndCaretData.GetSelection( out start, out length );
			var caret = parentEditData.SelectionAndCaretData.GetCaretPosition();

			var pixelSize = renderer.ViewportForScreenCanvasRenderer != null ? 1.0 / renderer.ViewportForScreenCanvasRenderer.SizeInPixels.ToVector2() : Vector2.Zero;

			var posX = screenPos.X;

			for( var n = 0; n < text.Count; n++ )
			{
				var c = text.Characters[ n ].Character;
				var characterIndex = text.Characters[ n ].Index;

				//render selection
				float textLength = 0;
				if( c != '\0' )
				{
					textLength = font.GetCharacterWidth( fontSize, renderer, c );

					if( characterIndex >= start && characterIndex < start + length )
					{
						var r = new Rectangle( posX + pixelSize.X, screenPos.Y, posX + textLength + pixelSize.X, screenPos.Y + fontSize + screenVerticalIndention );
						//if( screenVerticalIndention == 0 )
						//	r.Bottom += pixelSize.Y;

						renderer.AddQuad( r, parentEditData.SelectionColor );
					}
				}

				//render caret
				if( parentEditData.SelectionAndCaretData is UIEdit )
				{
					if( parentEditData.SelectionAndCaretData.Focused && caret == characterIndex )
					{
						var width = fontSize / 25;
						if( width < pixelSize.X )
							width = pixelSize.X;

						var r = new Rectangle( posX, screenPos.Y, posX + width, screenPos.Y + fontSize /* + screenVerticalIndention */);
						//if( screenVerticalIndention == 0 )
						//	r.Expand( new Vector2( 0, pixelSize.Y ) );

						renderer.AddQuad( r, parentEditData.CaretColor );
					}
				}

				posX += textLength;
			}
		}

		static int GetTextLineCount( string text )
		{
			int result = 1;
			foreach( char c in text )
			{
				if( c == '\n' )
					result++;
			}
			return result;
		}

		void NoWordWrapRenderUI( CanvasRenderer renderer, RenderSelectionAndCaretData parentEditData, string text )
		{
			var horizontalAlign = TextHorizontalAlignment.Value;
			var verticalAlign = TextVerticalAlignment.Value;

			Vector2 localPos = GetLocalOffsetByValue( Offset );

			switch( horizontalAlign )
			{
			//case EHorizontalAlignment.Left: localPos.X += 0; break;
			case EHorizontalAlignment.Center: localPos.X += .5f; break;
			case EHorizontalAlignment.Right: localPos.X += 1; break;
			}

			switch( verticalAlign )
			{
			//case EVerticalAlignment.Top: localPos.Y += 0; break;
			case EVerticalAlignment.Center: localPos.Y += .5f; break;
			case EVerticalAlignment.Bottom: localPos.Y += 1; break;
			}

			var fontSize = GetFontSizeScreen();

			var screenPos = ConvertLocalToScreen( localPos );

			//UIEdit: change screen position by caret
			if( parentEditData != null && parentEditData.SelectionAndCaretData.Focused && ( horizontalAlign == EHorizontalAlignment.Left || horizontalAlign == EHorizontalAlignment.Right ) )
			{
				var font = Font.Value ?? renderer.DefaultFont;

				try
				{
					var caret = parentEditData.SelectionAndCaretData.GetCaretPosition();

					if( horizontalAlign == EHorizontalAlignment.Left )
					{
						var textToSeeCaret = text.Substring( 0, caret ) + " ";
						float textWidthToSeeCaret = font.GetTextLength( fontSize, renderer, textToSeeCaret );

						GetScreenSize( out var screenSize );
						if( textWidthToSeeCaret > screenSize.X )
							screenPos.X -= textWidthToSeeCaret - screenSize.X;
					}

					if( horizontalAlign == EHorizontalAlignment.Right )
					{
						var textToSeeCaret = text.Substring( caret ) + " ";
						float textWidthToSeeCaret = font.GetTextLength( fontSize, renderer, textToSeeCaret );

						GetScreenSize( out var screenSize );
						if( textWidthToSeeCaret > screenSize.X )
							screenPos.X += textWidthToSeeCaret - screenSize.X;
					}

				}
				catch { }
			}

			//draw shadow
			if( Shadow )
			{
				var color = ShadowColor.Value.GetSaturate();
				renderer.AddText( Font, fontSize, text, screenPos + GetScreenOffsetByValue( ShadowOffset ), horizontalAlign, verticalAlign, color );
			}

			//draw text and selection, caret of parent UIEdit
			{
				var addTextOptions = CanvasRenderer.AddTextOptions.PixelAlign;
				if( parentEditData != null )
					addTextOptions |= CanvasRenderer.AddTextOptions.ReturnCharacterRectangles;

				//draw text
				var color = Color.Value.GetSaturate();
				var addTextResult = renderer.AddText( Font, fontSize, text, screenPos, horizontalAlign, verticalAlign, color, addTextOptions );

				if( parentEditData != null && addTextResult != null )
					parentEditData.SelectionAndCaretData.LastCharacterRectangles = addTextResult.CharacterRectangles;

				//selection, caret of parent UIEdit
				if( parentEditData != null )
				{
					parentEditData.SelectionAndCaretData.GetSelection( out _, out var selectionLength );
					if( ( selectionLength > 0 || parentEditData.SelectionAndCaretData is UIEdit ) && parentEditData.SelectionAndCaretData.Focused )
					{
						//if( selectionLength > 0 || parentEditData.SelectionAndCaretData.Focused )

						var font = Font.Value ?? renderer.DefaultFont;

						Vector2F startPos = screenPos.ToVector2F();

						if( horizontalAlign == EHorizontalAlignment.Center )
							startPos.X -= font.GetTextLength( fontSize, renderer, text ) * .5f;
						else if( horizontalAlign == EHorizontalAlignment.Right )
							startPos.X -= font.GetTextLength( fontSize, renderer, text );

						if( verticalAlign == EVerticalAlignment.Center )
							startPos.Y -= (float)fontSize * .5f * (float)GetTextLineCount( text );
						else if( verticalAlign == EVerticalAlignment.Bottom )
							startPos.Y -= (float)fontSize * (float)GetTextLineCount( text );


						var textItem = new TextItem( text.Length + 1, 0 );
						for( int n = 0; n < text.Length; n++ )
							textItem.Add( new CharacterItem( text[ n ], n, 0 ) );

						//add caret to end
						var caret = parentEditData.SelectionAndCaretData.GetCaretPosition();
						if( caret == textItem.Count )
							textItem.Add( new CharacterItem( '\0', caret, 0 ) );

						RenderSelectionAndCaret( renderer, parentEditData, textItem, fontSize, 0, startPos );
					}
				}
			}
		}

		static List<TextItem> Split( TextItem text, char splitCharacter )
		{
			var result = new List<TextItem>( 32 );

			var current = new TextItem( 32, text.CharacterIndexStart );
			for( int n = 0; n < text.Characters.Count; n++ )
			{
				var item = text.Characters[ n ];

				current.Add( item );
				if( item.Character == splitCharacter )
				{
					result.Add( current );
					current = new TextItem( 32, text.CharacterIndexStart + n + 1 );
				}
			}

			if( current.Count != 0 )
				result.Add( current );

			return result;
		}

		//slowly to calculate every time?
		public IList<LineItem> CalculateLinesWordWrapRendering( CanvasRenderer renderer, RenderSelectionAndCaretData parentEditData, string text )
		{
			//var screenRect = GetScreenRectangle();
			var screenSize = GetScreenSize();
			var verticalIndention = VerticalIndention.Value;
			var screenVerticalIndention = GetScreenOffsetByValue( new UIMeasureValueVector2( verticalIndention.Measure, 0, verticalIndention.Value ) ).Y;

			var font = Font.Value;
			if( font == null )
				font = renderer.DefaultFont;
			if( font == null || font.Disposed )
				return null;

			var fontSize = GetFontSizeScreen();

			var lines = new List<LineItem>( 32 );

			//calculate lengths
			var allCharacters = new TextItem( text.Length, 0 );
			for( int n = 0; n < text.Length; n++ )
			{
				var c = text[ n ];
				var width = font.GetCharacterWidth( fontSize, renderer, c );
				allCharacters.Add( new CharacterItem( c, n, width ) );
			}

			foreach( var charactersItem in Split( allCharacters, '\n' ) )
			{
				var words = Split( charactersItem, ' ' );

				var currentLine = new List<TextItem>();
				var currentLineWidth = 0.0;

				foreach( var word in words )
				{
					var wordWidth = word.GetWidth();

					var words2 = new List<TextItem>();
					if( wordWidth >= screenSize.X )
					{
						//split long word to small
						for( int n = 0; n < word.Characters.Count; n++ ) //foreach( var c in word.Characters )
						{
							var c = word.Characters[ n ];

							var w = new TextItem( 1, word.CharacterIndexStart + n );
							w.Add( c );
							words2.Add( w );
						}
					}
					else
						words2.Add( word );

					foreach( var word2 in words2 )
					{
						var word2Width = word2.GetWidth();

						if( currentLineWidth + word2Width > screenSize.X )
						{
							if( currentLine.Count != 0 )
								lines.Add( new LineItem( currentLine, TextHorizontalAlignment.Value == EHorizontalAlignment.Stretch, currentLine[ 0 ].CharacterIndexStart ) );
							currentLine = new List<TextItem>();
							currentLineWidth = 0;
						}

						currentLine.Add( word2 );
						currentLineWidth += word2Width;
					}
				}

				if( currentLine.Count != 0 )
					lines.Add( new LineItem( currentLine, false, currentLine[ 0 ].CharacterIndexStart ) );
			}

			//add caret to end
			if( parentEditData != null && parentEditData.SelectionAndCaretData.Focused )
			{
				var caret = parentEditData.SelectionAndCaretData.GetCaretPosition();
				if( caret == allCharacters.Count )
				{
					if( lines.Count == 0 )
						lines.Add( new LineItem( new TextItem( 1, 0 ), false, 0 ) );
					var line = lines[ lines.Count - 1 ];
					line.Text.Add( new CharacterItem( '\0', caret, 0 ) );
				}
			}

			return lines;
		}

		void WordWrapRenderUI( CanvasRenderer renderer, RenderSelectionAndCaretData parentEditData, string text )
		{
			var screenRect = GetScreenRectangle();
			var screenSize = GetScreenSize();
			var verticalIndention = VerticalIndention.Value;
			var screenVerticalIndention = GetScreenOffsetByValue( new UIMeasureValueVector2( verticalIndention.Measure, 0, verticalIndention.Value ) ).Y;

			var font = Font.Value;
			if( font == null )
				font = renderer.DefaultFont;
			if( font == null || font.Disposed )
				return;

			var fontSize = GetFontSizeScreen();
			double stepY = fontSize + screenVerticalIndention;

			//slowly to calculate every time?
			var lines = CalculateLinesWordWrapRendering( renderer, parentEditData, text );

			if( parentEditData != null )
				parentEditData.SelectionAndCaretData.LastCharacterRectangles = new RectangleF[ text.Length ];

			if( lines.Count != 0 )
			{
				var shadowColor = ShadowColor.Value;
				var textColor = Color.Value;
				var verticalAlign = TextVerticalAlignment.Value;
				var shadowScreenOffset = Shadow ? GetScreenOffsetByValue( ShadowOffset ) : Vector2.Zero;

				double startY = 0;
				switch( verticalAlign )
				{
				case EVerticalAlignment.Top:
					startY = screenRect.Top;
					break;
				case EVerticalAlignment.Center:
					{
						double height = fontSize * (double)lines.Count + screenVerticalIndention * ( (double)lines.Count - 1 );
						startY = screenRect.Top + ( screenRect.GetSize().Y - height ) / 2;
					}
					break;
				case EVerticalAlignment.Bottom:
					{
						double height = fontSize * (double)lines.Count + screenVerticalIndention * ( (double)lines.Count - 1 );
						startY = screenRect.Bottom - height;
					}
					break;
				}

				//UIEdit: change screen position by caret
				if( parentEditData != null && parentEditData.SelectionAndCaretData.Focused && ( verticalAlign == EVerticalAlignment.Top || verticalAlign == EVerticalAlignment.Bottom ) && parentEditData.SelectionAndCaretData is UIEdit )
				{
					var caret = parentEditData.SelectionAndCaretData.GetCaretPosition();

					if( verticalAlign == EVerticalAlignment.Top )
					{
						var caretInLine = 0;
						{
							for( int nLine = 0; nLine < lines.Count; nLine++ )
							{
								var line = lines[ nLine ];

								foreach( var c in line.Text.Characters )
								{
									if( c.Index == caret )
									{
										caretInLine = nLine;
										goto q;
									}
								}
							}
							q:;
						}

						var textWidthToSeeCaret = stepY * ( caretInLine + 1 );

						if( textWidthToSeeCaret > screenSize.Y )
							startY -= textWidthToSeeCaret - screenSize.Y;
					}

					//!!!!
					//if( verticalAlign == EVerticalAlignment.Bottom )
					//{
					//var textToSeeCaret = text.Substring( caret ) + " ";
					//float textWidthToSeeCaret = font.GetTextLength( fontSize, renderer, textToSeeCaret );

					//GetScreenSize( out var screenSize );
					//if( textWidthToSeeCaret > screenSize.X )
					//	screenPos.X += textWidthToSeeCaret - screenSize.X;
					//}
				}

				var addTextOptions = CanvasRenderer.AddTextOptions.PixelAlign;
				if( parentEditData != null )
					addTextOptions |= CanvasRenderer.AddTextOptions.ReturnCharacterRectangles;

				for( int nStep = Shadow ? 0 : 1; nStep < 2; nStep++ )
				{
					double positionY = startY;
					foreach( var line in lines )
					{
						if( line.AlignByWidth )
						{
							//zero width of last space
							if( line.Text.Count != 0 )
							{
								var lastCharacter = line.Text.Characters[ line.Text.Count - 1 ];
								if( lastCharacter.Character == ' ' )
								{
									lastCharacter.Width = 0;
									line.Text.Characters[ line.Text.Count - 1 ] = lastCharacter;
								}
							}

							var words = Split( line.Text, ' ' );
							double[] widths = new double[ words.Count ];
							double totalWidth = 0;
							for( int n = 0; n < widths.Length; n++ )
							{
								double width = words[ n ].GetWidth();
								widths[ n ] = width;
								totalWidth += width;
							}

							double space = 0;
							if( words.Count > 1 )
								space = ( screenSize.X - totalWidth ) / ( words.Count - 1 );

							double posX = screenRect.Left;
							for( int nWord = 0; nWord < words.Count; nWord++ )
							{
								var word = words[ nWord ];
								var wordText = word.GetText();

								Vector2 pos = new Vector2( posX, positionY ) + GetScreenOffsetByValue( Offset );

								if( nStep == 0 )
								{
									renderer.AddText( font, fontSize, wordText, pos + shadowScreenOffset, EHorizontalAlignment.Left, EVerticalAlignment.Top, shadowColor );
								}
								else
								{
									var addTextResult = renderer.AddText( font, fontSize, wordText, pos, EHorizontalAlignment.Left, EVerticalAlignment.Top, textColor, addTextOptions );

									if( parentEditData != null )
									{
										var characterRectangles = addTextResult?.CharacterRectangles;
										if( characterRectangles != null )
										{
											for( int n = 0; n < wordText.Length; n++ )
											{
												int characterIndex = line.CharacterIndexStart + n;
												if( characterIndex < parentEditData.SelectionAndCaretData.LastCharacterRectangles.Length )
												{
													var r = characterRectangles[ n ];
													if( screenVerticalIndention > 0 )
														r.Bottom += (float)screenVerticalIndention;
													parentEditData.SelectionAndCaretData.LastCharacterRectangles[ characterIndex ] = r;
												}
											}
										}
									}

									//selection, caret of parent UIEdit
									if( parentEditData != null )
									{
										parentEditData.SelectionAndCaretData.GetSelection( out _, out var selectionLength );
										if( ( selectionLength > 0 || parentEditData.SelectionAndCaretData is UIEdit ) && parentEditData.SelectionAndCaretData.Focused )
											RenderSelectionAndCaret( renderer, parentEditData, word, fontSize, screenVerticalIndention, pos );

										//if( selectionLength > 0 || parentEditData.SelectionAndCaretData.Focused )
									}
								}

								posX += widths[ nWord ] + space;
							}
						}
						else
						{
							var lineText = line.Text.GetText();

							double positionX = 0;
							switch( TextHorizontalAlignment.Value )
							{
							case EHorizontalAlignment.Left:
							case EHorizontalAlignment.Stretch:
								positionX = screenRect.Left;
								break;
							case EHorizontalAlignment.Center:
								positionX = screenRect.Left + ( screenRect.GetSize().X - font.GetTextLength( fontSize, renderer, lineText ) ) / 2;
								break;
							case EHorizontalAlignment.Right:
								positionX = screenRect.Right - font.GetTextLength( fontSize, renderer, lineText );
								break;
							}

							Vector2 pos = new Vector2( positionX, positionY ) + GetScreenOffsetByValue( Offset );

							if( nStep == 0 )
							{
								renderer.AddText( font, fontSize, lineText, pos + shadowScreenOffset, EHorizontalAlignment.Left, EVerticalAlignment.Top, shadowColor );
							}
							else
							{
								var addTextResult = renderer.AddText( font, fontSize, lineText, pos, EHorizontalAlignment.Left, EVerticalAlignment.Top, textColor, addTextOptions );

								if( parentEditData != null )
								{
									var characterRectangles = addTextResult?.CharacterRectangles;
									if( characterRectangles != null )
									{
										for( int n = 0; n < lineText.Length; n++ )
										{
											int characterIndex = line.CharacterIndexStart + n;
											if( characterIndex < parentEditData.SelectionAndCaretData.LastCharacterRectangles.Length )
											{
												var r = characterRectangles[ n ];
												if( screenVerticalIndention > 0 )
													r.Bottom += (float)screenVerticalIndention;
												parentEditData.SelectionAndCaretData.LastCharacterRectangles[ characterIndex ] = r;
											}
										}
									}
								}

								//selection, caret of parent UIEdit
								if( parentEditData != null )
								{
									parentEditData.SelectionAndCaretData.GetSelection( out _, out var selectionLength );
									if( ( selectionLength > 0 || parentEditData.SelectionAndCaretData is UIEdit ) && parentEditData.SelectionAndCaretData.Focused )
										RenderSelectionAndCaret( renderer, parentEditData, line.Text, fontSize, screenVerticalIndention, pos );

									//if( selectionLength > 0 || parentEditData.SelectionAndCaretData.Focused )
								}
							}
						}

						positionY += stepY;
					}
				}

				//fill empty character rectangles
				if( parentEditData != null )
				{
					var characterRectangles = parentEditData.SelectionAndCaretData.LastCharacterRectangles;
					if( characterRectangles != null && characterRectangles.Length > 0 )
					{
						double positionX = 0;
						switch( TextHorizontalAlignment.Value )
						{
						case EHorizontalAlignment.Left:
						case EHorizontalAlignment.Stretch:
							positionX = screenRect.Left;
							break;
						case EHorizontalAlignment.Center:
							positionX = screenRect.Left + screenRect.GetSize().X / 2;
							break;
						case EHorizontalAlignment.Right:
							positionX = screenRect.Right;
							break;
						}

						var posX = positionX + GetScreenOffsetByValue( Offset ).X;

						var actual = characterRectangles[ 0 ];
						for( int n = 0; n < characterRectangles.Length; n++ )
						{
							var rectangle = characterRectangles[ n ];

							if( rectangle != RectangleF.Zero )
								actual = rectangle;
							else
							{
								var c = n < text.Length ? text[ n ] : '\0';
								if( c == '\n' || c == '\r' )
								{
									characterRectangles[ n ] = new RectangleF( (float)posX, actual.Top + (float)stepY, (float)posX, actual.Bottom + (float)stepY );
								}
								else
								{
									characterRectangles[ n ] = new RectangleF( actual.Right, actual.Top, actual.Right, actual.Bottom );
								}
							}
						}
					}
				}
			}
		}

		public double GetFontSizeScreen()
		{
			var value = FontSize.Value;
			var fontSize = GetScreenOffsetByValue( new UIMeasureValueVector2( value.Measure, 0, value.Value ) ).Y;
			return fontSize;
		}

		protected override bool OnMouseDown( EMouseButtons button )
		{
			if( Selection )
			{
				bool intoArea = new Rectangle( 0, 0, 1, 1 ).Contains( MousePosition );
				if( intoArea && EnabledInHierarchy )
				{
					if( button == EMouseButtons.Left && ParentContainer.GetControlByScreenPosition( ParentContainer.ContainerGetMousePosition() ) == this )
					{
						if( LastCharacterRectangles != null && ParentContainer != null )
						{
							var screenMousePosition = ParentContainer.ContainerGetMousePosition().ToVector2F();

							var characterIndex = GetCharacterIndexByScreenPosition( screenMousePosition );
							if( characterIndex != -1 )
							{
								var oldCaret = GetCaretPosition();
								CaretPosition = characterIndex;

								if( ParentContainer.Viewport.IsKeyPressed( EKeys.Shift ) )
								{
									UpdateSelection( oldCaret );
									mouseSelectingCaretStart = oldCaret;
								}
								else
								{
									DeselectAll();
									mouseSelectingCaretStart = GetCaretPosition();
								}
								mouseSelecting = true;
							}
						}
					}

					Focus();
					return true;
				}
				else
					Unfocus();
			}

			return base.OnMouseDown( button );
		}

		protected override bool OnMouseUp( EMouseButtons button )
		{
			if( button == EMouseButtons.Left )
				mouseSelecting = false;

			return base.OnMouseUp( button );
		}

		protected override bool OnKeyDown( KeyEvent e )
		{
			if( Focused && Selection )
			{
				switch( e.Key )
				{
				case EKeys.C:
					if( ParentContainer.Viewport.IsKeyPressed( EKeys.Control ) )
					{
						CopyToClipboard();
						return true;
					}
					break;

				case EKeys.A:
					if( ParentContainer.Viewport.IsKeyPressed( EKeys.Control ) )
					{
						SelectAll();
						//EditingOrChangeCaretPositionLastTime = EngineApp.EngineTime;
						return true;
					}
					break;
				}
			}

			return base.OnKeyDown( e );
		}

		protected override void OnUpdate( float delta )
		{
			base.OnUpdate( delta );

			if( mouseSelecting )
			{
				if( Selection && ParentContainer != null && LastCharacterRectangles != null && ParentContainer.Viewport.IsMouseButtonPressed( EMouseButtons.Left ) && Focused )
				{
					var screenMousePosition = ParentContainer.ContainerGetMousePosition().ToVector2F();
					var characterIndex = GetCharacterIndexByScreenPosition( screenMousePosition );
					if( characterIndex != -1 )
					{
						var textLength = GetTextOverride().Length;
						if( characterIndex > textLength )
							characterIndex = textLength;

						var newCaret = characterIndex >= textLength ? -1 : characterIndex;

						if( CaretPosition.Value != newCaret )
						{
							CaretPosition = newCaret;

							var start = Math.Min( mouseSelectingCaretStart, characterIndex );
							var end = Math.Max( mouseSelectingCaretStart, characterIndex );
							Select( start, end - start );
						}
					}
				}
				else
					mouseSelecting = false;
			}
		}

		int GetCharacterIndexByScreenPosition( Vector2F screenMousePosition )
		{
			if( LastCharacterRectangles == null )
				return -1;

			var characterIndex = -1;
			var minDistance = float.MaxValue;

			//search nearest character rectangle in the same line
			{
				for( var n = 0; n < LastCharacterRectangles.Length; n++ )
				{
					var characterRectangle = LastCharacterRectangles[ n ];

					if( screenMousePosition.Y >= characterRectangle.Top && screenMousePosition.Y <= characterRectangle.Bottom )
					{
						var distance = Math.Abs( screenMousePosition.X - characterRectangle.Left );
						if( characterIndex == -1 || distance < minDistance )
						{
							characterIndex = n;
							if( screenMousePosition.X > characterRectangle.GetCenter().X )
								characterIndex++;
							minDistance = distance;
						}
					}
				}
			}

			//!!!!find better solution when no character on the line

			//when no character found, find nearest character by Y
			if( characterIndex == -1 )
			{
				for( var n = 0; n < LastCharacterRectangles.Length; n++ )
				{
					var characterRectangle = LastCharacterRectangles[ n ];

					var distance = characterRectangle.GetPointDistance( screenMousePosition );
					if( characterIndex == -1 || distance < minDistance )
					{
						characterIndex = n;
						if( screenMousePosition.X > characterRectangle.GetCenter().X )
							characterIndex++;
						minDistance = distance;
					}
				}
			}

			return characterIndex;
		}

		public void Select( int start, int length )
		{
			var text = GetTextOverride();

			if( start < 0 )
				start = 0;
			if( start > text.Length )
				start = text.Length;
			if( length < 0 )
				length = 0;
			if( start + length > text.Length )
				length = text.Length - start;

			SelectionStart = start;
			SelectionLength = length;

			//if( start < 0 )
			//	start = 0;
			//if( length < 0 )
			//	length = 0;

			//var text = Text.Value;
			//if( start + length > text.Length )
			//	length = text.Length - start;

			//SelectionStart = start;
			//SelectionLength = length;
		}

		public void SelectAll()
		{
			var text = GetTextOverride();
			SelectionStart = 0;
			SelectionLength = text.Length;
		}

		public void DeselectAll()
		{
			Select( 0, 0 );
		}

		public void GetSelection( out int start, out int length )
		{
			start = SelectionStart.Value;
			length = SelectionLength.Value;

			var text = GetTextOverride();

			if( start < 0 )
				start = 0;
			if( start > text.Length )
				start = text.Length;
			if( length < 0 )
				length = 0;
			if( start + length > text.Length )
				length = text.Length - start;

			//start = SelectionStart.Value;
			//length = SelectionLength.Value;

			//if( start < 0 )
			//	start = 0;
			//if( length < 0 )
			//	length = 0;

			//var text = Text.Value;
			//if( start + length > text.Length )
			//	length = text.Length - start;
		}

		[Browsable( false )]
		public string SelectedText
		{
			get
			{
				GetSelection( out var start, out var length );
				return GetTextOverride().Substring( start, length );
			}
		}

		public int GetCaretPosition()
		{
			var text = GetTextOverride();
			var caret = CaretPosition.Value;
			if( caret < 0 )
				caret = text.Length;
			if( caret > text.Length )
				caret = text.Length;
			return caret;
		}

		void UpdateSelection( int oldCaret )
		{
			var caret = GetCaretPosition();

			var start = SelectionStart.Value;
			var length = SelectionLength.Value;

			if( length == 0 )
			{
				start = Math.Min( caret, oldCaret );
				length = Math.Abs( caret - oldCaret );
			}

			var min = start;
			var max = start + length;

			if( caret < min )
				min = caret;
			if( caret > max )
				max = caret;

			Select( min, max - min );
		}

		public void CopyToClipboard()
		{
			try
			{
				GetSelection( out var start, out var length );
				if( length != 0 )
					PlatformSpecificUtility.Instance.SetClipboardText( SelectedText );
			}
			catch { }
		}

		[Browsable( false )]
		public override bool CanFocus
		{
			get
			{
				if( Selection )
					return true;
				return base.CanFocus;
			}
		}

		[Browsable( false )]
		public bool MouseSelecting
		{
			get { return mouseSelecting; }
		}

		[Browsable( false )]
		public int MouseSelectingCaretStart
		{
			get { return mouseSelectingCaretStart; }
		}
	}
}
