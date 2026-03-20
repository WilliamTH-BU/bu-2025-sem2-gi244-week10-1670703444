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
            /*if (Input.GetButton(KeyCode.LeftShift))
            {
                transform.Translate(Vector3.left * Time.deltaTime * (speed * 2));
            }*/
            /*if (runAction.triggered)
            {
                speed *= 2;
                Debug.Log($"{runAction}");
            }
            else if ( !runAction.triggered)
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
