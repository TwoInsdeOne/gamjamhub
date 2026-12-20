using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerDecorating : MonoBehaviour
{
    public PlayerControls playerControls;
    public Transform enfeites;
    public bool onBox;
    public Transform selection;
    public Rigidbody2D grabber;
    public bool grabbing;

    private Enfeite selectedEnfeite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = new PlayerControls();
        playerControls.Decorating.Enable();
        playerControls.Decorating.Grab.started += Grab;
        playerControls.Decorating.Grab.canceled += Release;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (onBox && !grabbing)
        {
            Enfeite selected = nearestEnfeite();
            if (selected == null)
            {
                selection.localPosition = new Vector3(-40, 0, 0);
            } else
            {
                selection.position = selected.transform.position;
            }
        }
        if (!onBox)
        {
            selection.localPosition = new Vector3(-40, 0, 0);
        }
        if (grabbing)
        {
            selection.position = selectedEnfeite.transform.position;
        }
        
        
    }
    public void Grab(InputAction.CallbackContext context)
    {
        
        selectedEnfeite = nearestEnfeite();
        if(selectedEnfeite != null && (selectedEnfeite.state == EnfeiteState.boxed || selectedEnfeite.state == EnfeiteState.hanging))
        {
            DistanceJoint2D dj = selectedEnfeite.gameObject.GetComponent<DistanceJoint2D>();
            dj.connectedBody = grabber;
            dj.autoConfigureDistance = false;
            dj.distance = 0.5f;
            dj.enabled = true;
            selectedEnfeite.transform.SetParent(transform);
            selectedEnfeite.SetGrab();
            grabbing = true;
        }
    }
    public void Release(InputAction.CallbackContext context)
    {
        if (selectedEnfeite != null && selectedEnfeite.state == EnfeiteState.grabbed)
        {
            selectedEnfeite.SetRelease();
            selectedEnfeite.gameObject.GetComponent<DistanceJoint2D>().enabled = false;
            selectedEnfeite.transform.SetParent(enfeites);
            ReleaseGrab();
        }
    }
    public void ReleaseGrab()
    {
        grabbing = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "BoxTrigger")
        {
            onBox = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "BoxTrigger")
        {
            onBox = false;
        }
    }
    public Enfeite nearestEnfeite()
    {
        float minDist = 999f;
        int min = -1;
        for(int i = 0; i < enfeites.childCount; i++)
        {
            float distance = (enfeites.GetChild(i).transform.position - transform.position).magnitude;
            if (distance > 2f) continue;
            if (distance < minDist)
            {
                minDist = distance;
                min = i;
            }
        }
        if (min >= 0) return enfeites.GetChild(min).GetComponent<Enfeite>();

        return null;
    }
}
