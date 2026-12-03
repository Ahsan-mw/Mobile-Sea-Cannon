using UnityEngine;
using UnityEngine.UIElements;

public class WayPoint : MonoBehaviour
{


    [Header("Waypoint Setting")]
    public float gizmoRadius = 1f;
    public float forwargizmoRadius = 0.5f;
    [Space(20)]
    [Header("Waypoint Connection")]
    public WayPoint NextWaypoint; 


    public Vector3 Position
    { get
        {
            Vector3 pos = transform.position;
            pos.y = 0;
            return pos;


         }
    }

    private void Start()
    {
        //GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        //sphere.transform.localScale = new Vector3(1f, 1f, 1f);

        //sphere.GetComponent<Renderer>().material.color = Color.blue;

        //sphere.transform.position = transform.position +transform.forward *gizmoRadius;
    }

    // Gizmo Visual 

    private void OnDrawGizmos()
    {
     
        // show sphere position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Position, gizmoRadius);


        // this gizmo will show forwars of sphere 
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(Position + transform.forward * gizmoRadius, forwargizmoRadius);

        // for draw line between waypoint
        if(NextWaypoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(Position, NextWaypoint.Position);

        }
       





        
        

    }


}
