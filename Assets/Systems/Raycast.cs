using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Raycast : MonoBehaviour
{
    LayerMask layerMask;

    public Camera cam;

    public int distance = 10;

    // random color
    public Color color;

    RaycastHit hit;

    GameObject currentHighlightedObj;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Obstacle");
    }

    void FixedUpdate()
    {
        color = new Color(Random.Range(0F, 1F), Random.Range(0F, 1f), Random.Range(0F, 1f));

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, distance))
        {
            var hitObject = hit.collider.gameObject;
            var hitRend = hitObject.GetComponent<Renderer>();

            if (hit.collider.gameObject.CompareTag("Target"))
            {
                // change to random color of target
                hitRend.material.color = color;

                // set as highlighted object
                currentHighlightedObj = hitObject;
            }
            else
            {
                // draw ray at object hit
                Debug.DrawRay(cam.transform.position, cam.transform.forward * hit.distance, Color.red); // stop at hit point

                Highlight(hitRend, hitObject);

                // debug
                int roundedDist = Mathf.RoundToInt(hit.distance);
                Debug.Log("Raycast hit " + hit.collider.gameObject.name + "object at: " + roundedDist + " distance");
            }
        }
        else
        {
            // draw green ray if object is out of range
            Debug.DrawRay(cam.transform.position, cam.transform.forward * distance, Color.green);
            // reset color
            //Unhighlight(hitRend);
        }
    }

    void Highlight(Renderer rend, GameObject obj)
    {
        if(currentHighlightedObj == null)
        {
            // yellow highlight color
            rend.material.color = Color.yellow;

            // set as highlighted object
            currentHighlightedObj = obj;
        }
    }

    void Unhighlight(Renderer rend)
    {
        if (currentHighlightedObj != null)
        {
            // reset color
            rend.material.color = Color.white;

            // set as highlighted object
            currentHighlightedObj = null;
        }
    }

    // instead do SetTarget and ClearTarget
}
