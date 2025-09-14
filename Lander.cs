using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Lander : MonoBehaviour
{

    private Rigidbody2D landerRigidbody2D;
    private void Awake()
    {
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {

            float force = 700f;
            landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            float turnspeed = +100f;
            landerRigidbody2D.AddTorque(turnspeed * Time.deltaTime);
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            float turnspeed = -100f;
            landerRigidbody2D.AddTorque(turnspeed * Time.deltaTime);
        }


    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        float SoftVelocity = 4f;
        if (collision2D.relativeVelocity.magnitude > SoftVelocity)
        {
            Debug.Log("Landed Too Hard");
            return;
        }
        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float minVector = 0.90f;
        if (dotVector < minVector)
        {
            Debug.Log("Landed on a steep angle");
            return;
        }
        Debug.Log("Sucessful Landing");
    }
}
