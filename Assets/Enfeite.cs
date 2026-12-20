using UnityEngine;

public enum EnfeiteState
{
    boxed,
    grabbed,
    hanging
}
public class Enfeite : MonoBehaviour
{
    public EnfeiteState state;
    public bool dropped;
    public DistanceJoint2D dj;
    public SpriteRenderer sr;
    public PlayerDecorating player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dj = GetComponent<DistanceJoint2D>();
        player = GameObject.Find("Gnome").GetComponent<PlayerDecorating>();
        if(transform.parent == null)
        {
            transform.SetParent(GameObject.Find("Enfeites").transform);
        }else if(transform.parent.name != "Enfeites")
        {
            transform.SetParent(GameObject.Find("Enfeites").transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.tag == "gancho" && state == EnfeiteState.grabbed)
        {
            state = EnfeiteState.hanging;
            dj.enabled = true;
            dj.connectedBody = collision.gameObject.GetComponent<Rigidbody2D>();
            
            dj.distance = 0.5f;
            if(sr != null) sr.color = new Color(0.97f, 0.15f, 0.76f);
            player.ReleaseGrab();
            transform.SetParent(GameObject.Find("Enfeites").transform);
        }
    }
    public void SetGrab()
    {
        gameObject.layer = 13;
        state = EnfeiteState.grabbed;
    }
    public void SetRelease()
    {
        gameObject.layer = 7;
        state = EnfeiteState.boxed;
    }

}
