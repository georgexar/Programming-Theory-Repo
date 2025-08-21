using UnityEngine;

public class Shape : MonoBehaviour
{
    // Encapsulation: private fields with public properties
    private string shapeName;
    private Color shapeColor;

    public string ShapeName
    {
        get { return shapeName; }
        set
        {
            if (value.Length > 10)
                shapeName = "TooLong";
            else
                shapeName = value;
        }
    }

    public Color ShapeColor
    {
        get { return shapeColor; }
        set { shapeColor = value; }
    }

    // Abstraction: virtual method that subclasses can override
    public virtual void DisplayInfo()
    {
        Debug.Log("I am a generic Shape.");
    }

    // Example of a shared behavior
    public virtual void Move()
    {
        transform.Translate(Vector3.up * 0.5f);
    }
}
