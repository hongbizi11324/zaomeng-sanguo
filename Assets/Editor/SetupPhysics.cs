using UnityEngine;
using UnityEditor;
using System.Reflection;

public class SetupPhysics
{
    [MenuItem("Tools/Setup Physics2D Layers")]
    public static void Setup()
    {
        // Layer indices: 8=Ground, 9=Player, 10=Enemy, 11=Hitbox, 12=Hurtbox
        // Get the Physics2DSettings
        var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset");
        if (settings == null || settings.Length == 0)
        {
            Debug.LogError("Could not find DynamicsManager.asset");
            return;
        }

        var serializedObject = new SerializedObject(settings[0]);
        var layerCollisionMatrix = serializedObject.FindProperty("m_LayerCollisionMatrix");

        // Define which layers should collide
        // Ground(8) collides with Player(9), Enemy(10)
        // Player(9) collides with Ground(8), Enemy(10)
        // Enemy(10) collides with Ground(8), Player(9)
        // Hitbox(11) collides with Hurtbox(12) only
        // Hurtbox(12) collides with Hitbox(11) only

        int ground = 8, player = 9, enemy = 10, hitbox = 11, hurtbox = 12;

        // Reset all to false first (optional, but cleaner)
        // Actually, let's just set the specific ones we need

        // Ground collides with: Player, Enemy
        SetCollision(layerCollisionMatrix, ground, player, true);
        SetCollision(layerCollisionMatrix, ground, enemy, true);
        SetCollision(layerCollisionMatrix, ground, ground, true);

        // Player collides with: Ground, Enemy (physics), but NOT Hitbox/Hurtbox
        SetCollision(layerCollisionMatrix, player, enemy, true);
        SetCollision(layerCollisionMatrix, player, hitbox, false);
        SetCollision(layerCollisionMatrix, player, hurtbox, false);

        // Enemy collides with: Ground, Player, but NOT Hitbox/Hurtbox
        SetCollision(layerCollisionMatrix, enemy, hitbox, false);
        SetCollision(layerCollisionMatrix, enemy, hurtbox, false);

        // Hitbox collides with: Hurtbox ONLY (trigger detection)
        SetCollision(layerCollisionMatrix, hitbox, hurtbox, true);
        SetCollision(layerCollisionMatrix, hitbox, hitbox, false);
        SetCollision(layerCollisionMatrix, hitbox, ground, false);
        SetCollision(layerCollisionMatrix, hitbox, player, false);
        SetCollision(layerCollisionMatrix, hitbox, enemy, false);

        // Hurtbox collides with: Hitbox ONLY
        SetCollision(layerCollisionMatrix, hurtbox, hurtbox, false);
        SetCollision(layerCollisionMatrix, hurtbox, ground, false);
        SetCollision(layerCollisionMatrix, hurtbox, player, false);
        SetCollision(layerCollisionMatrix, hurtbox, enemy, false);

        serializedObject.ApplyModifiedProperties();
        Debug.Log("[SetupPhysics] Physics2D layer collision matrix configured.");
    }

    static void SetCollision(SerializedProperty matrix, int layer1, int layer2, bool enabled)
    {
        // The layer collision matrix is a 32x32 boolean array
        // Access pattern: matrix.GetArrayElementAtIndex(layer1 * 32 + layer2)
        int index1 = layer1 * 32 + layer2;
        int index2 = layer2 * 32 + layer1;
        if (index1 < matrix.arraySize)
            matrix.GetArrayElementAtIndex(index1).boolValue = enabled;
        if (index2 < matrix.arraySize)
            matrix.GetArrayElementAtIndex(index2).boolValue = enabled;
    }
}
