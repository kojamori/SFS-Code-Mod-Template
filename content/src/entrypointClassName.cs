#if (false)
// SPDX-License-Identifier: MIT
// Copyright © 2026 kojamori.
#endif
#if (includeCopyrightHeaders)
// GENERATED_COPYRIGHT_HEADER

#endif
using System;
using System.Collections.Generic;
using ModLoader;
#if (harmony)
using HarmonyLib;
#endif
#if (updateBoilerplate)
using UITools;
using System.Reflection;
using System.IO;
#endif

namespace generatedRootNamespace/*:NamespaceEnd*/
/*:NamespaceOpen*//*~*/public class entrypointClassName : Mod/*:IUpdatableMod*/
/*~*/{
/*~*/    public static entrypointClassName Instance { get; private set; }
/*~*/    public entrypointClassName()
/*~*/    {
/*~*/        Instance = this;
/*~*/    }
    
/*~*/    public override string ModNameID => "generatedModNameId";
/*~*/    public override string DisplayName => "generatedModDisplayName";
/*~*/    public override string Author => "author";
/*~*/    public override string MinimumGameVersionNecessary => "minimumGameVersion";
/*~*/    public override string ModVersion => "modVersion";
/*~*/    public override string Description => "modDescription";
/*~*/    public override string IconLink => null;
/*~*/    // e.g. https://raw.githubusercontent.com/<OWNER>/<REPO>/refs/heads/main/<PATH>
/*~*/    public override Action LoadKeybindings => null;

/*~*/    public override Dictionary<string, string> Dependencies => new()
/*~*/    {
#if (updateBoilerplate)
/*~*/        { "UITools", "1.2" }
#endif
/*~*/    };

#if (updateBoilerplate)
/*~*/    // Automatic updating using UITools' (VerdiX's fork) IUpdatableMod interface.
/*~*/    // Details at https://github.com/VerdiX094/UITools.
/*~*/    public Dictionary<string, IFile> UpdatableFiles => new()
/*~*/    {
/*~*/        {
/*~*/            // THIS LINK IS A PLACEHOLDER for the DLL! REPLACE IT WITH YOUR OWN!
/*~*/            "https://github.com/<OWNER>/<REPO>/releases/latest/download/<ASSET_FILENAME>.dll",
/*~*/            new DefaultFile(Path.Combine(ModFolder, $"{Assembly.GetExecutingAssembly().GetName().Name}.dll"))
/*~*/        },
/*~*/        {
/*~*/            // THIS LINK IS A PLACEHOLDER for the PDB! REPLACE IT WITH YOUR OWN!
/*~*/            "https://github.com/<OWNER>/<REPO>/releases/latest/download/<ASSET_FILENAME>.pdb",
/*~*/            new DefaultFile(Path.Combine(ModFolder, $"{Assembly.GetExecutingAssembly().GetName().Name}.pdb"))
/*~*/        }
/*~*/    };
#endif
    
/*~*/    public override void Early_Load()
/*~*/    { 
#if (harmony)
/*~*/        new Harmony(ModNameID).PatchAll();
#endif
/*~*/    }

/*~*/    public override void Load()
/*~*/    {
        
/*~*/    }
/*~*/}
/*:NamespaceClose*/