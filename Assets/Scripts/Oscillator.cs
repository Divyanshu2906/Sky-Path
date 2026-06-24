using UnityEngine;

public class Oscillator : MonoBehaviour
{

    [SerializeField] Vector3 movementVector;
    [SerializeField] float speed;
    Vector3 startPosition;
    Vector3 endPosition;
    float MovementFactor;
    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + movementVector;
    }

    void Update()
    {
        MovementFactor = Mathf.PingPong(Time.time*speed, 1f);
        transform.position = Vector3.Lerp(startPosition, endPosition, MovementFactor);
    }
}
