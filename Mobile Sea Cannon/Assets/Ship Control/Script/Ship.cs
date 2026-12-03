using System;
using System.Text.Json.Serialization;
using UnityEngine;

public class Ship : MonoBehaviour
{

    [Header("Ship Setting")]

    [SerializeField] float Speed;
    [SerializeField] float turnSpeed;

    [SerializeField] public  bool isAlive = true;


   [SerializeField] public WayPoint currentWayPoint;
    [SerializeField] public WayPoint assignWaypoint ;



    void Start()
    {
        
    }

    bool isAtWayPoint(WayPoint wayPoint)
    {
        Vector3 direction = wayPoint.Position - transform.position;
        return direction.sqrMagnitude < wayPoint.gizmoRadius *wayPoint.gizmoRadius;
    }


    public bool isAtlastWayPoint()
    {
        return currentWayPoint.NextWaypoint == null &&
               isAtWayPoint(currentWayPoint);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        Gizmos.DrawLine(transform.position, currentWayPoint.Position);
    }
    // Update is called once per frame
    void Update()
    {

        if (currentWayPoint == null)
            return;

        if (isAtlastWayPoint())
            return;

        if (isAtWayPoint(currentWayPoint))
        {
            currentWayPoint = currentWayPoint.NextWaypoint;
            return;
        }

        Vector3 direction = currentWayPoint.Position - transform.position;
        direction.y = 0f; 
        direction.Normalize();


        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed*Time.deltaTime);

        transform.position += transform.forward * Speed * Time.deltaTime;



        






    }
}
