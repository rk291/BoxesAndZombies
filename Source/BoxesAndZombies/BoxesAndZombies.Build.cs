// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class BoxesAndZombies : ModuleRules
{
	public BoxesAndZombies(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"BoxesAndZombies",
			"BoxesAndZombies/Variant_Horror",
			"BoxesAndZombies/Variant_Horror/UI",
			"BoxesAndZombies/Variant_Shooter",
			"BoxesAndZombies/Variant_Shooter/AI",
			"BoxesAndZombies/Variant_Shooter/UI",
			"BoxesAndZombies/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
