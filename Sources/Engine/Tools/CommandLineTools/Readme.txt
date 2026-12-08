Use publish to make builds. Output folders:
	Project\Binaries\Dream.Internal\Platforms\Windows\CommandLineTools
	Project\Binaries\Dream.Internal\Platforms\macOS\CommandLineTools

Debug command line parameters:
	-compile "..\..\..\..\..\..\..\..\Sources\Engine\Dream.Core.Native\DreamCoreNative.Web.compile"
	-compileRemote "..\..\..\..\..\..\..\..\Sources\Engine\Dream.Core.Native\DreamCoreNative.macOS.compile" -server 192.168.1.235 -password 12345
	-compileRemote "..\..\..\..\..\..\..\..\Sources\Engine\Dream.Core.Native\DreamCoreNative.iOS.compile" -server 192.168.1.235 -password 12345
	-compileRemote "..\..\..\..\..\..\..\..\Sources\Engine\Dream.Core.Native\DreamCoreNative.iOS.Simulator.compile" -server 192.168.1.235 -password 12345
	-synchronizeFiles "..\..\..\..\..\..\..\..\Project" -targetRemoteDirectory macOS -server 192.168.1.235 -password 12345
