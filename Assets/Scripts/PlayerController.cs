using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Movement tuning (editable in inspector)
    public float speed = 5.0f;
    public float turnSpeed;
    
    //Current input value (x = left/rigth, y = forward/back, kept private for internal use
    private Vector2 moveInput;
    
    
    //Input system action exposed in Inspector for binding (WASD/ Arrows Keys)
    public InputAction moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ENable the MoveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        //Read the 2D vector from the MoveAction (X: horizontal, y : vertical)
        moveInput = moveAction.ReadValue<Vector2>();
        
        //move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y );
        
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * moveInput.x);
    }
}
