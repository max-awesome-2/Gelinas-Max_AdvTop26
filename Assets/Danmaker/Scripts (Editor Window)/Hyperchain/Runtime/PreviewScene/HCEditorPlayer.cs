using UnityEngine;
using UnityEngine.UIElements;

public class HCEditorPlayer : HCPlayer, IUpdateable
{
    private bool leftHeld, rightHeld, upHeld, downHeld, shiftHeld;

    public float moveSpeed = 8f;

    public float focusSpeed = 4f;

    public override void PlayerSetup()
    {
        base.PlayerSetup();

        print("enabeld: " + GetComponentInChildren<SpriteRenderer>().enabled);
        print("sprite: " + GetComponentInChildren<SpriteRenderer>().sprite);
    }

    public void DoUpdateBehaviour(EditorUpdateUtility time)
    {
        Vector3 move = Vector3.zero;
        if (leftHeld) move += Vector3.left;
        if (rightHeld) move += Vector3.right;
        if (upHeld) move += Vector3.up;
        if (downHeld) move += Vector3.down;

        if (move.magnitude > 0)
        {
            move.Normalize();

            transform.position += move * time.deltaTime * (shiftHeld ? focusSpeed : moveSpeed);
        }

    }

    public void OnKeyDown(KeyDownEvent e)
    {
        if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.A)
        {
            leftHeld = true;
        }
        else if (e.keyCode == KeyCode.RightArrow || e.keyCode == KeyCode.D)
        {
            rightHeld = true;
        }
        else if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.W)
        {
            upHeld = true;
        }
        else if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.S)
        {
            downHeld = true;
        }
        else if (e.keyCode == KeyCode.LeftShift || e.keyCode == KeyCode.RightShift)
        {
            shiftHeld = true;
        }
    }

    public void OnKeyUp(KeyUpEvent e)
    {
        if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.A)
        {
            leftHeld = false;
        }
       else  if (e.keyCode == KeyCode.RightArrow || e.keyCode == KeyCode.D)
        {
            rightHeld = false;
        }
        else if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.W)
        {
            upHeld = false;
        }
        else if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.S)
        {
            downHeld = false;
        }
        else if(e.keyCode == KeyCode.LeftShift || e.keyCode == KeyCode.RightShift)
        {
            shiftHeld = false;
        }
    }
}
