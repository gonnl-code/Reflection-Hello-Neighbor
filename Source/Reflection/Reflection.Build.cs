using UnrealBuildTool;

public class Reflection : ModuleRules
{
	public Reflection(TargetInfo Target)
	{
		PrivatePCHHeaderFile = "Private/ReflectionPCH.h";

		// Disable cloud server and UE5-only modules via Reflection's built-in preprocessor flags
		Definitions.Add("REFLECTION_CLOUD_SERVER=0");
		Definitions.Add("REFLECTION_CONTROL_RIG=0");
		Definitions.Add("REFLECTION_RIGVM=0");
		Definitions.Add("REFLECTION_RIG_LOGIC=0");
		Definitions.Add("REFLECTION_DNA_USER_DATA=0");
		Definitions.Add("REFLECTION_RIG_LOGIC_UE_SPACE_READER=0");
		Definitions.Add("REFLECTION_CURVE_EXPRESSION=0");

		PublicDependencyModuleNames.AddRange(
			new string[]
			{
				"Core",
				"CoreUObject",
				"Engine",
				"InputCore",
				"Json",
				"JsonUtilities",
				"UMG",
				"RenderCore",
				"UnrealEd",
				"MainFrame",
				"AIModule",
				"GameplayTags",
				"AnimGraph",
				"UMGEditor",
				"MovieScene",
				"MovieSceneTracks"
			}
		);

		PrivateDependencyModuleNames.AddRange(
			new string[]
			{
				"Projects",
				"Slate",
				"SlateCore",
				"MaterialEditor",
				"PropertyEditor",
				"Landscape",
				"AssetTools",
				"AssetRegistry",
				"EditorStyle",
				"ContentBrowser",
				"Settings",
				"RHI",
				"AnimGraphRuntime",
				"GraphEditor",
				"BlueprintGraph",
				"Kismet",
				"KismetCompiler",
				"Foliage",
				"LevelEditor",
				"DesktopPlatform"
			}
		);
	}
}
