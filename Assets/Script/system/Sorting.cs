using UnityEngine;

[ExecuteAlways]
public class ConfigureCameraSorting : MonoBehaviour
{
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            // Set mode to sort along a specific axis instead of distance from camera center
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            
            // Example: Sort by Z-depth (great for 2D sprites in a 3D world)
            cam.transparencySortAxis = new Vector3(0, 1 , 1); 
        }
    }
}
