using UnityEngine;
using UnityEngine.UIElements;

public class Platform : MonoBehaviour
{
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private bool moveLeft = false;
    [SerializeField] private GameManager gameManager;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }


    private void Update()
    {
        if (gameManager == null || !gameManager.gameStarted)
        {
            return;
        }

        float speed = moveSpeed;

        if (!gameManager.easyMode)
        {
            speed = moveSpeed * 1.25f;
        }

        float x = Mathf.PingPong(Time.time * speed, moveDistance);

        if (moveLeft)
        {
            x = -x;
        }

        transform.position = startPosition + new Vector3(x, 0, 0);
    }
}
