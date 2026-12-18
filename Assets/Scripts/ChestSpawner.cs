using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    public GameObject prefab;
    public ItemDefinition cabbage, repair;
    [Range(2, 16)] public int count = 7;
    [Range(1, 15)] public int repairCount = 2;
    [Range(8, 18)] public float radius = 10;

    public bool Spawn(int goal, Bounds field, Vector3 start)
    {
        if (!prefab || !prefab.TryGetComponent(out Chest template) ||
            !cabbage || !repair || cabbage.kind != ItemKind.Cabbage ||
            repair.kind != ItemKind.Repair || cabbage.value < 1 || repair.value < 1)
            return false;

        int required = 1 + (goal - 1) / cabbage.value;
        int total = Mathf.Max(count, required + 1);
        int kits = Mathf.Clamp(repairCount, 1, total - required);
        var points = new List<Vector3>(16);
        Vector3 center = transform.position;
        float y = field.max.y + prefab.transform.localScale.y / 2;
        for (int x = -2; x <= 2; x++)
        for (int z = -2; z <= 2; z++)
        {
            if (Mathf.Abs(x) < 2 && Mathf.Abs(z) < 2) continue;
            var p = new Vector3(center.x + x * radius / 2, y, center.z + z * radius / 2);
            if (Mathf.Abs(p.x - field.center.x) > field.extents.x - 2 ||
                Mathf.Abs(p.z - field.center.z) > field.extents.z - 2 ||
                (start - p).sqrMagnitude < 16) continue;
            points.Add(p);
        }
        if (points.Count < total) return false;
        for (int i = 0; i < total; i++)
        {
            int index = Random.Range(0, points.Count);
            Chest chest = Instantiate(template, points[index], Quaternion.identity);
            chest.Fill(i < kits ? repair : cabbage);
            points.RemoveAt(index);
        }
        return true;
    }
}
