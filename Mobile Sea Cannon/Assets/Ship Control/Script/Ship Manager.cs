
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<WayPoint> wayPoints = new List<WayPoint>();
    [SerializeField] private List<Ship> shipList = new List<Ship>();
    [SerializeField] private ShipsScriptableObject[] ShipsScriptableList;

    [Header("Settings")]
    [SerializeField] private int MaxShipCount = 3;
    [SerializeField] private float spawnInterval = 3f;

    [SerializeField] List<ShipsScriptableObject> randomShipsScript =
        new List<ShipsScriptableObject>();

    private void Start()
    {
        CreateRandomPresetList();

        StartCoroutine(ShipSpawner());
    }

    private void Update()
    {
        ProcessDestroyShip();

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Space key was pressed");

            ShuffelWayPoint();
        }
    }

    void CreateRandomPresetList()
    {
        randomShipsScript.Clear();

        foreach (var shipScript in ShipsScriptableList)
        {
            if (shipScript == null)
                continue;

            for (int i = 0; i < shipScript.ShipSpaenWeight; i++)
            {
                randomShipsScript.Add(shipScript);
            }
        }

        ShuffelRandomPresetList(randomShipsScript);
    }

    void ShuffelRandomPresetList(List<ShipsScriptableObject> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            var temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    ShipsScriptableObject GetRandomShipPreset()
    {
        if (randomShipsScript.Count == 0)
            return null;

        int index = Random.Range(0, randomShipsScript.Count);

        return randomShipsScript[index];
    }

   
    void ProcessDestroyShip()
    {
        for (int i = shipList.Count - 1; i >= 0; i--)
        {
            Ship ship = shipList[i];

            if (ship == null)
            {
                shipList.RemoveAt(i);
            }
            else if (ship.isAtlastWayPoint())
            {
                shipList.RemoveAt(i);

                Destroy(ship.gameObject);
            }
        }
    }


    WayPoint ChecANDGetkAvaliableWayPoint()
    {
        List<WayPoint> availableWayPoints = new List<WayPoint>();

        foreach (var wayPoint in wayPoints)
        {
            if (wayPoint == null)
                continue;

            bool isOccupy = false;

            foreach (var ship in shipList)
            {
                if (ship != null && ship.assignWaypoint == wayPoint)
                {
                    isOccupy = true;
                    break;
                }
            }

            if (!isOccupy)
            {
                availableWayPoints.Add(wayPoint);
            }
        }

        if (availableWayPoints.Count == 0)
            return null;

        int randomIndex = Random.Range(0, availableWayPoints.Count);

        return availableWayPoints[randomIndex];
    }

    void ShuffelWayPoint()
    {
        for (int i = wayPoints.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            var temp = wayPoints[i];
            wayPoints[i] = wayPoints[randomIndex];
            wayPoints[randomIndex] = temp;
        }
    }

    void SpawnLargeShip(Ship ship, WayPoint wayPoint)
    {
        if (ship == null || wayPoint == null)
            return;

        Ship shipGameObject = Instantiate(
            ship,
            wayPoint.Position,
            Quaternion.identity,
            transform
        );

        shipGameObject.currentWayPoint = wayPoint;
        shipGameObject.assignWaypoint = wayPoint;

        shipList.Add(shipGameObject);
    }

    IEnumerator ShipSpawner()
    {
        ShuffelWayPoint();

        while (true)
        {
            if (shipList.Count < MaxShipCount)
            {
                WayPoint wayPoint = ChecANDGetkAvaliableWayPoint();

                ShipsScriptableObject shipPreset = GetRandomShipPreset();

                if (wayPoint != null &&
                    shipPreset != null &&
                    shipPreset.shipPregab != null)
                {
                    SpawnLargeShip(shipPreset.shipPregab, wayPoint);
                }
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
