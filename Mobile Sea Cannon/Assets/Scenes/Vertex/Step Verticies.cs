using System;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteAlways]
public class StepVerticies : MonoBehaviour
{
    [SerializeField] int cellWidth;
    [SerializeField] int howManyCell;
    [SerializeField] GameObject circle;
    void Start()
    {
        for (int x = 0; x < howManyCell; x++)
        {

            for (int z = 0; z < howManyCell; z++)
            {
                Vector3 point00 = new Vector3(cellWidth * x, 0, z * cellWidth);


                Instantiate(circle, point00, Quaternion.identity,transform);
                Vector3 point10 = new Vector3((x + 1) * cellWidth, 0,z* cellWidth);
                Instantiate(circle, point10, Quaternion.identity,transform);

                Vector3 point01 = new Vector3(x*cellWidth, 0, (1 + z) * cellWidth);
                Instantiate(circle, point01, Quaternion.identity, transform);

                Vector3 point11 = new Vector3((x + 1) * cellWidth, 0, (z + 1) * cellWidth);
                Instantiate(circle, point11, Quaternion.identity, transform);

                


            }
        }

    }

    // Update is called once per frame
    void Update()
    {
       
        
    }
}
