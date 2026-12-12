namespace NeoAxis.Editor
{
    partial class StartPageWindow
	{
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			timer1 = new System.Windows.Forms.Timer( components );
			kryptonLabelSelectTheme = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			kryptonLabelOpenScene = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			kryptonButtonLightTheme = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			kryptonButtonDarkTheme = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			contentBrowserOpenScene = new ContentBrowser();
			kryptonButtonOpenScene = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			kryptonButtonOpenStore = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			kryptonLabelEditorConfiguration = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			kryptonCheckBoxMinimizeRibbon = new Internal.ComponentFactory.Krypton.Toolkit.KryptonCheckBox();
			kryptonCheckBoxShowQATBelowRibbon = new Internal.ComponentFactory.Krypton.Toolkit.KryptonCheckBox();
			panelNewResource = new System.Windows.Forms.Panel();
			contentBrowserNewScene = new ContentBrowser();
			buttonCreateScene = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			kryptonLabelNewResource = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			panelStoreItems = new System.Windows.Forms.Panel();
			contentBrowserStoreItems = new ContentBrowser();
			kryptonButtonInstallStoreItem = new Internal.ComponentFactory.Krypton.Toolkit.KryptonButton();
			kryptonLabelStoreItems = new Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel();
			panelNewResource.SuspendLayout();
			panelStoreItems.SuspendLayout();
			SuspendLayout();
			// 
			// timer1
			// 
			timer1.Tick +=  timer1_Tick ;
			// 
			// kryptonLabelSelectTheme
			// 
			kryptonLabelSelectTheme.Location = new System.Drawing.Point( 23, 29 );
			kryptonLabelSelectTheme.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonLabelSelectTheme.Name = "kryptonLabelSelectTheme";
			kryptonLabelSelectTheme.Size = new System.Drawing.Size( 105, 23 );
			kryptonLabelSelectTheme.TabIndex = 0;
			kryptonLabelSelectTheme.Values.Text = "Select theme:";
			// 
			// kryptonLabelOpenScene
			// 
			kryptonLabelOpenScene.Location = new System.Drawing.Point( 23, 587 );
			kryptonLabelOpenScene.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonLabelOpenScene.Name = "kryptonLabelOpenScene";
			kryptonLabelOpenScene.Size = new System.Drawing.Size( 96, 23 );
			kryptonLabelOpenScene.TabIndex = 0;
			kryptonLabelOpenScene.Values.Text = "Open scene:";
			// 
			// kryptonButtonLightTheme
			// 
			kryptonButtonLightTheme.Location = new System.Drawing.Point( 26, 60 );
			kryptonButtonLightTheme.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			kryptonButtonLightTheme.Name = "kryptonButtonLightTheme";
			kryptonButtonLightTheme.Size = new System.Drawing.Size( 140, 100 );
			kryptonButtonLightTheme.StateCommon.Back.Image = Properties.Resources.LightThemePreview;
			kryptonButtonLightTheme.TabIndex = 0;
			kryptonButtonLightTheme.Values.Text = "";
			kryptonButtonLightTheme.Click +=  kryptonButtonLightTheme_Click ;
			// 
			// kryptonButtonDarkTheme
			// 
			kryptonButtonDarkTheme.Location = new System.Drawing.Point( 174, 60 );
			kryptonButtonDarkTheme.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			kryptonButtonDarkTheme.Name = "kryptonButtonDarkTheme";
			kryptonButtonDarkTheme.Size = new System.Drawing.Size( 140, 100 );
			kryptonButtonDarkTheme.StateCommon.Back.Image = Properties.Resources.DarkThemePreview;
			kryptonButtonDarkTheme.TabIndex = 1;
			kryptonButtonDarkTheme.Values.Text = "";
			kryptonButtonDarkTheme.Click +=  kryptonButtonDarkTheme_Click ;
			// 
			// contentBrowserOpenScene
			// 
			contentBrowserOpenScene.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
			contentBrowserOpenScene.FilteringMode = null;
			contentBrowserOpenScene.Font = new System.Drawing.Font( "Segoe UI", 9F );
			contentBrowserOpenScene.ListViewModeOverride = null;
			contentBrowserOpenScene.Location = new System.Drawing.Point( 26, 617 );
			contentBrowserOpenScene.Margin = new System.Windows.Forms.Padding( 3, 2, 3, 2 );
			contentBrowserOpenScene.Mode = ContentBrowser.ModeEnum.Resources;
			contentBrowserOpenScene.Name = "contentBrowserOpenScene";
			contentBrowserOpenScene.ReadOnlyHierarchy = false;
			contentBrowserOpenScene.ShowToolBar = false;
			contentBrowserOpenScene.Size = new System.Drawing.Size( 904, 289 );
			contentBrowserOpenScene.TabIndex = 8;
			contentBrowserOpenScene.ThisIsSettingsWindow = false;
			// 
			// kryptonButtonOpenScene
			// 
			kryptonButtonOpenScene.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Left ;
			kryptonButtonOpenScene.Location = new System.Drawing.Point( 26, 919 );
			kryptonButtonOpenScene.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			kryptonButtonOpenScene.Name = "kryptonButtonOpenScene";
			kryptonButtonOpenScene.Size = new System.Drawing.Size( 117, 35 );
			kryptonButtonOpenScene.TabIndex = 9;
			kryptonButtonOpenScene.Values.Text = "Open Scene";
			kryptonButtonOpenScene.Click +=  kryptonButtonOpenScene_Click ;
			// 
			// kryptonButtonOpenStore
			// 
			kryptonButtonOpenStore.Anchor =  System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Right ;
			kryptonButtonOpenStore.Location = new System.Drawing.Point( 780, 29 );
			kryptonButtonOpenStore.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			kryptonButtonOpenStore.Name = "kryptonButtonOpenStore";
			kryptonButtonOpenStore.Size = new System.Drawing.Size( 117, 35 );
			kryptonButtonOpenStore.TabIndex = 10;
			kryptonButtonOpenStore.Values.Text = "Get Content";
			kryptonButtonOpenStore.Visible = false;
			kryptonButtonOpenStore.Click +=  kryptonButtonOpenStore_Click ;
			// 
			// kryptonLabelEditorConfiguration
			// 
			kryptonLabelEditorConfiguration.Location = new System.Drawing.Point( 349, 29 );
			kryptonLabelEditorConfiguration.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonLabelEditorConfiguration.Name = "kryptonLabelEditorConfiguration";
			kryptonLabelEditorConfiguration.Size = new System.Drawing.Size( 152, 23 );
			kryptonLabelEditorConfiguration.TabIndex = 7;
			kryptonLabelEditorConfiguration.Values.Text = "Editor configuration:";
			// 
			// kryptonCheckBoxMinimizeRibbon
			// 
			kryptonCheckBoxMinimizeRibbon.Location = new System.Drawing.Point( 355, 62 );
			kryptonCheckBoxMinimizeRibbon.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonCheckBoxMinimizeRibbon.Name = "kryptonCheckBoxMinimizeRibbon";
			kryptonCheckBoxMinimizeRibbon.Size = new System.Drawing.Size( 170, 23 );
			kryptonCheckBoxMinimizeRibbon.TabIndex = 2;
			kryptonCheckBoxMinimizeRibbon.Values.Text = "Minimize the Ribbon";
			kryptonCheckBoxMinimizeRibbon.CheckedChanged +=  kryptonCheckBoxMinimizeRibbon_CheckedChanged ;
			// 
			// kryptonCheckBoxShowQATBelowRibbon
			// 
			kryptonCheckBoxShowQATBelowRibbon.Location = new System.Drawing.Point( 355, 95 );
			kryptonCheckBoxShowQATBelowRibbon.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonCheckBoxShowQATBelowRibbon.Name = "kryptonCheckBoxShowQATBelowRibbon";
			kryptonCheckBoxShowQATBelowRibbon.Size = new System.Drawing.Size( 334, 23 );
			kryptonCheckBoxShowQATBelowRibbon.TabIndex = 3;
			kryptonCheckBoxShowQATBelowRibbon.Values.Text = "Show Quick Access Toolbar below the Ribbon";
			kryptonCheckBoxShowQATBelowRibbon.CheckedChanged +=  kryptonCheckBoxShowQATBelowRibbon_CheckedChanged ;
			// 
			// panelNewResource
			// 
			panelNewResource.Controls.Add( contentBrowserNewScene );
			panelNewResource.Controls.Add( buttonCreateScene );
			panelNewResource.Controls.Add( kryptonLabelNewResource );
			panelNewResource.Location = new System.Drawing.Point( 26, 185 );
			panelNewResource.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			panelNewResource.Name = "panelNewResource";
			panelNewResource.Size = new System.Drawing.Size( 404, 380 );
			panelNewResource.TabIndex = 9;
			// 
			// contentBrowserNewScene
			// 
			contentBrowserNewScene.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
			contentBrowserNewScene.FilteringMode = null;
			contentBrowserNewScene.Font = new System.Drawing.Font( "Segoe UI", 9F );
			contentBrowserNewScene.ListViewModeOverride = null;
			contentBrowserNewScene.Location = new System.Drawing.Point( 0, 30 );
			contentBrowserNewScene.Margin = new System.Windows.Forms.Padding( 3, 2, 3, 2 );
			contentBrowserNewScene.Mode = ContentBrowser.ModeEnum.Resources;
			contentBrowserNewScene.Name = "contentBrowserNewScene";
			contentBrowserNewScene.ReadOnlyHierarchy = false;
			contentBrowserNewScene.ShowToolBar = false;
			contentBrowserNewScene.Size = new System.Drawing.Size( 404, 302 );
			contentBrowserNewScene.TabIndex = 4;
			contentBrowserNewScene.ThisIsSettingsWindow = false;
			// 
			// buttonCreateScene
			// 
			buttonCreateScene.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Left ;
			buttonCreateScene.Location = new System.Drawing.Point( 0, 340 );
			buttonCreateScene.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			buttonCreateScene.Name = "buttonCreateScene";
			buttonCreateScene.Size = new System.Drawing.Size( 117, 35 );
			buttonCreateScene.TabIndex = 5;
			buttonCreateScene.Values.Text = "Create";
			// 
			// kryptonLabelNewResource
			// 
			kryptonLabelNewResource.Location = new System.Drawing.Point( -2, 0 );
			kryptonLabelNewResource.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonLabelNewResource.Name = "kryptonLabelNewResource";
			kryptonLabelNewResource.Size = new System.Drawing.Size( 109, 23 );
			kryptonLabelNewResource.TabIndex = 1;
			kryptonLabelNewResource.Values.Text = "New resource:";
			// 
			// panelStoreItems
			// 
			panelStoreItems.Controls.Add( contentBrowserStoreItems );
			panelStoreItems.Controls.Add( kryptonButtonInstallStoreItem );
			panelStoreItems.Controls.Add( kryptonLabelStoreItems );
			panelStoreItems.Location = new System.Drawing.Point( 436, 185 );
			panelStoreItems.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			panelStoreItems.Name = "panelStoreItems";
			panelStoreItems.Size = new System.Drawing.Size( 491, 380 );
			panelStoreItems.TabIndex = 10;
			// 
			// contentBrowserStoreItems
			// 
			contentBrowserStoreItems.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
			contentBrowserStoreItems.FilteringMode = null;
			contentBrowserStoreItems.Font = new System.Drawing.Font( "Segoe UI", 9F );
			contentBrowserStoreItems.ListViewModeOverride = null;
			contentBrowserStoreItems.Location = new System.Drawing.Point( 0, 30 );
			contentBrowserStoreItems.Margin = new System.Windows.Forms.Padding( 3, 2, 3, 2 );
			contentBrowserStoreItems.Mode = ContentBrowser.ModeEnum.Resources;
			contentBrowserStoreItems.Name = "contentBrowserStoreItems";
			contentBrowserStoreItems.ReadOnlyHierarchy = false;
			contentBrowserStoreItems.ShowToolBar = false;
			contentBrowserStoreItems.Size = new System.Drawing.Size( 491, 302 );
			contentBrowserStoreItems.TabIndex = 6;
			contentBrowserStoreItems.ThisIsSettingsWindow = false;
			// 
			// kryptonButtonInstallStoreItem
			// 
			kryptonButtonInstallStoreItem.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Left ;
			kryptonButtonInstallStoreItem.Location = new System.Drawing.Point( 0, 340 );
			kryptonButtonInstallStoreItem.Margin = new System.Windows.Forms.Padding( 4, 5, 4, 5 );
			kryptonButtonInstallStoreItem.Name = "kryptonButtonInstallStoreItem";
			kryptonButtonInstallStoreItem.Size = new System.Drawing.Size( 117, 35 );
			kryptonButtonInstallStoreItem.TabIndex = 7;
			kryptonButtonInstallStoreItem.Values.Text = "Learn More";
			// 
			// kryptonLabelStoreItems
			// 
			kryptonLabelStoreItems.Location = new System.Drawing.Point( -2, 0 );
			kryptonLabelStoreItems.Margin = new System.Windows.Forms.Padding( 3, 4, 3, 4 );
			kryptonLabelStoreItems.Name = "kryptonLabelStoreItems";
			kryptonLabelStoreItems.Size = new System.Drawing.Size( 154, 23 );
			kryptonLabelStoreItems.TabIndex = 9;
			kryptonLabelStoreItems.Values.Text = "Featured store items:";
			// 
			// StartPageWindow
			// 
			AutoScaleDimensions = new System.Drawing.SizeF( 8F, 20F );
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			Controls.Add( panelStoreItems );
			Controls.Add( panelNewResource );
			Controls.Add( kryptonCheckBoxShowQATBelowRibbon );
			Controls.Add( kryptonCheckBoxMinimizeRibbon );
			Controls.Add( kryptonLabelEditorConfiguration );
			Controls.Add( kryptonButtonOpenStore );
			Controls.Add( kryptonButtonOpenScene );
			Controls.Add( contentBrowserOpenScene );
			Controls.Add( kryptonButtonDarkTheme );
			Controls.Add( kryptonButtonLightTheme );
			Controls.Add( kryptonLabelOpenScene );
			Controls.Add( kryptonLabelSelectTheme );
			Margin = new System.Windows.Forms.Padding( 5, 6, 5, 6 );
			Name = "StartPageWindow";
			Size = new System.Drawing.Size( 957, 986 );
			WindowTitle = "Start Page";
			Load +=  StartPageWindow_Load ;
			panelNewResource.ResumeLayout( false );
			panelNewResource.PerformLayout();
			panelStoreItems.ResumeLayout( false );
			panelStoreItems.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Timer timer1;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabelSelectTheme;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabelOpenScene;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonLightTheme;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonDarkTheme;
		private ContentBrowser contentBrowserOpenScene;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonOpenScene;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonOpenStore;
		//private ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonDonate;
		//private ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonSubscribeToPro;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabelEditorConfiguration;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonCheckBox kryptonCheckBoxMinimizeRibbon;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonCheckBox kryptonCheckBoxShowQATBelowRibbon;
		private System.Windows.Forms.Panel panelNewResource;
		private ContentBrowser contentBrowserNewScene;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton buttonCreateScene;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabelNewResource;
		private System.Windows.Forms.Panel panelStoreItems;
		private ContentBrowser contentBrowserStoreItems;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButtonInstallStoreItem;
		private Internal.ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabelStoreItems;
	}
}