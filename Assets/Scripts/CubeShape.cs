using UnityEngine;

public class CubeShape : Shape
{
    // Polymorphism: override the DisplayInfo function
    public override void DisplayInfo()
    {
        Debug.Log("I am a Cube.");
    }

    public override void Move()
    {
        transform.Translate(Vector3.right * 0.5f);
    }
}
