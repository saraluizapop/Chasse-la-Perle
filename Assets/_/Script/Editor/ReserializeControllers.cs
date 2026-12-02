using UnityEditor;

public static class ReserializeControllers
{
    [MenuItem("Tools/Réécrire les Animator Controllers AllStar")]
    static void Run()
    {
        AssetDatabase.ForceReserializeAssets(new[] {
            "Assets/AllStarCharacterLibrary/Models/RootAnimsMale/MaleEnemy.controller",
            "Assets/AllStarCharacterLibrary/Models/RootAnimsFemale/FemalePlayer.controller",
            "Assets/AllStarCharacterLibrary/Models/RootAnimsMale/enemy.controller"
        });
    }
}