using UnityEngine;

public class Movement : MonoBehaviour
{
    public float sideSwitchForce = 5f;

    Rigidbody2D rb;

    bool _onLeft;
    bool _onRight;
    bool _inAir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();       
    }

    void Update()
    {
        manageSwitching();
    }

    void manageSwitching()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_onLeft)
            {
                rb.AddForce(Vector2.right * sideSwitchForce);
            }
            if (_onRight)
            {
                rb.AddForce(Vector2.left * sideSwitchForce);
            }
            if (_inAir)
            {
                return;
            }
        }
    }

    void manageBools(bool left, bool right , bool inAir)
    {
        _onLeft = left;
        _onRight = right;
        _inAir = inAir;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Left"))
        {
            manageBools(true, false, false);
        }

        if (collision.collider.CompareTag("Right"))
        {
            manageBools(false, true, false);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Left") || collision.collider.CompareTag("Right"))
        {
            manageBools(false, false, true);
        }
    }
}
