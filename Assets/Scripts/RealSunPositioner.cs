using UnityEngine;

public class RealSunPositioner : MonoBehaviour
{
    public LatLongPositionerScript llp;

    public float realSunRadius = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Get altitude and azimuth from LatLongPositioner
        float altitude = llp.sunAltitude;
        float azimuth = llp.sunAzimuth;

        //Figure out what direction this object should be in
        Vector3 SunDirection = GetSunDirection(azimuth, altitude);
        // Debug.Log($"Azimuth: {azimuth},     Altitude: {altitude}");
        //Position us there
        transform.localPosition = SunDirection * realSunRadius;

        //todo figure out size, brightness etc

    }


    Vector3 GetSunDirection(float azimuth, float altitude)
    {  
        //we want azimuth and altitude in radians
        float azimuthRadians = Mathf.Deg2Rad * azimuth;
        float altitudeRadians = Mathf.Deg2Rad * altitude;

        // Firstly, if the sun is right overhead, then we need to skip all the maths as the trigononmetry will literally explode
        if (altitudeRadians == Mathf.PI/2 || altitudeRadians == -Mathf.PI/2)
        {
            return new Vector3(0, altitude, 0).normalized; //make vector that goes straight up or down
        }


        // Get vector flat on plane that points in the direction of the sun on the horizon
        Vector3 ProjectedSunVector = new Vector3(Mathf.Cos(azimuthRadians), 0, Mathf.Sin(azimuthRadians));

        //Use altitude to make new vector that points upwards
        Vector3 SunDirection = new Vector3(ProjectedSunVector.x, 
        ProjectedSunVector.magnitude * Mathf.Tan(altitudeRadians), 
        ProjectedSunVector.z);

        // Now we normalize it
        return SunDirection.normalized;

    }

}
