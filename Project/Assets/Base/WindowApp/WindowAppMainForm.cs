using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using Dream;

namespace Project
{
	public class WindowAppMainForm : Dream.UIControl
	{
		public void ButtonExit_Click(Dream.UIButton sender)
		{
			EngineApp.NeedExit = true;
		}

		public void ButtonMessageBox_Click(Dream.UIButton sender)
		{
			MessageBoxWindow.Show(this, "The text of the message.", "Message");
		}
	}
}