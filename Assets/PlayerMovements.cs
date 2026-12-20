using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovements : MonoBehaviour
{
    public PlayerControls playerControls;
    public float speed;
    public Vector2 direction;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = new PlayerControls();
        playerControls.Movements.Enable();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        direction = playerControls.Movements.Move.ReadValue<Vector2>();
        rb.AddForce(direction*speed, ForceMode2D.Impulse);
    }
}
