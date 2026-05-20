// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Referral_GAM202 : ModuleRules
{
	public Referral_GAM202(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "EnhancedInput" });
	}
}
