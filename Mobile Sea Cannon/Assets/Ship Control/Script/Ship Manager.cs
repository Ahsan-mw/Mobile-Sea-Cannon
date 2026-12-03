using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipManager : MonoBehaviour
{
    public Ship currentShip;

    [SerializeField] List<WayPoint> wayPoints = new List<WayPoint>();
    [SerializeField] List<Ship> shipList = new List<Ship>();

    [SerializeField] int MaxShipCount = 3;
    private void Start()
    {
        StartCoroutine(ShipSpawner());
    }

    // shuffel list 

    private void Update()
    {
        ProcessDestroyShip();   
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

    void ProcessDestroyShip()
    {
        for(int i = shipList.Count - 1; i >= 0; i--)
        {
           Ship ship = shipList[i];


            if (ship.isAtlastWayPoint())
            {
                shipList.RemoveAt(i);
                Destroy(ship.gameObject);
            }

            else if (!ship.isAlive)
            {
                shipList.RemoveAt(i);
                Destroy(ship.gameObject);

            }
        }
    }


    WayPoint ChecANDGetkAvaliableWayPoint()
    {
        List<WayPoint>  avaliableWayPoint = new List<WayPoint>();


        foreach(var wayPoint in wayPoints)
        {
            bool isOccupy = false;
           foreach(var ship in shipList)
            {

                if(wayPoint!=null && ship.assignWaypoint == wayPoint)
                {
                    isOccupy = true;
                    break;


                }
            }



            if (!isOccupy)
            {
                avaliableWayPoint.Add(wayPoint);
            }


        }


        if(avaliableWayPoint.Count == 0)
        {
            return null;

        }


        var randomIndex = Random.Range(0, avaliableWayPoint.Count);

        return avaliableWayPoint[randomIndex];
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
            if (wayPoints != null)
            {

                if (shipList.Count <MaxShipCount)
                {
                    WayPoint wayPoint = ChecANDGetkAvaliableWayPoint();

                    Ship ShipGameObject = Instantiate(currentShip, wayPoint.Position, Quaternion.identity, transform);
                    ShipGameObject.currentWayPoint = wayPoint;
                    ShipGameObject.assignWaypoint = wayPoint;
                    shipList.Add(ShipGameObject);
                }
            }
            yield return new  WaitForSeconds(3);
        }
    }
}
