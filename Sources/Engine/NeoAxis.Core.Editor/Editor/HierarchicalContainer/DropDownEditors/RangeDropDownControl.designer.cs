namespace NeoAxis.Editor
{
	partial class RangeDropDownControl
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing )
		{
			if( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			minLabel = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			maxLabel = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			minTextBox = new EngineTextBox();
			maxTextBox = new EngineTextBox();
			minTrackBar = new Internal.ComponentFactory.Krypton.Toolkit.KryptonTrackBar();
			maxTrackBar = new Internal.ComponentFactory.Krypton.Toolkit.KryptonTrackBar();
			SuspendLayout();
			// 
			// minLabel
			// 
			minLabel.AutoSize = false;
			minLabel.Location = new System.Drawing.Point( 4, 16 );
			minLabel.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			minLabel.Name = "minLabel";
			minLabel.Size = new System.Drawing.Size( 91, 31 );
			minLabel.TabIndex = 0;
			minLabel.Values.Text = "Minimum:";
			// 
			// maxLabel
			// 
			maxLabel.AutoSize = false;
			maxLabel.Location = new System.Drawing.Point( 4, 51 );
			maxLabel.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			maxLabel.Name = "maxLabel";
			maxLabel.Size = new System.Drawing.Size( 91, 39 );
			maxLabel.TabIndex = 1;
			maxLabel.Values.Text = "Maximum:";
			// 
			// minTextBox
			// 
			minTextBox.Location = new System.Drawing.Point( 90, 19 );
			minTextBox.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			minTextBox.Name = "minTextBox";
			minTextBox.Size = new System.Drawing.Size( 110, 28 );
			minTextBox.TabIndex = 2;
			minTextBox.TextChanged +=  anyTextBox_TextChanged ;
			minTextBox.Validated +=  anyTextBox_Validated ;
			// 
			// maxTextBox
			// 
			maxTextBox.Location = new System.Drawing.Point( 90, 59 );
			maxTextBox.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			maxTextBox.Name = "maxTextBox";
			maxTextBox.Size = new System.Drawing.Size( 110, 28 );
			maxTextBox.TabIndex = 3;
			maxTextBox.TextChanged +=  anyTextBox_TextChanged ;
			maxTextBox.Validated +=  anyTextBox_Validated ;
			// 
			// minTrackBar
			// 
			minTrackBar.DrawBackground = true;
			minTrackBar.Location = new System.Drawing.Point( 208, 15 );
			minTrackBar.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			minTrackBar.Name = "minTrackBar";
			minTrackBar.Size = new System.Drawing.Size( 151, 26 );
			minTrackBar.TabIndex = 4;
			minTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
			// 
			// maxTrackBar
			// 
			maxTrackBar.DrawBackground = true;
			maxTrackBar.Location = new System.Drawing.Point( 208, 55 );
			maxTrackBar.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			maxTrackBar.Name = "maxTrackBar";
			maxTrackBar.Size = new System.Drawing.Size( 151, 26 );
			maxTrackBar.TabIndex = 5;
			maxTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
			// 
			// RangeDropDownControl
			// 
			AutoScaleDimensions = new System.Drawing.SizeF( 8F, 20F );
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			BackColor = System.Drawing.SystemColors.Control;
			Controls.Add( maxTrackBar );
			Controls.Add( minTrackBar );
			Controls.Add( maxTextBox );
			Controls.Add( minTextBox );
			Controls.Add( maxLabel );
			Controls.Add( minLabel );
			Margin = new System.Windows.Forms.Padding( 5, 6, 5, 6 );
			MaximumSize = new System.Drawing.Size( 10000, 12500 );
			Name = "RangeDropDownControl";
			Size = new System.Drawing.Size( 374, 109 );
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion

		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel minLabel;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel maxLabel;
		private EngineTextBox minTextBox;
		private EngineTextBox maxTextBox;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonTrackBar minTrackBar;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonTrackBar maxTrackBar;
	}
}