using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour, ISA.IPlayerActions
{
    ISA Input;
    public Transform eyes;
    public float spd;
    public float baseSpd { get; private set; }
    public float jumpImpulse;
    Rigidbody2D rb;
    Vector2 vel;

    float eyesx;


    public void OnMove(InputAction.CallbackContext ctx)
    {
        float xMult = ctx.ReadValue<float>();
        eyesx = xMult * 0.2f;        
        vel.x = spd * xMult;

        if (ctx.canceled)
        {
            vel.x = 0f;
        }
    }

    public void OnChangeColour(InputAction.CallbackContext ctx)
    {

        if (ctx.started)
        {
            int dir = ctx.ReadValue<float>() >= 0f ? 1 : -1;
            Player.Instance.ChangeColour(dir);
        }
    }

    public void OnDeleteLast(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            Player.Instance.DeleteLast();
        }
    }

    public void OnDeleteAll(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            Player.Instance.DeleteAll();
        }
    }

    private void Start()
    {
        Input = new ISA();
        Input.Player.SetCallbacks(this);
        Input.Player.Enable();

        baseSpd = spd;

        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        vel.y = rb.linearVelocity.y;
        rb.linearVelocity = vel;
    }

    void Update()
    {
        Vector3 newEyePos = eyes.localPosition;
        newEyePos.x = Mathf.Lerp(newEyePos.x, eyesx, Time.deltaTime * 8f);
        eyes.localPosition = newEyePos;
    }
}
