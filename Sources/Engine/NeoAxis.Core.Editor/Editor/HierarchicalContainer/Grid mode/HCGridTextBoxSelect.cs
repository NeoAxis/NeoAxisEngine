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
	public partial class HCGridTextBoxSelect : EUserControl, IHCTextBoxSelect
	{
		public HCGridTextBoxSelect()
		{
			InitializeComponent();

			if( textBox != null )
				textBox.LikeLabel = UseReadOnlyLabel;

			if( EditorAPI2.DarkTheme )
				buttonSelect.Values.Image = Properties.Resources.DropDownButton_Dark;

			textBox.Location = new Point( 0, DpiHelper.Default.ScaleValue( 3 ) );
			textBox.AutoSize = false;
			textBox.Height = DpiHelper.Default.ScaleValue( 19 );

			buttonSelect.Location = new Point( buttonSelect.Location.X, DpiHelper.Default.ScaleValue( 3 ) );
			buttonSelect.Height = DpiHelper.Default.ScaleValue( 19 );

			if( DpiHelper.Default.DpiScaleFactor == 1 )
				buttonSelect.Width = 22;
		}

		bool useReadOnlyLabel = false;
		public bool UseReadOnlyLabel
		{
			get { return useReadOnlyLabel; }
			set
			{
				useReadOnlyLabel = value;
				if( textBox != null )
					textBox.LikeLabel = value;
			}
		}

		public EngineTextBox TextBox
		{
			get { return textBox; }
		}

		public KryptonButton ButtonSelect
		{
			get { return buttonSelect; }
		}
	}
}