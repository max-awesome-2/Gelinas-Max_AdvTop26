using UnityEngine;

public interface IUpdateable
{
    public void DoUpdateBehaviour(float deltaTime, float timeSinceStart);
}
