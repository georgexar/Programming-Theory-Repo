using UnityEngine;

public class CapsuleShape : Shape
{
    public override void DisplayInfo()
    {
        Debug.Log("I am a Capsule.");
    }

    public override void Move()
    {
        transform.Translate(Vector3.left * 0.5f);
    }
}
