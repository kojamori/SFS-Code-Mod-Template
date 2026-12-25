# SFS Code Mod Template

A .NET Framework 4.8 C# project template for creating code (DLL) mods for the video game Spaceflight Simulator (SFS).

Some features include:

- Mod information customisation, e.g. ID, display name, author, etc.
- Automatic resolution of SFS installation path + references to game DLLs
  - supported for macOS, Linux, and Windows
- Publicising of Assembly-CSharp so you don't need to use reflection
- Automatic mod updating boilerplate via UITools
- Automatic mod dll/pdb copying to SFS mods folder
- Harmony boilerplate
- Git repo initialisation + .gitignore
- Open source license selection
- and more

See [here](#template-options--features) for a full list of features and options of this template, including CLI arguments.

## Requirements

- .NET SDK 6.0 and newer
- .NET Framework 4.8 (pre-installed on Windows 10 and 11 operating systems)
- SFS installed via Steam

## Installation

### .NET 7.0 and newer (most common)

Run the following command to install the template from [NuGet](https://www.nuget.org/packages/kojamori.SFS.Templates.CodeMod):

```dotnetcli
dotnet new install kojamori.SFS.Templates.CodeMod
```

### .NET 6.0 (older syntax)

```dotnetcli
dotnet new --install kojamori.SFS.Templates.CodeMod
```

## Updating

Run the following command to update the template from NuGet:

```dotnetcli
dotnet new update
```

## Usage

### IDE Usage

#### Visual Studio

When using Visual Studio, you can use the 'Create a new project' dialog and search for 'SFS Code Mod Template' to create a new project using the template.
![Screenshot of SFS Code Mod Template in the Visual Studio IDE project template list outlined by a red rectangular outline](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/vs_usage1.png)
![Screenshot of SFS Code Mod Template in the Visual Studio IDE new project initialisation menu where template parameters are shown](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/vs_usage2.png)

#### JetBrains Rider

When using JetBrains Rider, you can use the 'File -> New Solution' dialog and select 'SFS Code Mod Template' on the bottom-left side below 'Custom Templates' to create a new project using the template.

![Screenshot of the File -> New Solution dialog in the Jetbrains Rider IDE outlined by a red rectangular outline](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/rider_usage1.png)
![Screenshot of the JetBrains Rider IDE with Custom Templates - SFS Code Mod Template in the bottom right corner outlined by a red rectangular outline](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/rider_usage2.png)

**You should not enable the "Create a Git Repository" option that JetBrains provides, and instead use the "Initialise Git Repository" option that the template provides to avoid the template-provided `.gitignore` file from being overwritten.**

#### Visual Studio Code

When using Visual Studio Code, you can use the [C# Dev Kit Plugin](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) to create a new project using the template.
![screenshot of the C# Dev Kit plugin on the Visual Studio Code extension marketplace](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/csdevkit.png)

Use the keyboard shortcut `Ctrl + Shift + P` (`Cmd + Shift + P` on macOS) in Visual Studio Code to open the 'Show and Run Commands' menu, where you can search and select the `.NET: New Project` command.
![Screenshot of the Show and Run Commands menu in Visual Studio code with various commands for .NET listed, with "New Project" outlined by a red rectangular outline](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/vsc_usage1.png)
![The SFS Code Mod Template listed in the "Create a New Project" dialog/menu in Visual Studio code outlined by a red rectangular outline](https://raw.githubusercontent.com/kojamori/SFS-Code-Mod-Template/refs/heads/main/assets/vsc_usage2.png)



### Command Line Usage

Syntax:

```cmd
dotnet new sfsmod [options] [template options]
```

Example usage:

```cmd
mkdir BestSFSMod
cd BestSFSMod
dotnet new sfsmod -n BestSFSMod -au kojamori --modDisplayName "Best SFS Mod"
```

## Template Options & Features

| Option                                               | CLI Flag                           | Default                                          | Description                                                                                                                                          |
|------------------------------------------------------|------------------------------------|--------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Project Name**                                     | `-n`, `--name`                     | `""`                                             | Name of the project and mod.                                                                                                                         |
| **Mod Name ID**                                      | `-m`, `--modNameId`                | **Project Name**, `-n`, `--name`                 | Unique identifier for the mod (`Mod.ModNameID`). Should not contain spaces or special characters. Defaults to the project name.                      |
| **Mod Display Name**                                 | `-mo`, `--modDisplayName`          | **Mod Name ID**, `-m`, `--modNameId`             | Display name shown in-game. Defaults to Mod Name ID.                                                                                                 |
| **Author**                                           | `-au`, `--param:author`            | `""`                                             | Author of the mod. Displayed in-game.                                                                                                                |
| **Mod Version**                                      | `-p:m`, `--modVersion`             | `1.0.0`                                          | Version string for the mod. Used in dependency loading and displayed in-game.                                                                        |
| **Mod Description**                                  | `-p:mo`, `--modDescription`        | `""`                                             | Brief description displayed in the in-game mod list.                                                                                                 |
| **Minimum Game Version**                             | `-mi`, `--minimumGameVersion`      | `1.6.00.16`                                      | Minimum required game version (informational only, doesn't enforce compatibility).                                                                   |
| **Automatic Mod DLL Copying**                        | `-p:a`, `--autoCopyMod`            | `false`                                          | Whether to automatically copy the built mod DLL into the SFS mods folder. Overwrites existing files.                                                 |
| **Automatic Mod PDB Copying**                        | `-p:au`, `--autoCopyPdb`           | `false`                                          | Whether to automatically copy the built mod DLL's .pdb (Program Database) into the mod folder for debugging. Overwrites existing files.              |
| **Implicit Mod References**                          | `-i`, `--implicitModReferences`    | `true`                                           | Whether to implicitly reference the DLLs for other SFS code mods.                                                                                    |
| **Publicise SFS**                                    | `-p`, `--publiciseSFS`             | `false`                                          | Whether to publicise (expose private and internal types and members) Assembly-CSharp via https://github.com/BepInEx/BepInEx.AssemblyPublicizer.      |
| **Publicise Mods**                                   | `-pu`, `--publiciseMods`           | `false`                                          | Whether to publicise (expose private and internal types and members) all mod DLLs via https://github.com/BepInEx/BepInEx.AssemblyPublicizer.         |
| **Copyright Holder**                                 | `-c`, `--copyrightHolder`          | **Author**, `-au`, `--param:author`              | Copyright holder for the mod to be used in license files where applicable.                                                                           |
| **License Type**                                     | `-li`, `--licenseType`             | `MIT`                                            | The open source license type for the mod. Options: `MIT`, `LGPL (v3)`, `GPL (v3)`, `AGPL (v3)`, `apache2.0`, `mozilla2.0`, `unlicense`, `none`.      |
| **Include Copyright Headers**                        | `-in`, `--includeCopyrightHeaders` | `false`                                          | Whether to include copyright headers in template source files customised to your selected license.                                                   |
| **Include Harmony Boilerplate**                      | `-ha`, `--harmony`                 | `true`                                           | Whether to include Harmony patching boilerplate with `PatchAll()` in `Early_Load()`. See https://github.com/pardeike/harmony for info about Harmony. |
| **Include Automatic DLL & PDB Updating Boilerplate** | `-up`, `--updateBoilerplate`       | `true`                                           | Whether to include UITools auto-update boilerplate by implementing IUpdatableMod. See https://github.com/VerdiX094/UITools for details.              |
| **File-scoped Namespace**                            | `-f`, `--fileScopedNamespace`      | `false`                                          | Whether to use C# 10+ file-scoped namespace syntax (`namespace X;`) instead of block syntax.                                                         |
| **Entrypoint Class Name**                            | `-e`, `--entrypointClassName`      | `Entrypoint`                                     | The name of the mod's entrypoint class.                                                                                                              |
| **Assembly Name**                                    | `-as`, `--assemblyName`            | `""`                                             | The assembly name for the generated project. If not specified, .NET defaults this to the project name.                                               |
| **Root Namespace**                                   | `-r`, `--rootNamespace`            | **Mod Name ID**, `-m`, `--modNameId`             | The root namespace of the assembly. Defaults to Mod Name ID.                                                                                         |
| **README Description**                               | `-re`, `--readMeDescription`       | **Mod Description**, `-p:mo`, `--modDescription` | The description used in the generated README.                                                                                                        |
| **Include README Social Media Section**              | `-s`, `--socials`                  | `true`                                           | Whether to include a social media section in the README.                                                                                             |
| **Discord Invite Link**                              | `-di`, `--discordLink`             | `""`                                             | The discord invite link to be displayed in the socials section of the README.                                                                        |
| **Credit SFS Modding Guide in README**               | `-cr`, `--creditSmg`               | `false`                                          | Whether to include link to SFS Modding Guide (https://kojamori.github.io/SFS-Modding-Guide/) in the README.                                          |
| **Initialise Git Repository**                        | `-g`, `--git`                      | `false`                                          | Whether to initialise a local Git repository in the generated project folder.                                                                        |                                                                                                  

## Support and Contact

If you encounter any issues or have suggestions for improvement, please feel free to reach out through any of the following channels:

- **GitHub Issues**: Report bugs or request features on the [GitHub repository](https://github.com/kojamori/SFS-Code-Mod-Template/issues).
  - Tag your issue with the appropriate label (e.g., bug, enhancement, question) to help categorise and address it effectively.
- **Discord or SFS Forums**: You can reach out on [social media](#social-media), preferably through the [discord server](#discord).

### Social Media

#### Forums Post

https://sfsforum.com/index.php?threads/code-mod-net-project-template.20090/

#### SFS Modding Guide

https://kojamori.github.io/SFS-Modding-Guide/

#### Discord

https://discord.gg/QHEmcehAe9

## License

See [LICENSE](LICENSE).

## Contributing

See [CONTRIBUTING](CONTRIBUTING.md).

## Authorship & Credits
* <img src="https://avatars.githubusercontent.com/u/139617633" width="100" align="absmiddle" alt="kojamori's avatar"></img>  **kojamori** - Lead developer and maintainer of the project.
  * [GitHub Profile](https://github.com/kojamori) | [YouTube Channel](https://www.youtube.com/@kojamori) | [Forums Profile](https://sfsforum.com/index.php?members/kojamori.26138/)

### AI Usage Disclaimer
Generative AI was used to assist with code review and drafting documentation.

All code and documentation were reviewed and verified by the maintainer.
