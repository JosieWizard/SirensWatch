using System.Collections;
using TMPro;
using UnityEngine;

public class Zone : MonoBehaviour, IInteractable
{
    public InventoryManager Inventory;

    public GameObject GoneCup;

    public ItemSO CoffeeCup;

    private GameObject storedGoneCup;
    private ItemSO storedGoneItem;

    public OrderManager orderManager;

    public ParticleSystem ps;

    public TextMeshProUGUI verifyText;

    private AudioSource audioSource;
    public AudioClip placeSfx;
    public AudioClip specialSfx;

    public AudioClip comboOne;
    public AudioClip comboTwo;
    public AudioClip comboThree;

    void Awake()
    {
        verifyText.SetText(" ");
        GoneCup.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        PlaceCoffeeCup();
    }

    public void PlaceCoffeeCup()
    {

        if(Inventory.getHeldItem() != null)
        {
            if(Inventory.getHeldItem() == CoffeeCup && Input.GetMouseButtonDown(0))
            {
                storedGoneCup = Inventory.getHeldObject();
                storedGoneItem = Inventory.getHeldItem();
                Inventory.PlaceEquippedItem();
                audioSource.PlayOneShot(placeSfx);
                GoneCup.SetActive(true);

                if(orderManager.getCurrentOrder() != null)
                {
                    StartCoroutine(ScoreOrder(orderManager.getCurrentOrder()));
                }

                return;
            }
        }

    }

    IEnumerator ScoreOrder(Order currOrder)
    {
        orderManager.GenerateOrder();

        int comboScore = 0;

        CoffeeCup scoredCup = storedGoneCup.GetComponent<CoffeeCup>();

        if(scoredCup.MilkScore == currOrder.milkTemp)
        {
            comboScore++;
            playCombo(comboScore);
            verifyText.SetText("+100: Correct Milk");
            orderManager.addScore(100);
            yield return new WaitForSeconds(2f);
        }

        if(scoredCup.ShotTotal == currOrder.shotAmnt)
        {
            comboScore++;
            playCombo(comboScore);
            verifyText.SetText("+100: Correct Shots");
            orderManager.addScore(100);
            yield return new WaitForSeconds(2f);
        }

        if(scoredCup.SyrupTotal == currOrder.syrupAmnt)
        {
            comboScore++;
            playCombo(comboScore);
            verifyText.SetText("+100: Correct Syrup");
            orderManager.addScore(100);
        }

        yield return new WaitForSeconds(2f);

        ps.Clear();
        GoneCup.SetActive(false);
        audioSource.PlayOneShot(specialSfx);
        ps.Play();
        verifyText.SetText(" ");
    }

    public void playCombo(int i)
    {
        if(i == 1)
        {
            audioSource.PlayOneShot(comboOne);
        }
        if (i == 2)
        {
            audioSource.PlayOneShot(comboTwo);
        }
        if(i == 3)
        {
            audioSource.PlayOneShot(comboThree);
        }
    }

    public GameObject getHeldCup()
    {
        return storedGoneCup;
    }
}
