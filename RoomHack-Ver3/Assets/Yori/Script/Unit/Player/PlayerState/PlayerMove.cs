using UnityEngine;

public class PlayerMove
{
    private Vector2 moveVector;

    private Rigidbody2D playerRigidbody2D;

    private IGetMoveSpeed getMoveSpeed;

    IPlayerInput playerInput;

    public PlayerMove(Rigidbody2D _playerRigidBody, IGetMoveSpeed _getMoveSpeed, IPlayerInput _playerInput)
    {
        getMoveSpeed = _getMoveSpeed;
        playerRigidbody2D = _playerRigidBody;
        playerInput = _playerInput;
    }

    public Vector2 PlayerMoveVector(Vector2 inputMoveVector, float moveSpeed)
    {
        moveVector = inputMoveVector * moveSpeed;
        return moveVector;
    }

    public void playerMove()
    {
        if (playerRigidbody2D != null)
        {
            playerRigidbody2D.linearVelocity = PlayerMoveVector(playerInput.MoveValue(), getMoveSpeed.MoveSpeed);
        }
    }

    public void Blink()
    {
        if (playerRigidbody2D == null || Camera.main == null)
        {
            return;
        }

        float blinkNum = 3f;
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition) - playerRigidbody2D.transform.position;
        pos.z = 0;
        if (pos.sqrMagnitude <= Mathf.Epsilon)
        {
            return;
        }

        Vector2 dir = pos.normalized;
        float distance = blinkNum;
        int wallMask = LayerMask.GetMask("Wall", "Wall_Window");
        RaycastHit2D hit = Physics2D.Raycast(playerRigidbody2D.transform.position, dir, blinkNum, wallMask);
        if (hit.collider != null)
        {
            distance = Mathf.Max(0f, hit.distance - 0.1f);
        }

        playerRigidbody2D.transform.position += (Vector3)(dir * distance);
    }

    public void EdgeRun()
    {
        if (playerRigidbody2D != null)
        {
            playerRigidbody2D.linearVelocity = PlayerMoveVector(playerInput.MoveValue(), getMoveSpeed.MoveSpeed);
        }
    }
}
