using UnityEngine;
using UnityEngine.UI;

public class EspressoMinigame : MonoBehaviour
{
    public float onOneShot()
    {
        Debug.Log("one shot pressed");
        return 1f;
    }

    public float onTwoShot()
    {
        Debug.Log("two shot pressed");
        return 2f;
    }

    public float onThreeShot()
    {
        Debug.Log("three shot pressed");
        return 3f;
    }
}
