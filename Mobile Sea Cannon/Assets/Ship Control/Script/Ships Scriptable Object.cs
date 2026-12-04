using UnityEngine;

[CreateAssetMenu(fileName = "ShipsScriptableObject", menuName = "Scriptable Objects/ShipsScriptableObject")]
public class ShipsScriptableObject : ScriptableObject
{


    public Ship shipPregab;

    // ship weight tell how much frequent an object may spawn 
    [Range(0, 10)]
    public int ShipSpaenWeight = 1;
    public float healthPoint;
    public float baseSpeed;
    public float minSpeed;
    public float turnSpeed;
    public float sinkSpeed;
    public float sinkRotateSpeed;

}
