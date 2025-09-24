using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Raycast : MonoBehaviour
{
    LayerMask layerMask;

    public Camera cam;

    public int distance = 10;

    // random color
    public Color color;

    RaycastHit hit;

    GameObject currentHighlightedObj;
    Color originalColor;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Obstacle");
    }

    void FixedUpdate()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, distance))
        {
            var hitObject = hit.collider.gameObject;
            var hitRend = hitObject.GetComponent<Renderer>();

            // highlight logic
            if (currentHighlightedObj != hitObject)
            {
                // unhighlight previous
                Unhighlight();

                // highlight new
                Highlight(hitRend, hitObject);
            }
            // if it's a target change its color
            if (hitObject.CompareTag("Target") && Mouse.current.leftButton.wasPressedThisFrame)
            {
                // randomize color only on click
                color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
                hitRend.material.color = color;
            }

            Debug.DrawRay(cam.transform.position, cam.transform.forward * hit.distance, Color.red);
            
            // debug
            int roundedDist = Mathf.RoundToInt(hit.distance);
            Debug.Log("Raycast hit " + hit.collider.gameObject.name + "object at: " + roundedDist + " distance");
        }
        else
        {
            // draw green ray if object is out of range
            Debug.DrawRay(cam.transform.position, cam.transform.forward * distance, Color.green);
            // reset color
            Unhighlight();
        }
    }

    void Highlight(Renderer rend, GameObject obj)
    {
        if (rend == null) return;

        currentHighlightedObj = obj;
        originalColor = rend.material.color; // current color
        rend.material.color = Color.yellow;  // highlight color
    }

    void Unhighlight()
    {
        if (currentHighlightedObj != null)
        {
            Renderer rend = currentHighlightedObj.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = originalColor; // restore original color

            currentHighlightedObj = null;
        }
    }
}
