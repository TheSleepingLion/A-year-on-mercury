using JetBrains.Annotations;
using UnityEngine;

public class MercuryOrbitInterpolator : MonoBehaviour
{

    public EllipticalOrbit MercuryOrbit; // This is a reference to the script that manages the orbit itself

    private EllipticalOrbit.OrbitNode currentNode;
    private EllipticalOrbit.OrbitNode targetNode;

    private float interpolationPercentage = 0f;

    private EllipticalOrbit.OrbitNode[] orbitNodes;

    public float simluationSpeed = 1f;

    public float siderealRrotationPeriod = 1f; // This should be in Earth days

    [SerializeField]
    private float simulatedDays = 0f;

    void InitializeTargetNodes()
    {
        orbitNodes = MercuryOrbit.OrbitNodes; // get the orbit nodes from the orbit script in the orbit gameobject
        currentNode = orbitNodes[0]; // start off at one point
        targetNode = orbitNodes[1]; 
        transform.position = currentNode.position;
    }

    //
    // void OnValidate()
    // {
    //     InitializeTargetNodes();        
    // }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeTargetNodes();
        SetTrailTime();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        RotatePlanet();
        simulatedDays += Time.deltaTime * simluationSpeed / 3600 / 24;
    }


    // The trail time needs to be right so that at any speed, exactly a third? of the trail is visible
    void SetTrailTime()
    {
        // Get the orbital period from the semi major axis using kepler's 3rd law in natural units
        float orbitalPeriod = Mathf.Sqrt(Mathf.Pow(MercuryOrbit.semiMajorAxis, 3));  // this is in years
        // we want the number of seconds in a chunk of the orbit given by orbit_percentage
        float orbitTrailPercentage = 0.333f; //the amount of the orbit we want covered by planetary trails

        //convert orbital period to seconds
        orbitalPeriod = orbitalPeriod * 365.25f * 24 * 3600;
        
        TrailRenderer tr = GetComponent<TrailRenderer>();
        tr.time = orbitalPeriod * orbitTrailPercentage / simluationSpeed; 

    }



    // This method handles the interpolation between orbit nodes
    void Move()
    {   
        // Every frame, we want to move between current node and target node
        

        // We need to figure out how much to increment interpolationPercentage. Since not all nodes are equidistant, the speed depends on 1) the orbital speed at that point, and 2) the distance between them
        float interpolationPeriod = Vector3.Distance(currentNode.position, targetNode.position)    /   currentNode.speed;  // The time it should take to interpolate between the two OrbitNodes. //* Note: since we will end up having a large number of nodes in the end, we can just use the speed from the starting node. It will look janky at low resolutions, but will be fine once we have thousands of nodes in place

        // dt needs to be in years rather than seconds
        float dt = Time.deltaTime / 3600 / 24 / 365.24f;
        // Debug.Log(currentNode.speed);

        //Increase interpolationPercentage
        interpolationPercentage += (dt / interpolationPeriod) * simluationSpeed; 
        
        // If we reach the targetNode, update the current and target nodes with the next node in the array
        while (interpolationPercentage >= 1)
        {
            interpolationPercentage -= 1;
            currentNode = targetNode;
            targetNode = orbitNodes[targetNode.index + 1];
        }
        
        
        transform.position = Vector3.Lerp(currentNode.position, targetNode.position, interpolationPercentage);

        
    }


    private void RotatePlanet()
    {
        float siderealOrbitPeriodSeconds = siderealRrotationPeriod * 24 * 3600;
        float anglePerSecond = 360 / siderealOrbitPeriodSeconds * simluationSpeed;

        transform.Rotate(new Vector3(0, -anglePerSecond * Time.deltaTime , 0));
    }


}
