// Copyright 2006-2026 Ivan Efimov. All rights reserved.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.IO.Compression;
using System.Linq;
using System.Xml;
using NeoAxis;

namespace CommandLineTools
{
	static partial class EditorCommandLineTools
	{
		public static bool Process()
		{
			if( SystemSettings.CommandLineParameters.ContainsKey( "-prepareProductAssets" ) )
			{
				var result = PrepareProductAssets.Process();
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-platformProjectPatchWithCopyFiles" ) )
			{
				var result = PlatformProjectPatch.Process( true );
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-platformProjectPatch" ) )
			{
				var result = PlatformProjectPatch.Process( false );
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-compile" ) )
			{
				var result = Compile.Process( null );
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-platformServer" ) )
			{
				var result = PlatformServer.Init();
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-compileRemote" ) )
			{
				var result = CompileRemote.Process();
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			if( SystemSettings.CommandLineParameters.ContainsKey( "-synchronizeFiles" ) )
			{
				var result = SynchronizeFiles.Process();
				Environment.Exit( result ? 0 : -1 );
				return true;
			}

			return false;
		}

		///////////////////////////////////////////////

		static class PrepareProductAssets
		{
			static SystemSettings.Platform Platform;
			static string ProjectFolder;
			static string AssetsFolder;
			//static string Platform;
			static string DestinationFolder;
			static bool CompressData;
			static bool ShaderCache;
			static bool FileCache;

			static readonly DateTime setTimeToFilesInZip = new DateTime( 2001, 1, 1, 1, 1, 1 );

			//

			static void CreateDirectory( string path )
			{
				Directory.CreateDirectory( path );

				//Directory.SetCreationTime( path, setTimeToFilesInZip );
				//Directory.SetLastWriteTime( path, setTimeToFilesInZip );
				//Directory.SetLastAccessTime( path, setTimeToFilesInZip );
			}

			static void FileCopy( string sourceFileName, string destFileName, bool overwrite )
			{
				File.Copy( sourceFileName, destFileName, overwrite );

				//File.SetCreationTime( destFileName, setTimeToFilesInZip );
				//File.SetLastWriteTime( destFileName, setTimeToFilesInZip );
				//File.SetLastAccessTime( destFileName, setTimeToFilesInZip );
			}

			public static void CopyFolder( string sourceFolder, string destFolder, NeoAxis.Range progressRange, IEnumerable<string> excludePaths = null )
			{
				if( !Directory.Exists( sourceFolder ) )
					return;

				CreateDirectory( destFolder );

				IEnumerable<FileInfo> allFiles = new DirectoryInfo( sourceFolder ).GetFiles( "*.*", SearchOption.AllDirectories ).ToList();
				IEnumerable<string> allDirs = Directory.GetDirectories( sourceFolder, "*", SearchOption.AllDirectories ).ToList();

				// filter if needed.
				if( excludePaths != null )
				{
					allFiles = allFiles.Where( file => excludePaths.All( p => !file.FullName.Contains( p ) ) );
					allDirs = allDirs.Where( dir => excludePaths.All( p => !dir.Contains( p ) ) );
				}

				long totalLength = 0;
				foreach( var fileInfo in allFiles )
					totalLength += fileInfo.Length;

				foreach( string dirPath in allDirs )
				{
					if( Directory.Exists( dirPath ) )
						CreateDirectory( dirPath.Replace( sourceFolder, destFolder ) );
				}

				long processedLength = 0;
				foreach( var fileInfo in allFiles )
				{
					if( File.Exists( fileInfo.FullName ) )
					{
						var destFileName = fileInfo.FullName.Replace( sourceFolder, destFolder );
						FileCopy( fileInfo.FullName, destFileName, true );
					}

					//if( buildInstance.RequestCancel )
					//{
					//	buildInstance.State = ProductBuildInstance.StateEnum.Cancelled;
					//	return;
					//}

					processedLength += fileInfo.Length;
					//buildInstance.SetProgressWithRange( (double)processedLength / (double)totalLength, progressRange );
				}
			}

			static void CopyIncludeExcludePaths( IEnumerable<string> paths, NeoAxis.Range progressRange )
			{
				var includePaths = new List<string>();
				var excludePathsRooted = new List<string>();
				foreach( var path in paths )
				{
					if( !path.Contains( "exclude:" ) )
						includePaths.Add( path );
					else
						excludePathsRooted.Add( Path.Combine( ProjectFolder, path.Replace( "exclude:", "" ) ) );
				}

				if( includePaths.Count != 0 )
				{
					var percentStep = progressRange.Size / includePaths.Count;
					var currentPercent = progressRange.Minimum;

					foreach( var includePath in includePaths )
					{
						var sourcePath = Path.Combine( ProjectFolder, includePath );
						var destPath = Path.Combine( DestinationFolder, includePath );

						//!!!!проценты от размера папки
						var percentRange = new NeoAxis.Range( currentPercent, currentPercent + percentStep );

						if( File.Exists( sourcePath ) )
						{
							var directoryName = Path.GetDirectoryName( destPath );
							if( !Directory.Exists( directoryName ) )
								Directory.CreateDirectory( directoryName );
							File.Copy( sourcePath, destPath, true );
						}
						else
							CopyFolder( sourcePath, destPath, percentRange, excludePathsRooted );

						//if( CheckCancel( buildInstance ) )
						//	return;

						currentPercent += percentStep;
					}
				}
			}

			static void CopyFilesToPackageFolder( string pathsParameter )// string selectedAssets, string excludedAssets )
			{
				//copy files
				{
					var paths = new List<string>();

					paths.Add( "Caches" );

					//Caches
					if( !ShaderCache )
						paths.Add( @"exclude:Caches\ShaderCache" );
					if( !FileCache )
						paths.Add( @"exclude:Caches\Files" );
					paths.Add( @"exclude:Caches\CSharpScripts\CSharpScripts.cache" );
					paths.Add( @"exclude:Caches\CSharpScripts\CSharpScripts.dll" );
					paths.Add( @"exclude:Caches\CSharpScripts\CSharpScripts.pdb" );

					//Paths
					foreach( var path in pathsParameter.Split( '\n', StringSplitOptions.RemoveEmptyEntries ) )
					{
						var path2 = path.Replace( "\r", "" );

						//comment support
						var index = path2.IndexOf( "//" );
						if( index != -1 )
							path2 = path2.Substring( 0, index );

						path2 = path2.Trim();

						if( path2 != "" )
							paths.Add( path2 );
					}
					//foreach( var path in pathsParameter.Split( '\n', StringSplitOptions.RemoveEmptyEntries ) )
					//{
					//	var path2 = path.Replace( "\r", "" ).Trim();
					//	if( path2 != "" )
					//		paths.Add( path2 );
					//}

					//remove rooted paths
					for( int n = 0; n < paths.Count; n++ )
						paths[ n ] = paths[ n ].Replace( ProjectFolder + Path.DirectorySeparatorChar, "" );

					//execute
					CopyIncludeExcludePaths( paths, new NeoAxis.Range( 0, 0.4 ) );
				}

				////copy Assets
				//{
				//	string sourceAssetsPath = AssetsFolder;
				//	string destAssetsPath = Path.Combine( DestinationFolder, "Assets" );

				//	var assetsExcludePaths = new List<string>();
				//	{
				//		assetsExcludePaths.Add( Path.Combine( sourceAssetsPath, @"Base\Tools" ) );
				//		assetsExcludePaths.Add( Path.Combine( sourceAssetsPath, @"Base\Learning" ) );

				//		var excluded = excludedAssets.Trim();
				//		if( !string.IsNullOrEmpty( excluded ) )
				//		{
				//			foreach( var v in excluded.Split( new char[] { ';', '\r', '\n' } ) )
				//			{
				//				var v2 = v.Trim( ' ', '\t' );
				//				if( !string.IsNullOrEmpty( v2 ) )
				//					assetsExcludePaths.Add( Path.Combine( sourceAssetsPath, v2 ) );
				//			}
				//		}
				//	}

				//	bool skipDefaultBehavior = false;

				//	var values = selectedAssets.Trim();// SelectedAssets.Value.Trim();
				//	if( !string.IsNullOrEmpty( values ) )
				//	{
				//		foreach( var v in values.Split( new char[] { ';', '\r', '\n' } ) )
				//		{
				//			var v2 = v.Trim( ' ', '\t' );
				//			if( !string.IsNullOrEmpty( v2 ) )
				//			{
				//				var sourceFolder2 = Path.Combine( AssetsFolder, v2 );
				//				var destFolder2 = Path.Combine( DestinationFolder, "Assets", v2 );
				//				var percentRange2 = new Range( 0.0, 0.0 );

				//				CopyFolder( sourceFolder2, destFolder2, percentRange2, assetsExcludePaths );

				//				//if( CheckCancel( buildInstance ) )
				//				//	return;
				//			}
				//		}

				//		skipDefaultBehavior = true;
				//	}

				//	if( !skipDefaultBehavior )
				//		CopyFolder( AssetsFolder, destAssetsPath, new Range( 0.0, 0.3 ), assetsExcludePaths );
				//}

				////copy Caches
				//{
				//	string sourceCachesPath = Path.Combine( ProjectFolder, "Caches" );
				//	string destCachesPath = Path.Combine( DestinationFolder, "Caches" );

				//	var excludePaths = new List<string>();
				//	if( !ShaderCache )
				//		excludePaths.Add( @"Caches\ShaderCache" );
				//	if( !FileCache )
				//		excludePaths.Add( @"Caches\Files" );

				//	CopyFolder( sourceCachesPath, destCachesPath, new Range( 0.3, 0.4 ), excludePaths );
				//}


				//copy Binaries\NeoAxis.DefaultSettings.config
				{
					string sourceFolder = Path.Combine( ProjectFolder, "Binaries", "NeoAxis.Internal" );
					string destFolder = Path.Combine( DestinationFolder, "Binaries", "NeoAxis.Internal" );

					if( !Directory.Exists( destFolder ) )
						CreateDirectory( destFolder );

					FileCopy( Path.Combine( sourceFolder, "NeoAxis.DefaultSettings.config" ), Path.Combine( destFolder, "NeoAxis.DefaultSettings.config" ), true );
				}

				////copy Binaries
				//{
				//	string sourceFolder = Path.Combine( VirtualFileSystem.Directories.Project, "Binaries" );
				//	string destFolder = Path.Combine( DestinationFolder, "Binaries" );

				//	var excludePaths = new List<string>();
				//	excludePaths.AddRange( GetPlatformsExcludePaths() );

				//	CopyFolder( sourceFolder, destFolder, buildInstance, new Range( 0.4, 0.5 ), excludePaths );

				//	if( CheckCancel( buildInstance ) )
				//		return;
				//}

				////copy part of Sources
				//{
				//	var sourceFolder = Path.Combine( VirtualFileSystem.Directories.Project, "Sources" );
				//	string destFolder = Path.Combine( DestinationFolder, "Sources" );
				//	//copy Sources\Sources.Android.sln
				//	CopyFiles( sourceFolder, destFolder, buildInstance, new Range( 0.5, 0.6 ), "Sources.Android.sln" );
				//	//copy Sources\NeoAxis.Player.Android
				//	CopyFolder( Path.Combine( sourceFolder, "NeoAxis.Player.Android" ), Path.Combine( destFolder, "NeoAxis.Player.Android" ), buildInstance, new Range( 0.6, 0.7 ) );
				//}

				//create Project.zip
				{
					var destinationFileName = Path.Combine( DestinationFolder, "Project.zip" );// @"Sources\NeoAxis.Player.Android\Assets\Project.zip" );
					var compressionLevel = CompressData/* CompressData.Value*/ ? CompressionLevel.Optimal : CompressionLevel.NoCompression;

					if( File.Exists( destinationFileName ) )
						File.Delete( destinationFileName );

					var paths = new List<string>();
					paths.Add( Path.Combine( DestinationFolder, "Assets" ) );
					paths.Add( Path.Combine( DestinationFolder, @"Binaries\NeoAxis.Internal\NeoAxis.DefaultSettings.config" ) );
					paths.Add( Path.Combine( DestinationFolder, "Caches" ) );

					using( var archive = ZipFile.Open( destinationFileName, ZipArchiveMode.Create ) )
					{
						foreach( var path in paths )
						{
							if( Directory.Exists( path ) )
							{
								foreach( var file in Directory.GetFiles( path, "*.*", SearchOption.AllDirectories ) )
								{
									//read
									var bytes = File.ReadAllBytes( file );

									//write
									var fileName = file.Substring( DestinationFolder.Length + 1 );
									var entry = archive.CreateEntry( fileName, compressionLevel );
									entry.LastWriteTime = new DateTimeOffset( setTimeToFilesInZip );
									using( var stream = entry.Open() )
										stream.Write( bytes, 0, bytes.Length );
								}
							}
							else if( File.Exists( path ) )
							{
								//read
								var bytes = File.ReadAllBytes( path );

								//write
								var fileName = path.Substring( DestinationFolder.Length + 1 );
								var entry = archive.CreateEntry( fileName, compressionLevel );
								entry.LastWriteTime = new DateTimeOffset( setTimeToFilesInZip );
								using( var stream = entry.Open() )
									stream.Write( bytes, 0, bytes.Length );
							}
						}
					}

					//create .hash file
					{
						string hashString = "";

						using( var stream = File.Open( destinationFileName, FileMode.Open ) )
						{
							using( var hashAlgorithm1 = System.Security.Cryptography.SHA1.Create() )
							{
								var hash = hashAlgorithm1.ComputeHash( stream );

								var sb = new StringBuilder( hash.Length * 2 );
								foreach( byte b in hash )
									sb.Append( b.ToString( "X2" ) );

								hashString = sb.ToString();
							}
						}

						var fileName = destinationFileName + ".hash";
						File.WriteAllText( fileName, hashString );
					}
				}

				//delete Assets, Caches, Binaries
				////delete Assets, Caches, Binaries\NeoAxis.Internal\Tips, Binaries\NeoAxis.Internal\Tools
				{
					var destFolder = Path.Combine( DestinationFolder, "Assets" );
					if( Directory.Exists( destFolder ) )
						Directory.Delete( destFolder, true );

					destFolder = Path.Combine( DestinationFolder, "Caches" );
					if( Directory.Exists( destFolder ) )
						Directory.Delete( destFolder, true );

					destFolder = Path.Combine( DestinationFolder, "Binaries" );
					if( Directory.Exists( destFolder ) )
						Directory.Delete( destFolder, true );

					//destFolder = Path.Combine( buildInstance.DestinationFolder, @"Binaries\NeoAxis.Internal\Tips" );
					//if( Directory.Exists( destFolder ) )
					//	Directory.Delete( destFolder, true );

					//destFolder = Path.Combine( buildInstance.DestinationFolder, @"Binaries\NeoAxis.Internal\Tools" );
					//if( Directory.Exists( destFolder ) )
					//	Directory.Delete( destFolder, true );
				}

			}

			public static bool Process()
			{
				Console.WriteLine( "CommandLineTools: PrepareProductAssets: Preparing Project.zip..." );

				var exeFullPath = Environment.GetCommandLineArgs()[ 0 ];

				//!!!!
				//{
				//	Console.WriteLine( "EXE FULL PATH:" );
				//	Console.WriteLine( exeFullPath );
				//	Console.WriteLine( "EXE FULL PATH END" );
				//}

				var projectFullPath = "";
				{
					var index = exeFullPath.IndexOf( "\\Binaries\\NeoAxis.Internal" );
					if( index != -1 )
						projectFullPath = exeFullPath.Substring( 0, index );
				}

				//!!!!
				{
					Console.WriteLine( "PROJECT FULL PATH:" );
					Console.WriteLine( projectFullPath );
					Console.WriteLine( "PROJECT FULL PATH END" );
				}

				if( string.IsNullOrEmpty( projectFullPath ) )
				{
					Console.WriteLine( "PrepareProductAssets: Project file path is not extracted from the command line parameters." );
					return false;
				}

				//!!!!
				////empty
				//{
				//	Console.WriteLine( "ASSEMBLY LOCATION:" );
				//	Console.WriteLine( Assembly.GetExecutingAssembly().Location );
				//	Console.WriteLine( "ASSEMBLY LOCATION END" );
				//}

				//!!!!
				{
					Console.WriteLine( "COMMAND LINE:" );
					Console.WriteLine( Environment.CommandLine );
					Console.WriteLine( "COMMAND LINE END" );
				}

				//!!!!
				{
					Console.WriteLine( "Arguments START:" );
					foreach( var a in SystemSettings.CommandLineParameters )
						Console.WriteLine( a.Key + "=" + a.Value );
					Console.WriteLine( "END" );
				}

				//if( !SystemSettings.CommandLineParameters.TryGetValue( "-projectPath", out var projectPath ) )
				//{
				//	Console.WriteLine( "CommandLineTools: -projectPath is not specified." );
				//	return false;
				//}

				if( !SystemSettings.CommandLineParameters.TryGetValue( "-productFile", out var productFile ) )
				{
					Console.WriteLine( "CommandLineTools: -productFile is not specified." );
					return false;
				}
				//if( !SystemSettings.CommandLineParameters.TryGetValue( "-prepareProductAssets", out var productFileName ) )
				//	return;

				if( !SystemSettings.CommandLineParameters.TryGetValue( "-destinationFolder", out var destinationFolder ) )
				{
					Console.WriteLine/*Log.Warning*/( "PrepareProductAssets: -destinationFolder is not specified." );
					return false;
				}

				if( !SystemSettings.CommandLineParameters.TryGetValue( "-platform", out var platform ) )
				{
					Console.WriteLine( "PrepareProductAssets: -platform is not specified." );
					return false;
				}
				if( !Enum.TryParse( platform, out Platform ) )
				{
					Console.WriteLine( "PrepareProductAssets: Unable to parse platform parameter value \'{0}\'.", platform );
					return false;
				}

				if( !Path.IsPathRooted( projectFullPath ) )
				{
					Console.WriteLine( "PrepareProductAssets: -projectPath the path is not rooted." );
					return false;
				}

				//if( !Path.IsPathRooted( productFullPath ) )
				//{
				//	Log.Warning( "PrepareProductAssets: -prepareProductAssets the path is not rooted." );
				//	return;
				//}

				ProjectFolder = projectFullPath;
				AssetsFolder = Path.Combine( ProjectFolder, "Assets" );
				var productFullPath = Path.Combine( AssetsFolder, productFile );

				//ProjectFolder = Path.GetFullPath( Path.Combine( Path.GetDirectoryName( Assembly.GetExecutingAssembly().Location ), ".." ) );
				//AssetsFolder = Path.Combine( ProjectFolder, "Assets" );
				//var productFullPath = Path.Combine( AssetsFolder, productFileName );

				DestinationFolder = destinationFolder;


				var block = TextBlockUtility.LoadFromRealFile( productFullPath, out var error );
				if( !string.IsNullOrEmpty( error ) )
				{
					Console.WriteLine( $"Unable to load \'{productFullPath}\'. " + error );
					return false;
				}

				//delete old Project.zip. Project.zip.hash

				try
				{
					var f = Path.Combine( DestinationFolder, "Project.zip" );
					if( File.Exists( f ) )
						File.Delete( f );

					f = Path.Combine( DestinationFolder, "Project.zip.hash" );
					if( File.Exists( f ) )
						File.Delete( f );

					f = Path.Combine( DestinationFolder, "Assets" );
					if( Directory.Exists( f ) )
						Directory.Delete( f, true );

					f = Path.Combine( DestinationFolder, "Binaries" );
					if( Directory.Exists( f ) )
						Directory.Delete( f, true );

					f = Path.Combine( DestinationFolder, "Caches" );
					if( Directory.Exists( f ) )
						Directory.Delete( f, true );
				}
				catch( Exception e )
				{
					Console.WriteLine( e.Message );
					return false;
				}

				//read options

				var childBlock = block.Children[ 0 ];

				string pathsParameter;
				if( childBlock.AttributeExists( "Paths" ) )
					pathsParameter = childBlock.GetAttribute( "Paths" );
				else
				{
					//default value
					var lines = new string[]
					{
						"Assets",
						@"exclude:Assets\Base\Build",
						@"exclude:Assets\Base\Tools",
						@"exclude:Assets\Base\Learning",
						@"exclude:Assets\Base\Fonts\FlowGraphEditor.ttf",
						@"exclude:Assets\Base\Fonts\FlowGraphEditor.ttf.settings"
					};
					pathsParameter = string.Join( "\r\n", lines );
				}

				//var pathsParameter = childBlock.GetAttribute( "Paths" );

				//var selectedAssets = childBlock.GetAttribute( "SelectedAssets" );
				//var excludedAssets = childBlock.GetAttribute( "ExcludedAssets" );

				if( !bool.TryParse( childBlock.GetAttribute( "CompressData", "True" ), out CompressData ) )
					CompressData = true;
				if( !bool.TryParse( childBlock.GetAttribute( "FileCache", "True" ), out FileCache ) )
					FileCache = true;
				if( !bool.TryParse( childBlock.GetAttribute( "ShaderCache", "True" ), out ShaderCache ) )
					ShaderCache = true;

				//process

				try
				{
					CopyFilesToPackageFolder( pathsParameter );// selectedAssets, excludedAssets );
				}
				catch( Exception e )
				{
					//!!!!new
					Console.WriteLine( "Exception: " + e.Message );

					Console.WriteLine( e.Message );
					return false;
				}

				//!!!!temp
				Console.WriteLine( "Done" );

				//Log.Warning( "Done" );

				return true;
			}
		}

		///////////////////////////////////////////////

		public static class PlatformProjectPatch
		{
			static bool ProcessCsprojWithCopyFiles( string destFile, string baseProjectFileName, out string error, out bool changed )
			{
				error = "";
				changed = false;

				var sourceFolder = Path.GetFullPath( Path.GetDirectoryName( baseProjectFileName ) );
				var destFolder = Path.GetDirectoryName( destFile );

				var toInclude = new ESet<string>();
				{
					var xmldoc2 = new XmlDocument();
					xmldoc2.Load( baseProjectFileName );

					var mgr2 = new XmlNamespaceManager( xmldoc2.NameTable );
					mgr2.AddNamespace( "df", xmldoc2.DocumentElement.NamespaceURI );

					//EnableDefaultCompileItems
					{
						var defaultCompileItems = true;
						foreach( XmlNode node in xmldoc2.GetElementsByTagName( "EnableDefaultCompileItems" ) )
						{
							if( !string.IsNullOrEmpty( node.InnerText ) )
							{
								defaultCompileItems = bool.Parse( node.InnerText );
								break;
							}
						}

						if( defaultCompileItems )
						{

							//!!!!


							foreach( var f in Directory.GetFiles( sourceFolder, "*.cs", SearchOption.AllDirectories ) )
							{
								var name = f.Replace( sourceFolder + "\\", "" );

								//skip some files
								var fileName = Path.GetFileName( name );
								if( fileName == "AssemblyInfo.cs" )
									continue;

								toInclude.AddWithCheckAlreadyContained( name );
							}
						}
					}

					//Compile Include
					{
						var list = xmldoc2.SelectNodes( "//df:Compile", mgr2 );
						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Include" ];
							if( attr != null )
							{
								var name = attr.Value;

								//skip some files
								var fileName = Path.GetFileName( name );
								if( fileName == "AssemblyInfo.cs" )
									continue;

								toInclude.AddWithCheckAlreadyContained( name );
							}
						}
					}

					//Compile Remove
					{
						var list = xmldoc2.SelectNodes( "//df:Compile", mgr2 );
						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Remove" ];
							if( attr != null )
							{
								var t = attr.Value;

								if( t.Length >= 2 && t[ t.Length - 2 ] == '*' && t[ t.Length - 1 ] == '*' )
								{
									var t2 = t.Substring( 0, t.Length - 2 );

									again:;
									foreach( var name in toInclude )
									{
										if( name.Length >= t2.Length && name.Substring( 0, t2.Length ) == t2 )
										{
											toInclude.Remove( name );
											goto again;
										}
									}
								}
								else
									toInclude.Remove( t );
							}
						}
					}
				}

				//copy files to Project folder
				{
					var projectDestFolder = Path.Combine( Path.GetDirectoryName( destFile ), "Project" );

					if( !Directory.Exists( projectDestFolder ) )
						Directory.CreateDirectory( projectDestFolder );

					foreach( var fileName in toInclude )
					{
						var sourceFileName = Path.Combine( sourceFolder, fileName );
						var destFileName = Path.Combine( projectDestFolder, fileName );

						////skip some files
						//if( fileName == "AssemblyInfo.cs" )
						//	continue;

						var directoryName = Path.GetDirectoryName( destFileName );
						if( !Directory.Exists( directoryName ) )
							Directory.CreateDirectory( directoryName );

						//copy file. skip when file is the same
						var copyFile = true;
						if( File.Exists( destFileName ) )
						{
							var sourceBytes = File.ReadAllBytes( sourceFileName );
							var destBytes = File.ReadAllBytes( destFileName );
							if( sourceBytes.Length == destBytes.Length )
							{
								copyFile = false;
								for( int n = 0; n < sourceBytes.Length; n++ )
								{
									if( sourceBytes[ n ] != destBytes[ n ] )
									{
										copyFile = true;
										break;
									}
								}
							}
						}
						if( copyFile )
						{
							File.Copy( sourceFileName, destFileName, true );
							changed = true;
						}
					}

					//delete not needed files in Project folder
					{
						var files = Directory.GetFiles( projectDestFolder, "*.*", SearchOption.AllDirectories );
						foreach( var file in files )
						{
							var name = file.Replace( projectDestFolder + "\\", "" );
							if( !toInclude.Contains( name ) )
							{
								File.Delete( file );
								changed = true;
							}
						}
					}

					//delete empty folders from Project folder
					{
						var directories = Directory.GetDirectories( projectDestFolder, "*", SearchOption.AllDirectories );
						foreach( var dir in directories )
						{
							if( Directory.GetFiles( dir ).Length == 0 && Directory.GetDirectories( dir ).Length == 0 )
							{
								Directory.Delete( dir );
								changed = true;
							}
						}
					}
				}

				//update csproj
				{
					var xmldoc = new XmlDocument();
					xmldoc.Load( destFile );

					var mgr = new XmlNamespaceManager( xmldoc.NameTable );
					mgr.AddNamespace( "df", xmldoc.DocumentElement.NamespaceURI );

					//find parent to add

					XmlNode itemGroupNode = null;
					{
						var list = xmldoc.SelectNodes( "//df:Compile", mgr );
						foreach( XmlNode node in list )
						{
							itemGroupNode = node.ParentNode;
							break;
						}
					}

					var toIncludesWithProjectPrefix = new ESet<string>();
					foreach( var fileName in toInclude )
						toIncludesWithProjectPrefix.Add( "Project\\" + fileName );

					var nodesChanged = false;

					//remove
					{
						var nodesToRemove = new List<XmlNode>();

						var list = xmldoc.SelectNodes( "//df:Compile", mgr );
						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Include" ];
							if( attr != null )
							{
								var name = attr.Value;

								//if contains Project prefix then can remove
								if( name.StartsWith( "Project\\" ) )
								{
									if( toIncludesWithProjectPrefix.Contains( name ) )
										toIncludesWithProjectPrefix.Remove( name );
									else
										nodesToRemove.Add( node );
								}
							}
						}

						foreach( var node in nodesToRemove.GetReverse() )
							node.ParentNode.RemoveChild( node );

						if( nodesToRemove.Count != 0 )
							nodesChanged = true;
					}

					//add
					foreach( var fileName in toIncludesWithProjectPrefix )
					{
						var node = xmldoc.CreateNode( XmlNodeType.Element, "Compile", null );
						var includeAttribute = xmldoc.CreateAttribute( "Include" );
						includeAttribute.Value = fileName;
						node.Attributes.Append( includeAttribute );
						itemGroupNode.AppendChild( node );

						nodesChanged = true;
					}

					//save

					if( nodesChanged )
					{
						var oldFile = File.ReadAllText( destFile, Encoding.UTF8 );

						var stream = new MemoryStream();
						xmldoc.Save( stream );
						stream.Seek( 0, SeekOrigin.Begin );
						var reader = new StreamReader( stream );
						string text = reader.ReadToEnd();

						//remove xmlns=""
						text = text.Replace( " xmlns=\"\"", "" );

						if( oldFile != text )
						{
							File.WriteAllText( destFile, text );
							changed = true;
						}
					}

					return true;
				}
			}

			static bool ProcessCsproj( string destFile, string baseProjectFileName, out string error, out bool changed )
			{
				error = "";
				changed = false;

				string sourceFolder = Path.GetDirectoryName( destFile );

				var toInclude = new ESet<string>();
				{
					var xmldoc2 = new XmlDocument();
					xmldoc2.Load( baseProjectFileName );

					var mgr2 = new XmlNamespaceManager( xmldoc2.NameTable );
					mgr2.AddNamespace( "df", xmldoc2.DocumentElement.NamespaceURI );

					//EnableDefaultCompileItems
					{
						var defaultCompileItems = true;
						foreach( XmlNode node in xmldoc2.GetElementsByTagName( "EnableDefaultCompileItems" ) )
						{
							if( !string.IsNullOrEmpty( node.InnerText ) )
							{
								defaultCompileItems = bool.Parse( node.InnerText );
								break;
							}
						}

						if( defaultCompileItems )
						{
							foreach( var f in Directory.GetFiles( sourceFolder, "*.cs", SearchOption.AllDirectories ) )
							{
								var name = f.Replace( sourceFolder + "\\", "" );
								toInclude.AddWithCheckAlreadyContained( name );
							}
						}
					}

					//Compile Include
					{
						var list = xmldoc2.SelectNodes( "//df:Compile", mgr2 );
						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Include" ];
							if( attr != null )
							{
								var name = attr.Value;
								toInclude.AddWithCheckAlreadyContained( name );
							}
						}
					}

					//Compile Remove
					{
						var list = xmldoc2.SelectNodes( "//df:Compile", mgr2 );
						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Remove" ];
							if( attr != null )
							{
								var t = attr.Value;

								if( t.Length >= 2 && t[ t.Length - 2 ] == '*' && t[ t.Length - 1 ] == '*' )
								{
									var t2 = t.Substring( 0, t.Length - 2 );

									again:;
									foreach( var name in toInclude )
									{
										if( name.Length >= t2.Length && name.Substring( 0, t2.Length ) == t2 )
										{
											toInclude.Remove( name );
											goto again;
										}
									}
								}
								else
									toInclude.Remove( t );
							}
						}
					}

				}

				var xmldoc = new XmlDocument();
				xmldoc.Load( destFile );

				var mgr = new XmlNamespaceManager( xmldoc.NameTable );
				mgr.AddNamespace( "df", xmldoc.DocumentElement.NamespaceURI );

				//find parent to add

				XmlNode itemGroupNode = null;
				{
					var list = xmldoc.SelectNodes( "//df:Compile", mgr );
					foreach( XmlNode node in list )
					{
						itemGroupNode = node.ParentNode;
						break;
					}
				}

				var nodesChanged = false;

				//remove
				{
					var nodesToRemove = new List<XmlNode>();

					var list = xmldoc.SelectNodes( "//df:Compile", mgr );
					foreach( XmlNode node in list )
					{
						var attr = node.Attributes[ "Include" ];
						if( attr != null )
						{
							var name = attr.Value;

							if( toInclude.Contains( name ) )
								toInclude.Remove( name );
							else
								nodesToRemove.Add( node );
						}
					}

					foreach( var node in nodesToRemove.GetReverse() )
						node.ParentNode.RemoveChild( node );

					if( nodesToRemove.Count != 0 )
						nodesChanged = true;
				}

				//add
				foreach( var fileName in toInclude )
				{
					var node = xmldoc.CreateNode( XmlNodeType.Element, "Compile", null );
					var includeAttribute = xmldoc.CreateAttribute( "Include" );
					includeAttribute.Value = fileName;
					node.Attributes.Append( includeAttribute );
					itemGroupNode.AppendChild( node );

					nodesChanged = true;
				}

				//save

				if( nodesChanged )
				{
					var oldFile = File.ReadAllText( destFile, Encoding.UTF8 );

					var stream = new MemoryStream();
					xmldoc.Save( stream );
					stream.Seek( 0, SeekOrigin.Begin );
					var reader = new StreamReader( stream );
					string text = reader.ReadToEnd();

					//remove xmlns=""
					text = text.Replace( " xmlns=\"\"", "" );

					if( oldFile != text )
					{
						File.WriteAllText( destFile, text );
						changed = true;
					}
				}

				return true;
			}

			static bool ProcessVcxproj( string destFile, string baseProjectFileName, out string error, out bool changed )
			{
				error = "";
				changed = false;


				var toInclude = new ESet<string>();
				{
					var xmldoc2 = new XmlDocument();
					xmldoc2.Load( baseProjectFileName );

					var mgr2 = new XmlNamespaceManager( xmldoc2.NameTable );
					mgr2.AddNamespace( "df", xmldoc2.DocumentElement.NamespaceURI );//"http://schemas.microsoft.com/developer/msbuild/2003" );

					//ClCompile Include
					{
						var list = xmldoc2.SelectNodes( "//df:ClCompile", mgr2 );

						//!!!!есть еще ClInclude, None

						foreach( XmlNode node in list )
						{
							var attr = node.Attributes[ "Include" ];
							if( attr != null )
							{
								var name = attr.Value;
								toInclude.AddWithCheckAlreadyContained( name );
							}
						}
					}

					//!!!!
					//					//Compile Remove
					//					{
					//						var list = xmldoc2.SelectNodes( "//df:Compile", mgr2 );
					//						foreach( XmlNode node in list )
					//						{
					//							var attr = node.Attributes[ "Remove" ];
					//							if( attr != null )
					//							{
					//								var t = attr.Value;

					//								if( t.Length >= 2 && t[ t.Length - 2 ] == '*' && t[ t.Length - 1 ] == '*' )
					//								{
					//									var t2 = t.Substring( 0, t.Length - 2 );

					//again:;
					//									foreach( var name in toInclude )
					//									{
					//										if( name.Length >= t2.Length && name.Substring( 0, t2.Length ) == t2 )
					//										{
					//											toInclude.Remove( name );
					//											goto again;
					//										}
					//									}
					//								}
					//								else
					//									toInclude.Remove( t );
					//							}
					//						}
					//					}

				}

				var xmldoc = new XmlDocument();
				xmldoc.Load( destFile );

				var mgr = new XmlNamespaceManager( xmldoc.NameTable );
				mgr.AddNamespace( "df", xmldoc.DocumentElement.NamespaceURI );

				//find parent to add

				XmlNode itemGroupNode = null;
				{
					var list = xmldoc.SelectNodes( "//df:ClCompile", mgr );
					foreach( XmlNode node in list )
					{
						var attr = node.Attributes[ "Include" ];
						if( attr != null )
						{
							itemGroupNode = node.ParentNode;
							break;
						}
					}
				}

				var nodesChanged = false;

				//remove
				{
					var nodesToRemove = new List<XmlNode>();

					var list = xmldoc.SelectNodes( "//df:ClCompile", mgr );
					foreach( XmlNode node in list )
					{
						var attr = node.Attributes[ "Include" ];
						if( attr != null )
						{
							var name = attr.Value;

							if( toInclude.Contains( name ) )
								toInclude.Remove( name );
							else
								nodesToRemove.Add( node );
						}
					}

					foreach( var node in nodesToRemove.GetReverse() )
						node.ParentNode.RemoveChild( node );

					if( nodesToRemove.Count != 0 )
						nodesChanged = true;
				}

				//add
				foreach( var fileName in toInclude )
				{
					var node = xmldoc.CreateNode( XmlNodeType.Element, "ClCompile", null );
					var includeAttribute = xmldoc.CreateAttribute( "Include" );
					includeAttribute.Value = fileName;
					node.Attributes.Append( includeAttribute );

					//compileAsC
					if( Path.GetExtension( fileName ).ToLower() == ".c" )
					{
						var node2 = xmldoc.CreateNode( XmlNodeType.Element, "CompileAs", null );
						node2.InnerText = "CompileAsC";
						node.AppendChild( node2 );
					}

					itemGroupNode.AppendChild( node );
					nodesChanged = true;
				}

				//save

				if( nodesChanged )
				{
					var oldFile = File.ReadAllText( destFile, Encoding.UTF8 );

					var stream = new MemoryStream();
					xmldoc.Save( stream );
					stream.Seek( 0, SeekOrigin.Begin );
					var reader = new StreamReader( stream );
					string text = reader.ReadToEnd();

					text = text.Replace( " xmlns=\"\"", "" );

					if( oldFile != text )
					{
						File.WriteAllText( destFile, text );
						changed = true;
					}
				}


				//!!!!
				//foreach( var q in toInclude )
				//	Console.WriteLine( q );

				//!!!!
				//Console.WriteLine( "test" );
				//Console.WriteLine( destFile );
				//Console.WriteLine( baseProjectFileName );
				//Console.WriteLine( "end" );

				return true;
			}

			public static bool Process( string destFile, string baseProjectFileName, bool modeWithCopyFiles, out string error, out bool changed )
			{
				if( !Path.IsPathRooted( destFile ) )
					destFile = Path.Combine( Directory.GetCurrentDirectory(), destFile );
				if( !Path.IsPathRooted( baseProjectFileName ) )
					baseProjectFileName = Path.Combine( Directory.GetCurrentDirectory(), baseProjectFileName );

				error = "";
				changed = false;

				if( !File.Exists( destFile ) )
				{
					error = "Target project file not exists. File: " + destFile;
					return false;
				}

				if( !File.Exists( baseProjectFileName ) )
				{
					error = "Base project file not exists. File: " + baseProjectFileName;
					return false;
				}

				var destExtension = Path.GetExtension( destFile ).ToLower();

				if( destExtension == ".csproj" )
				{
					if( modeWithCopyFiles )
					{
						if( !ProcessCsprojWithCopyFiles( destFile, baseProjectFileName, out error, out changed ) )
							return false;
					}
					else
					{
						if( !ProcessCsproj( destFile, baseProjectFileName, out error, out changed ) )
							return false;
					}

					return true;
				}
				else if( destExtension == ".vcxproj" )
				{
					if( !ProcessVcxproj( destFile, baseProjectFileName, out error, out changed ) )
						return false;
					return true;
				}

				error = string.Format( "File type \"{0}\" is not supported.", destExtension );
				return false;
			}

			public static bool Process( bool modeWithCopyFiles )
			{
				if( modeWithCopyFiles )
					Console.WriteLine( "CommandLineTools: PlatformProjectPatchWithCopyFiles." );
				else
					Console.WriteLine( "CommandLineTools: PlatformProjectPatch." );

				string destFile;
				if( modeWithCopyFiles )
				{
					if( !SystemSettings.CommandLineParameters.TryGetValue( "-platformProjectPatchWithCopyFiles", out destFile ) )
						return false;
				}
				else
				{
					if( !SystemSettings.CommandLineParameters.TryGetValue( "-platformProjectPatch", out destFile ) )
						return false;
				}

				if( !SystemSettings.CommandLineParameters.TryGetValue( "-baseProject", out var baseProjectFileName ) )
				{
					Log.Warning( "PlatformProjectPatch: -baseProject is not specified." );
					return false;
				}

				if( !Process( destFile, baseProjectFileName, modeWithCopyFiles, out var error, out var changed ) )
				{
					Console.WriteLine( error );
					Log.Warning( error );
					return false;
				}

				if( changed )
					Console.WriteLine( "Done. The file was changed. Need to rebuild the solution." );
				else
					Console.WriteLine( "Done. No changes." );
				return true;
			}
		}
	}
}