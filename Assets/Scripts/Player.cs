using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    //My Physical Form
    public SpriteRenderer PlayerSR;
    public Rigidbody2D PlayerRB;
    public CapsuleCollider2D PlayerCL;

    //Box Collider Changes for Dash and Crouch
    private Vector2 NormalCL;
    private Vector2 SidewaysCL = new Vector2(0.5f, 1);

    //Sprite Changes for Dash and Crouch
    private Vector3 SidewaysSR = new Vector3(2, 1, 1);
    private Vector3 NormalSR = new Vector3(1, 2, 1);

    //Stats for Game Feel
    public float Speed = 3;
    public float Jump = 3;
    public float Gravity = 3;

    //Bools to Check Things
    public bool CrouchCheck = false;


    void Start()
    {
        //Establish Player Gravity
        PlayerRB.gravityScale = Gravity;

        //Establish Player Size
        NormalCL = PlayerCL.size;
    }

    public PlayerState State = PlayerState.Idle;
    public Ability AbState = Ability.IdleAb;

    void Update()
    {
        //Crouch Button
        if(Keyboard.current.shiftKey.wasPressedThisFrame && State == PlayerState.Idle)
        {
            SetStateP(PlayerState.Crouch);
        }
        else if(Keyboard.current.shiftKey.wasPressedThisFrame && State == PlayerState.Crouch)
        {
            SetStateP(PlayerState.Idle);
        }

        //Movement
        Vector2 vel = PlayerRB.linearVelocity;

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            vel.x = Speed;
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            vel.x = -Speed;
        }
        else
        {  
            vel.x = 0;
        }
    }

    public void SetStateP(PlayerState s)
    {
        State = s;
        if (State == PlayerState.Idle)
        {
            CrouchCheck = false;
            PlayerCL.size = NormalCL;
            transform.localScale = NormalSR;
        }
        else if (State == PlayerState.Crouch)
        {
            CrouchCheck = true;
            PlayerCL.size = SidewaysCL;
            transform.localScale = SidewaysSR;
        }

    }

    public void SetStateAB(Ability s)
    {
        AbState = s;
        if(AbState == Ability.IdleAb)
        {

        }
        else if(AbState == Ability.Movement)
        {

        }
        else if(AbState == Ability.Dash)
        {

        }
    }

    public enum PlayerState
    {
        None = 0,
        Idle = 1,
        Walking = 2,
        Crouch = 3,
        CrouchWalk = 4,
        Jumping = 5,
        Airborne = 6,
    }
    public enum Ability
    {
        None = 0,
        IdleAb = 1,
        Movement = 2,
        Dash = 3,
    }
}
