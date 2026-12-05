using TMPro;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    private float shotAmnt;
    private float milkTemp;
    private float syrupAmnt;

    Order currentOrder;

    private float currentScore = 0f;

    public TextMeshProUGUI currentOrderTxt;
    public TextMeshProUGUI currentScoreTxt;

    void Start()
    {
        GenerateOrder();
        updateScore();
    }

    public void GenerateOrder()
    {
        shotAmnt = Random.Range(1, 6);
        milkTemp = Random.Range(40, 128);
        syrupAmnt = Random.Range(1, 17);

        currentOrder = new Order(shotAmnt, milkTemp, syrupAmnt);

        updateText();
    }

    public void updateText()
    {
        currentOrderTxt.SetText("Current Order: \n"+"Shots: "+currentOrder.shotAmnt+
        "\nMilk Temp: "+currentOrder.milkTemp+"\nSyrup Pumps: "+currentOrder.syrupAmnt);
    }

    public void addScore(float score)
    {
        currentScore += score;
        updateScore();
    }

    public void updateScore()
    {
        currentScoreTxt.SetText("Score: "+currentScore);
    }

    public Order getCurrentOrder()
    {
        return currentOrder;
    }

    public float getCurrentScore()
    {
        return currentScore;
    }
}
