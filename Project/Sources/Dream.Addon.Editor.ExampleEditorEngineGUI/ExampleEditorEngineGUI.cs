// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dream.Editor;

namespace Dream.Addon.ExampleEditorEngineGUI
{
	[AddToResourcesWindow( @"Addons\Examples\Example Editor Engine GUI" )]
	[EditorControl( typeof( ExampleEditorEngineGUIEditor ) )]
	public class ExampleEditorEngineGUI : Component
	{
		public string ValueToDisplay { get; set; } = "Value to display";
	}
}
