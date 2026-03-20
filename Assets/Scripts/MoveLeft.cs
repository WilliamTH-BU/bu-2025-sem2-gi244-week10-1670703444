using UnityEngine;
using UnityEngine.InputSystem;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;

    private float leftBound = -15;

    private PlayerController playerController;
    private InputAction runAction;


    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();

        runAction = InputSystem.actions.FindAction("Run");
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerController.gameOver)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
            /*if (runAction.triggered && !playerController.gameOver)
            {
                speed *= 2;
            }
            else if ( !runAction.triggered && !playerController.gameOver)
            {
                speed *= 1;
            }*/
        }

        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
