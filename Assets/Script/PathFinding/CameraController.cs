using Unity.Jobs;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    public void onCLick()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray,out hit, Mathf.Infinity))
            {
                Debug.Log(hit.point);
            }
        }
    }
}
