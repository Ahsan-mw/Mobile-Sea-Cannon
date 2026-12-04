using System;
using System.Collections;
using System.Text.Json.Serialization;
using UnityEngine;

public class Ship : MonoBehaviour
{

    [Header("Ship Setting")]
    [SerializeField] ShipsScriptableObject shipsscriptObject;

    [SerializeField] ShipPart shipPart;
    [SerializeField] Health health;


    float baseSpeed  => shipsscriptObject.baseSpeed;
 
    private float Speed 
    {
        get { return Mathf.Lerp(shipsscriptObject.minSpeed, baseSpeed, health.Ratio); }
    
    
    }
     float turnSpeed=>shipsscriptObject.turnSpeed;
     float sinkSpeed=>shipsscriptObject.sinkSpeed ;
    float sinkRotateSpeed =>shipsscriptObject.sinkRotateSpeed;

    public  bool isAlive =>health.alive;


   [SerializeField] public WayPoint currentWayPoint;
    [SerializeField] public WayPoint assignWaypoint ;


    private void Awake()
    {
        health.SetHealthPoint(shipsscriptObject.healthPoint);
    }

    void Start()
    {
        health.Death.AddListener(onDeath);
        
    }


    void onDeath()
    {

        StartCoroutine(DestructionSequence());
        StartCoroutine(SinkingSequence());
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
        if (currentWayPoint != null)
        {
            Gizmos.color = Color.white;

            Gizmos.DrawLine(transform.position, currentWayPoint.Position);
        }
    }
    // Update is called once per frame

    IEnumerator DestructionSequence()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }

    IEnumerator SinkingSequence()
    {
        yield return null;
        while (true)
        {

            transform.position += Vector3.down * sinkSpeed * Time.deltaTime;
           

                transform.Rotate(sinkRotateSpeed, 0f, 0f,Space.Self);
            
           yield return null;

        }
    }


   
    void Update()
    {

        shipPart.Update(health.Ratio);
        Debug.Log(health.health);
        Debug.Log(health.Ratio);
       











        if (currentWayPoint == null || !isAlive)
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
