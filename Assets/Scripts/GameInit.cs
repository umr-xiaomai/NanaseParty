using TetraCreations.Attributes;
using UnityEngine;

public class GameInit : MonoBehaviour
{
    [Title("是否为特供版本")]
    public bool IsSpecialVer = false;
    public static bool IsSp;
    public void Start ()
    {
        //120FPS
        Application.targetFrameRate = 120;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.runInBackground = true;
        IsSp = IsSpecialVer;
    }
}
