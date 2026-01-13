using UnityEngine;
//este es el hecho por el profe
public class CarController : MonoBehaviour
{
    public float velocidad = 0.3f;
    public float velocidadGiro = 50f;

    private bool moveForward = false;
    private bool moveBackward = false;
    private bool rotateLeft = false;
    private bool rotateRight = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(moveForward)
        {
            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
        } 
        if(moveBackward)
        {
            transform.Translate(Vector3.forward * -velocidad * Time.deltaTime);
        } 

        if(rotateLeft)
        {
            transform.Rotate(Vector3.up, -velocidadGiro * Time.deltaTime);
        }
        if(rotateRight)
        {
            transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime);
        }
    }

    public void SetMoveForward(bool isMoving) => moveForward = isMoving;
    public void SetMoveBackwards(bool isMoving) => moveBackward = isMoving;
    public void SetRotateLeft(bool isMoving) => rotateLeft = isMoving;
    public void SetRotateRight(bool isMoving) => rotateRight = isMoving;
}
