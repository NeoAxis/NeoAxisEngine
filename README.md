<b>Dream Engine</b> is a versatile game engine designed for creating video games and real-time apps. It is well-suited for developing various 3D and 2D projects, including computer games, simulators, and apps with rich graphics.

Website: <a href="https://www.dreamplatform.io/">www.dreamplatform.io</a>

Formerly NeoAxis Engine.

[![Join the chat at https://discord.gg/NdCej26](https://img.shields.io/discord/639722941411753984?color=%237289DA&label=neoaxis&logo=discord&logoColor=white)](https://discord.gg/NdCej26)

<h2>Key features</h2>
<ul>
<li>Full source code is provided from the start.</li>
<li>A large set of popular game components.</li>
<li>API for integration of third-party services and stores.</li>
</ul>

<h2>Target supported platforms</h2>
<ul>
<li>Windows</li>
<li>macOS</li>
<li>Linux</li>
<li>Android (ARM64, ARM32)</li>
<li>iOS</li>
<li>Web</li>
<li>Universal Windows Platform (Xbox)</li>
<li>(Coming soon) VR, AR</li>
</ul>

<h2>Building</h2>

How to compile for Windows:
<ul>
<li>Install Visual Studio 2026 Community or an equivalent IDE.</li>
<li>Use Dream.Managed.sln with the Release-Windows-x64 configuration to compile the managed assemblies.</li>
<li>The native code is already precompiled.</li>
</ul>

More:
<ul>
<li>For information on building for other platforms, please check https://www.dreamplatform.io/docs/html/Platforms.htm.</li>
<li>To compile project assemblies, you can use Visual Studio Code or another C# IDE. Use Dream.ProjectOnly.AnyIDE.sln.</li>
</ul>

<h2>Programming tips</h2>
<ul>
<li>Set up the Dream.Editor assembly as the startup project to run it with the debugger.</li>
<li>Add new code to the Project assembly by default. The source code of the Project assembly can be changed in the Dream Editor.</li>
<li>Consider using the built-in editor C# scripting to create scene and GUI scripts. https://www.dreamplatform.io/docs/html/Scripting_Overview.htm</li>
<li>Use the English code page for your project if possible.</li>
</ul>

<h2>License</h2>

Dream Engine is distributed under the Dream Engine End User License Agreement. https://www.dreamplatform.io/licensing

<h2>Frequently Asked Questions</h2>
<ul>
<li><b>What is the difference between the version on the GitHub and the installer from www.dreamplatform.io?</b>

It is the same. The GitHub version has slightly more recent updates.

<li><b>Is the stable version on the GitHub?</b>

Yes. If you encounter problems, please report it as soon as possible.</li>

</ul>
