


using UnityEngine;
using UnityEngine.InputSystem;

public class CarScript : MonoBehaviour
{
    private Rigidbody rb;
    private bool CanMove=false;
    private float time=3.0f;
    private float speed=20.0f;
    private float rotationSpeed=120.0f;
    public AudioSource source;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (!CanMove) return;
        
        Vector2 MoveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) MoveInput.y=1.0f;
        if (Keyboard.current.dKey.isPressed) MoveInput.x=1.0f;
        if (Keyboard.current.aKey.isPressed) MoveInput.x=-1.0f;
        if (Keyboard.current.sKey.isPressed) MoveInput.y=-1.0f;

        Vector3 movement = -transform.forward*speed*Time.fixedDeltaTime*MoveInput.y;
        rb.MovePosition(movement+rb.position);
        float turnDirection = MoveInput.x;
        if (MoveInput.y<0)
        {
            turnDirection=-turnDirection;
        }
        float turn = turnDirection*rotationSpeed*Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f,turn,0f);
        rb.MoveRotation(turnRotation*rb.rotation);
        if (Mathf.Abs(MoveInput.y)>0.01f)
    {
        if (!source.isPlaying)
            source.Play();
    }
    else
    {
        if (source.isPlaying)
            source.Stop();
    }
        
    }
    private void Update()
    {
        Mouse mouse =  Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            speed+=5.0f;
        }
        if (!CanMove)
        {
            time-=Time.deltaTime;
            if (time<=0)
            {
                CanMove=true;
                
            }
            return;
        }
       
    }
}
