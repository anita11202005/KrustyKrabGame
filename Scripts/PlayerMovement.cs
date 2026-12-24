
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;

    private Vector3 target;

    void Start()
    {
        target = transform.position;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0);

        if (direction.sqrMagnitude > 0)
        {
            transform.position +=
                direction.normalized * speed * Time.deltaTime;

            target = transform.position;
        }
        else
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began &&
                    (EventSystem.current == null ||
                    !EventSystem.current.IsPointerOverGameObject(
                        touch.fingerId)))
                {
                    SetTarget(touch.position);
                }
            }
            else if (Input.GetMouseButtonDown(0) &&
                     (EventSystem.current == null ||
                     !EventSystem.current.IsPointerOverGameObject()))
            {
                SetTarget(Input.mousePosition);
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                speed * Time.deltaTime);
        }

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -6.6f, 6.6f),
            Mathf.Clamp(transform.position.y, -4.1f, 4.1f),
            0);
    }

    void SetTarget(Vector3 screenPosition)
    {
        Vector3 point =
            Camera.main.ScreenToWorldPoint(screenPosition);

        target = new Vector3(
            Mathf.Clamp(point.x, -6.6f, 6.6f),
            Mathf.Clamp(point.y, -4.1f, 4.1f),
            0);
    }
}
