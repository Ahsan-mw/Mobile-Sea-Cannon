
using System;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class ShipPart 
{
    [SerializeField] GameObject[] objects;

    [Header("0 mean health become zero 1 mean on 100% health")]
    [SerializeField] Vector2 visibleRange = new Vector2(0f, 1f);

   public void Update(float healthRatio)
    {
        foreach (var obj in objects)
        {
            bool isVisible = healthRatio >=visibleRange.x && healthRatio <=visibleRange.y;
            obj.SetActive(isVisible);
        }
    }
}
