using Raylib_cs;
using System.Diagnostics.CodeAnalysis;

namespace Engine;

public static class Assets
{
    public static Font tomorrowFont = Raylib.LoadFontEx(GetAssetFilePath("Assets/Tomorrow-Bold.ttf"), 1024, null, 0);

    [RequiresUnreferencedCode("Scans an assembly dynamically for DefaultBehaviour subclasses")]
    public static void LoadAssets()
    {
        Raylib.GenTextureMipmaps(ref tomorrowFont.Texture);
        Raylib.SetTextureFilter(tomorrowFont.Texture, TextureFilter.Bilinear);

        Type[] types = typeof(DefaultBehaviour).Assembly.GetTypes();

        foreach (Type type in types)
        {
            if (!IsGameObjectToLoad(type))
            {
                continue;
            }
            Activator.CreateInstance(type);
        }
    }

    public static void UnloadAssets()
    {
        Raylib.UnloadFont(tomorrowFont);
    }

    /// <summary>
    /// Returns the full asset file path of a asset in the project
    /// <para>e.g. Assets/Image1.png -> C:Users/./././Project/Assets/Image1.png</para>
    /// </summary>
    private static string GetAssetFilePath(string ExplorerFilePath)
    {
        return Path.Combine(Environment.CurrentDirectory, ExplorerFilePath);
    }

    private static bool IsGameObjectToLoad([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type type)
    {
        bool hasParameterlessConstructor = type.GetConstructor(Type.EmptyTypes) is not null;

        return type.IsClass
            && !type.IsAbstract
            && !type.IsGenericTypeDefinition
            && type.IsSubclassOf(typeof(DefaultBehaviour))
            && hasParameterlessConstructor;
    }
}