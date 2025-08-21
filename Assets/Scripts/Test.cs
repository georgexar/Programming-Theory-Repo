using UnityEngine;

public class Test : MonoBehaviour
{
    private void OnMouseDown()
    {
        Debug.Log("CLICKED: " + gameObject.name);
    }
  
}
