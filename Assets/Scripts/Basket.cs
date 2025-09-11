using UnityEngine;
using System.Collections;
public class Basket : MonoBehaviour
{
    public float speed = 10f;
    private Vector3 targetPosition;
    private bool isMoving;
    float xMin;
    float xMax;
    float yMin;
    float yMax;
    [SerializeField] float padding = 1f;

    // Use this for initialization
    void Start()
    {
        SetUpMoveBoundaries();
    }

    // Update is called once per frame
    void Update()
    {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            targetPosition.z = transform.position.z;
            if (isMoving == false)
            {
                isMoving = true;
        }
        if (isMoving == true)
        {
            Vector3 newPos;
            transform.position = newPos = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            newPos = new Vector3(newPos.x, transform.position.y, transform.position.z);
            transform.position = newPos;
        }
        if (Vector3.Distance(targetPosition, transform.position) <= 0.001f)
        {
            isMoving = false;
        }
        var deltaX = Input.GetAxis("Horizontal") * Time.deltaTime * speed;
        var deltaY = Input.GetAxis("Vertical") * Time.deltaTime * speed;
        var newXPos = Mathf.Clamp(transform.position.x + deltaX, xMin, xMax);
        var newYPos = Mathf.Clamp(transform.position.y + deltaY, yMin, yMax);
        transform.position = new Vector2(newXPos, newYPos);
    }
    private void SetUpMoveBoundaries()
    {
        Camera gameCamera = Camera.main;
        xMin = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + padding;
        xMax = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - padding;
        yMin = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + padding;
        yMax = gameCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - padding;
    }
}