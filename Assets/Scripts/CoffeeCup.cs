using UnityEngine;

public class CoffeeCup : MonoBehaviour
{
    public float ShotTotal = 0f;
    public float MilkScore = 0f;
    public float SyrupTotal = 0f;

    public CoffeeCup(float shots, float milk, float syrup)
    {
        ShotTotal = shots;
        MilkScore = milk;
        SyrupTotal = syrup;
    }
}
