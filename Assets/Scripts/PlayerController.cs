using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rigidBody;
    private float movementX;
    private float movementY;
    public float speed = 0;
    private int count;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public static bool hasMoved = false;
    private Vector3 startPosition;
    public float jumpForce = 0;
    private bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        startPosition = transform.position;
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    void OnJump(InputValue jumpValue)
    {
        if (isGrounded)
        {
            rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void Update()
    {
        if (!hasMoved)
        {
            if(transform.position != startPosition)
            {
                hasMoved = true;
            }
        }
        if (transform.position.y <= -3)
        {
            Destroy(this.gameObject);
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            RestartScene();
        }
        if(!hasMoved &&(Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0))
        {
            hasMoved = true;
            SendMessage("PlayerMoved");
        }
    }

    void SetCountText()
    {
        countText.text = $"Count: {count}";
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
           Destroy(this.gameObject);

            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            RestartScene();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            if (count >= 17)
            {
                winTextObject.SetActive(true);
                foreach(GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
                {
                    Destroy(enemy);
                }

            }

        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        Vector3 currentVelocity = rigidBody.linearVelocity;
        
        if(movement.sqrMagnitude > 0.001f)
        {
            float alignment = Vector3.Dot(currentVelocity.normalized, movement.normalized);
            float appliedSpeed = speed;

            if (alignment < 0.75f)
            {
                appliedSpeed *= 2.0f;
            }
            rigidBody.AddForce(movement * appliedSpeed);
        }
        
        // Apply movement to the rigidbody here
    }

    private void RestartScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
