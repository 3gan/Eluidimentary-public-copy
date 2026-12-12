using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float slowDown;
    public float slowLength;
    public float slowSpeed;

    public void DoSlowMo()
    {
        Time.timeScale = slowDown;
        Time.fixedDeltaTime = Time.timeScale * slowSpeed;
    }

    public void NormalSpeed()
    {
        Time.timeScale = 1;
        //Time.fixedDeltaTime = Time.timeScale;
    }
}
