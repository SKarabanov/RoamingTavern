// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Exorcist : ModuleRules
{
	public Exorcist(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[]
		{
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"GameplayAbilities",
			"GameplayTags",
			"GameplayTasks"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[]
		{
			"Exorcist",
			"Exorcist/Variant_Platforming",
			"Exorcist/Variant_Platforming/Animation",
			"Exorcist/Variant_Combat",
			"Exorcist/Variant_Combat/AI",
			"Exorcist/Variant_Combat/Animation",
			"Exorcist/Variant_Combat/Gameplay",
			"Exorcist/Variant_Combat/Interfaces",
			"Exorcist/Variant_Combat/UI",
			"Exorcist/Variant_SideScrolling",
			"Exorcist/Variant_SideScrolling/AI",
			"Exorcist/Variant_SideScrolling/Gameplay",
			"Exorcist/Variant_SideScrolling/Interfaces",
			"Exorcist/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}