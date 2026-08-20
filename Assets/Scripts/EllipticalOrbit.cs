using System.Linq;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class EllipticalOrbit : MonoBehaviour
{   
    // The sun is kinda important.
    public GameObject Sun;

    // These are the parameters for the orbit in AU
    public float semiMajorAxis = 1.0f; // Semi-major axis of the ellipse
    public float eccentricity = 0.5f; // Eccentricity of the
    [Range(3, 100)]
    public int numNodes;  // This is the resolution. It will tend to infinity
    public class OrbitNode
    {
        public int index; // This is required so that we can always find the next OrbitNode
        public Vector3 position;
        public float sunDistance;
        public float speed;

    }
    public OrbitNode[] OrbitNodes; // This will store information about each point in the orbit so that it doesn't have to be calculated every frame


    void InitializeOrbit()
    {
        //* Position the centre of the orbit in the appropriate position, letting the sun be at a focal point
        gameObject.transform.position = Sun.transform.position + new Vector3(semiMajorAxis*eccentricity, 0, 0); //We are shifting along the x axis. Again, needs changed for the general orbit

        float semiMinorAxis = semiMajorAxis * Mathf.Sqrt(1 - eccentricity * eccentricity);
        
        //! Here we set x to be major and y to be minor. This needs changing in the general case where orbits may be at some angle to one another
        float xAxis = semiMajorAxis;
        float zAxis = semiMinorAxis;




        // Generate a list of numNodes orbitNodes.
        OrbitNodes = new OrbitNode[numNodes + 1]; // We want an extra node which is the first one

        // Calculate nodes, seperated by a fixed angle
        for (int i=0; i < numNodes; i++)
        {
            // Calculate angle
            float alpha = ((float)i / (float)numNodes) * 2 * Mathf.PI;

            // Calculate x and y positions relative to our current position
            float x = transform.position.x + Mathf.Cos(alpha) * xAxis;
            float z = transform.position.z + Mathf.Sin(alpha) * zAxis;
            Vector3 position = new Vector3(x, 0, z);

            // Figure out distance from the sun
            float sunDistance = Vector3.Distance(position, Sun.transform.position);


            // Calculate speed using the vis-viva equation
            float orbitalSpeed = Mathf.Sqrt(4*Mathf.PI * Mathf.PI * ((2 / sunDistance) - (1 / semiMajorAxis ))); 

            // Make new instance of OrbitNode
            OrbitNodes[i] = new OrbitNode
            {
                index = i,
                position = position,
                sunDistance = sunDistance,
                speed = orbitalSpeed,

            };
        }
        // Now set the first and last node to be the same so that the ellipse can get rendered
        OrbitNodes[numNodes] = OrbitNodes[0];



        // Render points
        // Find the line renderer
        LineRenderer lr = GetComponent<LineRenderer>();
        lr.positionCount = numNodes+1;
        Vector3[] positions = OrbitNodes.Select(node => node.position).ToArray();
        lr.SetPositions(positions);
        
    }





    void OnValidate()
    {
        if (Sun == null)
            return;
        InitializeOrbit();
    }

    void Start()
    {
        InitializeOrbit();
    }


}  
