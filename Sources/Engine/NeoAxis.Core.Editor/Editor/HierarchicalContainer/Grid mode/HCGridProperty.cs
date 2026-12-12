// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Internal.ComponentFactory.Krypton.Toolkit;

namespace NeoAxis.Editor
{
	public partial class HCGridProperty : EUserControl, IHCProperty
	{
		string buttonReferenceCurrentToolTip;
		int splitterPosition;
		Control editorControl;

		KryptonButton buttonExpand;
		readonly Size buttonExpandSize = DpiHelper.Default.ScaleValue( new Size( 14, 14 ) );

		KryptonButton buttonDefaultValue;
		readonly Size buttonDefaultValueSize = DpiHelper.Default.ScaleValue( new Size( 12, 12 ) );

		KryptonButton buttonReference;
		readonly Size buttonReferenceSize = DpiHelper.Default.ScaleValue( new Size( 22, 19 ) );//18 ) );

		KryptonButton buttonType;

		bool showOnlyEditorControl;

		string labelNameText = "";
		string labelNameTextAdditional = "";

		//

		public HCGridProperty()
		{
			InitializeComponent();

			//DoubleBuffered = true;
			ResizeRedraw = true;

			EditorThemeUtility.ApplyDarkThemeToForm( this );

			if( labelName.Height < labelName.PreferredHeight )
				labelName.Height = labelName.PreferredHeight;

			labelName.Paint += LabelName_Paint;

			//!!!!
			//BackColor = Random.Generate(ColorValue.Zero, ColorValue.One).ToColor();
		}

		public Label LabelName
		{
			get { return labelName; }
		}

		public void LabelNameSetText( string value )
		{
			if( labelNameText != value )
			{
				labelNameText = value;
				if( labelNameText == null )
					labelNameText = "";

				var index = labelNameText.IndexOf( " (" );
				if( index != -1 )
				{
					labelName.Text = labelNameText.Substring( 0, index );

					labelNameTextAdditional = labelNameText.Substring( index + 1 );
					if( labelNameTextAdditional.Length > 2 && labelNameTextAdditional[ 0 ] == '(' && labelNameTextAdditional[ labelNameTextAdditional.Length - 1 ] == ')' )
						labelNameTextAdditional = labelNameTextAdditional.Substring( 1, labelNameTextAdditional.Length - 2 );
				}
				else
					labelName.Text = labelNameText;
			}
		}

		private void LabelName_Paint( object sender, PaintEventArgs e )
		{
			if( !string.IsNullOrEmpty( labelNameTextAdditional ) )
			{
				var label = (Label)sender;

				var size = TextRenderer.MeasureText( label.Text + " ", label.Font );
				var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;

				var color = ( DrawingUtility.ToColorValue( label.BackColor ).ToVector4F() * 0.7f + DrawingUtility.ToColorValue( label.ForeColor ).ToVector4F() * 0.3f );
				var color2 = DrawingUtility.ToColor( color.ToColorValue() );//.ToColor();

				TextRenderer.DrawText( e.Graphics, labelNameTextAdditional, label.Font, new System.Drawing.Rectangle( size.Width, 0, label.Size.Width - size.Width, size.Height ), color2, flags );

				//TextRenderer.DrawText( e.Graphics, labelNameTextAdditional, label.Font, new System.Drawing.Rectangle( size.Width, 0, label.Size.Width - size.Width, label.Size.Height ), color2, flags );
			}
		}

		public void LabelNameSetToolTip( string value )
		{
			if( propertyToolTip.GetToolTip( labelName ) != value )
				propertyToolTip.SetToolTip( labelName, value );
			//if( propertyToolTip.GetToolTip( labelName ) == string.Empty )
			//	propertyToolTip.SetToolTip( labelName, value );
		}

		public void ButtonExpandInit()
		{
			buttonExpand = new KryptonButton();

			buttonExpand.Location = new Point( 2, DpiHelper.Default.ScaleValue( 5 ) );
			buttonExpand.Size = buttonExpandSize;
			if( !EditorAPI2.DarkTheme )
				buttonExpand.StateNormal.Back.Color1 = Color.WhiteSmoke;
			buttonExpand.TabIndex = 0;
			if( EditorAPI2.DarkTheme )
				buttonExpand.Values.Image = EditorResourcesCache.GetImage( EditorAPI2.DPIScale >= 1.5 ? "Plus_Big_Dark" : "Plus_small3_Dark" );
			else
				buttonExpand.Values.Image = EditorResourcesCache.GetImage( EditorAPI2.DPIScale >= 1.5 ? "Plus_Big" : "Plus_small3" );
			buttonExpand.Values.Text = "";
			buttonExpand.Visible = false;

			Controls.Add( buttonExpand );
		}

		public KryptonButton ButtonExpand
		{
			get { return buttonExpand; }
		}

		public void ButtonDefaultValueInit()
		{
			buttonDefaultValue = new KryptonButton();

			buttonDefaultValue.Location = new Point( 0, DpiHelper.Default.ScaleValue( 6 ) );
			buttonDefaultValue.Size = buttonDefaultValueSize;
			buttonDefaultValue.StateCommon.Border.Draw = InheritBool.False;
			buttonDefaultValue.StateCommon.Border.DrawBorders = PaletteDrawBorders.Top | PaletteDrawBorders.Bottom | PaletteDrawBorders.Left | PaletteDrawBorders.Right;
			buttonDefaultValue.StateDisabled.Back.Draw = InheritBool.False;
			buttonDefaultValue.StateNormal.Back.Draw = InheritBool.False;
			buttonDefaultValue.TabIndex = 2;
			propertyToolTip.SetToolTip( this.buttonDefaultValue, EditorLocalization2.Translate( "SettingsWindow", "Reset to default." ) );
			buttonDefaultValue.Values.Text = "";

			Controls.Add( buttonDefaultValue );
		}

		public KryptonButton ButtonDefaultValue
		{
			get { return buttonDefaultValue; }
		}

		public void ButtonReferenceInit()
		{
			buttonReference = new KryptonButton();

			buttonReference.Location = new Point( 0, DpiHelper.Default.ScaleValue( 3 ) );
			buttonReference.Size = buttonReferenceSize;
			if( !EditorAPI2.DarkTheme )
				buttonReference.StateNormal.Back.Color1 = Color.WhiteSmoke;
			buttonReference.TabIndex = 3;
			buttonReference.Values.Text = "";
			buttonReference.Visible = false;

			Controls.Add( buttonReference );
		}

		public KryptonButton ButtonReference
		{
			get { return buttonReference; }
		}

		public void ButtonReferenceSetToolTip( string value )
		{
			if( buttonReferenceCurrentToolTip != value && buttonReference != null )
			{
				buttonReferenceCurrentToolTip = value;
				propertyToolTip.SetToolTip( buttonReference, value );
			}
		}

		public void SetToolTip( Control control, string caption )
		{
			if( propertyToolTip.GetToolTip( control ) != caption )
				propertyToolTip.SetToolTip( control, caption );
		}

		public void ButtonTypeInit()
		{
			buttonType = new KryptonButton();

			buttonType.Location = new Point( 0, DpiHelper.Default.ScaleValue( 3 ) );
			buttonType.Size = DpiHelper.Default.ScaleValue( new Size( 22, 19 ) );// 8 ) );
			buttonType.TabIndex = 6;
			propertyToolTip.SetToolTip( buttonType, EditorLocalization2.Translate( "SettingsWindow", "Select a class type." ) );
			buttonType.Values.Text = "...";
			buttonType.Visible = false;

			Controls.Add( buttonType );
		}

		public KryptonButton ButtonType
		{
			get { return buttonType; }
		}

		public Control EditorControl
		{
			get { return editorControl; }
			set
			{
				if( editorControl != null )
					Controls.Remove( editorControl );
				editorControl = value;

				Controls.Add( editorControl );

				// default
				SplitterPosition = (int)( this.Width / 2.5f );
			}
		}

		public int SplitterPosition
		{
			get { return splitterPosition; }
			set
			{
				if( splitterPosition == value )
					return;
				splitterPosition = value;
				UpdateLayout();
			}
		}

		protected override void WndProc( ref Message m )
		{
			// pass mouse events to parent.
			if( m.Msg == Internal.ComponentFactory.Krypton.Toolkit.PI.WM_NCHITTEST )
				m.Result = (IntPtr)Internal.ComponentFactory.Krypton.Toolkit.PI.HTTRANSPARENT;
			else
				base.WndProc( ref m );
		}

		internal virtual void UpdateLayout()
		{
			var offset2 = (int)( 6 * EditorAPI2.DPIScale );
			if( labelName.Width != splitterPosition - buttonExpandSize.Width - HierarchicalContainer.SpliterWidth - offset2 )
				labelName.Width = splitterPosition - buttonExpandSize.Width - HierarchicalContainer.SpliterWidth - offset2;
			if( labelName.Visible != !ShowOnlyEditorControl )
				labelName.Visible = !ShowOnlyEditorControl;

			int offset = DpiHelper.Default.ScaleValue( 1 );

			if( buttonDefaultValue != null )
			{
				if( buttonDefaultValue.Location != new Point( splitterPosition + offset, buttonDefaultValue.Location.Y ) )
					buttonDefaultValue.Location = new Point( splitterPosition + offset, buttonDefaultValue.Location.Y );
			}
			offset += buttonDefaultValueSize.Width + DpiHelper.Default.ScaleValue( 1 );

			if( buttonReference != null )
			{
				if( buttonReference.Location != new Point( splitterPosition + offset, buttonReference.Location.Y ) )
					buttonReference.Location = new Point( splitterPosition + offset, buttonReference.Location.Y );
			}
			offset += buttonReferenceSize.Width + DpiHelper.Default.ScaleValue( 4 );

			if( buttonType != null && buttonType.Visible )
			{
				if( buttonType.Location != new Point( splitterPosition + offset, buttonType.Location.Y ) )
					buttonType.Location = new Point( splitterPosition + offset, buttonType.Location.Y );
				offset += buttonType.Width + DpiHelper.Default.ScaleValue( 1 );
			}

			if( ShowOnlyEditorControl )
			{
				if( editorControl.Dock != DockStyle.Fill )
					editorControl.Dock = DockStyle.Fill;
			}
			else
			{
				if( editorControl.Location != new Point( splitterPosition + offset, 0 ) )
					editorControl.Location = new Point( splitterPosition + offset, 0 );
				var requiredWidth = Width - EditorControl.Location.X - DpiHelper.Default.ScaleValue( 4 );
				if( editorControl.Width != requiredWidth )
					editorControl.Width = requiredWidth;
			}
		}

		//void PaintLabelName( PaintEventArgs e )
		//{
		//this.labelName.AutoEllipsis = true;
		//this.labelName.Location = new System.Drawing.Point( 22, 6 );
		//this.labelName.Name = "labelName";
		//this.labelName.Size = new System.Drawing.Size( 55, 17 );
		//this.labelName.TabIndex = 1;
		//this.labelName.Text = "{Name}";
		//}

		protected override void OnPaint( PaintEventArgs e )
		{
			base.OnPaint( e );

			//PaintLabelName( e );

			if( HierarchicalContainer.DrawSplitter )
			{
				var color = EditorAPI2.DarkTheme ? Color.FromArgb( 65, 65, 65 ) : Color.FromArgb( 225, 225, 225 );

				var owner = Parent as HierarchicalContainer;
				//!!!!
				if( owner == null && Parent != null )
					owner = Parent.Parent as HierarchicalContainer;

				if( !owner.ParentFormResizing )
				{
					// splitter debug draw
					using( Pen myPen = new Pen( color ) )
					{
						myPen.Width = HierarchicalContainer.SpliterWidth;
						int pos = owner.SplitterPosition - HierarchicalContainer.SpliterWidth / 2;
						e.Graphics.DrawLine( myPen, pos, 0, pos, this.Height );
					}
				}
			}
		}

		public override string ToString()
		{
			return nameof( HCGridProperty ) + ": " + labelName.Text;
		}

		[Browsable( false )]
		public bool ShowOnlyEditorControl
		{
			get { return showOnlyEditorControl; }
			set { showOnlyEditorControl = value; }
		}
	}
}