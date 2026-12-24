
using UnityEngine;
using TMPro;

public class Customer : MonoBehaviour
{
    public float speed = 2.5f;
    public bool hasArrived = false;
    public int tableIndex = -1;

    public float maxPatience = 60f;
    public float remainingPatience;

    public string foodName;
    public bool orderRegistered = false;
    public bool isLeaving = false;

    public TMP_Text orderLabel;
    public GameObject patienceBar;
    public SpriteRenderer barFill;

    private Transform targetSeat;
    private CustomerSpawner spawner;
    private Vector3 exitPosition;

    public void SetSeat(
        Transform seat,
        int index,
        CustomerSpawner owner,
        Vector3 exit)
    {
        targetSeat = seat;
        tableIndex = index;
        spawner = owner;
        exitPosition = exit;

        hasArrived = false;
        orderRegistered = false;
        isLeaving = false;

        if (orderLabel != null)
        {
            orderLabel.gameObject.SetActive(false);

            Renderer labelRenderer =
                orderLabel.GetComponent<Renderer>();

            if (labelRenderer != null)
                labelRenderer.sortingOrder = 20;
        }

        if (patienceBar != null)
            patienceBar.SetActive(false);
    }

    void Update()
    {
        if (isLeaving)
        {
            LeaveRestaurant();
            return;
        }

        if (!hasArrived)
        {
            MoveToSeat();
            return;
        }

        remainingPatience -= Time.deltaTime;

        remainingPatience =
            Mathf.Max(0, remainingPatience);

        UpdateOrderDisplay();

        if (remainingPatience <= 0)
        {
            StartLeaving();
        }
    }

    void MoveToSeat()
    {
        if (targetSeat == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetSeat.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            targetSeat.position) < 0.05f)
        {
            transform.position = targetSeat.position;
            hasArrived = true;

            CreateOrder();
        }
    }

    void CreateOrder()
    {
        string[] foods =
        {
            "Burger",
            "Fries",
            "Drink"
        };

        foodName = foods[Random.Range(0, foods.Length)];

        remainingPatience = maxPatience;

        if (orderLabel != null)
            orderLabel.gameObject.SetActive(true);

        if (patienceBar != null)
            patienceBar.SetActive(true);

        UpdateOrderDisplay();
    }

    void UpdateOrderDisplay()
    {
        if (orderLabel != null)
        {
            string status =
                orderRegistered ? "Taken" : "New";

            orderLabel.text =
                foodName + "\n" +
                Mathf.CeilToInt(remainingPatience) +
                "s - " + status;
        }

        if (barFill != null)
        {
            float ratio = Mathf.Clamp01(
                remainingPatience /
                Mathf.Max(0.01f, maxPatience)
            );

            barFill.transform.localScale =
                new Vector3(2f * ratio, 0.18f, 1f);

            barFill.transform.localPosition =
                new Vector3(-1f + ratio, 0f, 0f);

            if (ratio > 0.6f)
                barFill.color = Color.green;
            else if (ratio > 0.3f)
                barFill.color = Color.yellow;
            else
                barFill.color = Color.red;
        }
    }

    public void RegisterOrder()
    {
        if (hasArrived && !isLeaving)
        {
            orderRegistered = true;
            UpdateOrderDisplay();
        }
    }

    void StartLeaving()
    {
        isLeaving = true;

        if (orderLabel != null)
            orderLabel.text = "Angry!";

        if (patienceBar != null)
            patienceBar.SetActive(false);

        if (spawner != null)
            spawner.ReportUnhappyCustomer();
    }

    void LeaveRestaurant()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            exitPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            exitPosition) < 0.05f)
        {
            if (spawner != null)
                spawner.FreeSeat(tableIndex);

            Destroy(gameObject);
        }
    }
}
