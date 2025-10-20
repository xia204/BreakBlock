using UnityEngine;

public class BallMovement : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] Vector2 launchForce;
    bool isLaunched;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Launch") && !isLaunched)
        {
            isLaunched = true;
            rb.AddForce(launchForce);
            transform.parent = null;

        }
    }
}