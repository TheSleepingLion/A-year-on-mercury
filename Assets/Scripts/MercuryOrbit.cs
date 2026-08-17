using UnityEngine;

public class MercuryOrbit : MonoBehaviour
{
    
    public GameObject sun;
    private float gravitationalConstant = 1f; // Gravitational constant in m^3 kg^-1 s^-2
    
    public float mercuryMass = 3.3011e23f; // Mass of Mercury in kilograms
    public Vector3 velocity = new Vector3(1, 0, 0); // Velocity of Mercury in m/s

    float GetDistance(GameObject body)  //function to get distance to an arbitrary body
    {
        float distance = Vector3.Distance(body.transform.position, transform.position);
        return distance;
    }

    Vector3 CalculateGravitationalForce(GameObject body) //function to calculate gravitational force on Mercury from an arbitrary body
    {
        float distance = GetDistance(body);
        float sunMass = body.GetComponent<SunScript>().mass;
        float mercuryMass = this.mercuryMass; // Mass of Mercury in kilograms
        float forceMagnitude = (gravitationalConstant * sunMass * mercuryMass) / (distance * distance);
        
        Vector3 direction = (body.transform.position - transform.position).normalized;
        return direction * forceMagnitude;
    }

    void UpdatePosition(Vector3 netForce) //function to update position of Mercury based on net force and time step
    {
        Vector3 acceleration = netForce / mercuryMass; // F = ma => a = F/m
        velocity += acceleration * Time.deltaTime; // v = at
        
        transform.position += velocity * Time.deltaTime; // s = vt
    }
    





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float sunMass = sun.GetComponent<SunScript>().mass;
        Vector3 sunPosition = sun.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //First, figure out how far the sun is from us
        Vector3 netForce = CalculateGravitationalForce(sun);
        UpdatePosition(netForce);
        
    }
}
