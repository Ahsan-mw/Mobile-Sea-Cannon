using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipManager : MonoBehaviour
{
    public Ship currentShip;

    [SerializeField] List<WayPoint> wayPoints = new List<WayPoint>();


    private void Start()
    {
        StartCoroutine(ShipSpawner());
    }

    // shuffel list 

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Space key was pressed");

            ShuffelWayPoint();

        }
        foreach (var wayPoint in wayPoints)
        {
            Debug.Log(wayPoint);
        }

        Debug.Log("asha");
    }

    void ShuffelWayPoint()
    {
        for (int i = 0; i < wayPoints.Count; i++)


        {

            var savePoint = wayPoints[i];
            int randomPoint = Random.Range(0, wayPoints.Count);

            wayPoints[i] = wayPoints[randomPoint];
            wayPoints[randomPoint] = savePoint;

        }
    }


    int currentIndex = 0;
    WayPoint GetRandomWayPoint()
    {
        int index = Random.Range(0, wayPoints.Count);
        return wayPoints[index];
    }


    IEnumerator ShipSpawner()
    {
        ShuffelWayPoint();
       

        while (true)
        {
            WayPoint wayPoint = GetRandomWayPoint();
            
           Ship ShipGameObject =  Instantiate(currentShip, wayPoint.Position, Quaternion.identity,transform);
            ShipGameObject.currentWayPoint = wayPoint;
            yield return new  WaitForSeconds(3);
        }
    }
}
