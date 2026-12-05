using UnityEngine;

public class Order
{
    public float shotAmnt;
    public float milkTemp;
    public float syrupAmnt;

    public Order(float shots, float milk, float syrup)
    {
        shotAmnt = shots;
        milkTemp = milk;
        syrupAmnt = syrup;
    }
}