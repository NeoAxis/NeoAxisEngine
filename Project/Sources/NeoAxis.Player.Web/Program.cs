// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using NeoAxis.Cloud;

[assembly: SupportedOSPlatform( "browser" )]
namespace NeoAxis.Player.Web
{
	public static class Program
	{
		public static Uri BaseAddress { get; internal set; }
		internal static bool surfaceResized = false;
		static int framesRendered;
		static readonly TaskCompletionSource exitTcs = new TaskCompletionSource( TaskCreationOptions.RunContinuationsAsynchronously );

		public static async Task Main( string[] args )
		{
			System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo( "en-US" );
			System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo( "en-US" );

			//login in web apps as secure mode. loginsecuremode bearer
			if( args.Length >= 3 && args[ 0 ] == "loginsecuremode_projectid_code" )
			{
				long.TryParse( args[ 1 ], out var projectID );
				var code = args[ 2 ];
				CloudClientProcessUtility.ProjectID = projectID;
				CloudClientProcessUtility.VerificationCodeForSecureMode = code;
			}

			if( Debugger.IsAttached )
			{
				await Main2();
			}
			else
			{
				try
				{
					await Main2();
				}
				catch( Exception e )
				{
					Log.FatalAsException( e.ToString() );
				}
			}
		}

		[UnmanagedCallersOnly]
		public static int Frame( double time, nint userData )
		{
			if( surfaceResized )
			{
				surfaceResized = false;
				RenderingSystem.ApplicationRenderTarget?.WindowMovedOrResized( PlatformFunctionalityWeb.screenSize );
			}

			//!!!!
			//EngineApp.CreatedWindowApplicationIdle( false );

			if( framesRendered < 5 )
			{
				framesRendered++;
				if( framesRendered == 5 )
					Interop.HideLogo();
			}
			// //process input
			Engine.ProcessInputEvents();
			Engine.UpdateSoftInput();

			// //engine tick and render
			EngineApp.CreatedWindowApplicationIdle( false );

			// //update screen settings
			//Engine.UpdateScreenOrientation();

			//EngineApp.DoTick();

			if( EngineApp.NeedExit )
			{
				try
				{
					exitTcs.TrySetResult();
				}
				catch { }
				return 0;
			}
			return 1;
		}

		static async Task Main2()
		{
			Interop.Initialize();

			var client = new HttpClient();
			client.BaseAddress = BaseAddress;
			client.Timeout = new TimeSpan( 100, 0, 0 );

			if( await Engine.InitEngine( client ) )
			{
				VirtualFileSystem.SetMainThread( Thread.CurrentThread );

				unsafe
				{
					Emscripten.RequestAnimationFrameLoop( (delegate* unmanaged< double, nint, int >)&Frame, nint.Zero );
				}

				//wait until Frame reports exit
				if( !EngineApp.NeedExit )
				{
					try
					{
						await exitTcs.Task;
					}
					catch { }
				}
			}
			else
			{
				EngineApp.Shutdown();

				VirtualFileSystem.Shutdown();
			}
		}
	}
}
