using UnityEngine;

public class ShapeClickHandler : MonoBehaviour
{
    private Shape shape;

    private void Start()
    {
        // Get the Shape component from this GameObject
        shape = GetComponent<Shape>();
        if (shape == null)
            Debug.LogError("No Shape found on " + gameObject.name);
    }

    private void OnMouseDown()
    {
        Debug.Log("Something");
        if (shape != null)
        {
            // Polymorphism in action: calls the correct DisplayInfo depending on subclass
            shape.DisplayInfo();

            // Call the Move function (different per shape)
            shape.Move();
        }
    }
    
}
