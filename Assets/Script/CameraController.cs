using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float cameraSpeed = 10f;
    
    public Vector3 maxpoisition;
    public Vector3 minpoisition;

    public float panBorderThickness = 50f;
    
    // Update is called once per frame
    void Update()
    {
        if(GameManager.instance.isGameEnd)
            return;
        if (Input.GetKey(KeyCode.W) || Input.mousePosition.y >= Screen.height - panBorderThickness)
        {
            transform.Translate(Vector3.forward * cameraSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.S) || Input.mousePosition.y <= panBorderThickness)
        {
            transform.Translate(Vector3.forward * -cameraSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.A) || Input.mousePosition.x <= panBorderThickness)
        {
            transform.Translate(Vector3.right * -cameraSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.D) || Input.mousePosition.x >= Screen.width - panBorderThickness)
        {
            transform.Translate(Vector3.right * cameraSpeed * Time.deltaTime, Space.World);
        }
        
        Vector3 currentPos = transform.localPosition;
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentPos.y -= scroll * cameraSpeed * 100f * Time.deltaTime;
        
        currentPos.x = Mathf.Clamp(currentPos.x, minpoisition.x, maxpoisition.x);
        currentPos.y = Mathf.Clamp(currentPos.y, minpoisition.y, maxpoisition.y);
        currentPos.z = Mathf.Clamp(currentPos.z, minpoisition.z, maxpoisition.z);
        transform.localPosition = currentPos;
    }
}
