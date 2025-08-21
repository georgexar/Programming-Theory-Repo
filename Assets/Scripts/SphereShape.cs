using UnityEngine;

public class SphereShape : Shape
{
    public override void DisplayInfo()
    {
        Debug.Log("I am a Sphere.");
    }

    public override void Move()
    {
        transform.Translate(Vector3.forward * 0.5f);
    }
}
