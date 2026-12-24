
using UnityEngine;
using TMPro;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab;
    public Transform spawnPoint;
    public Transform[] seats;

    public float spawnInterval = 12f;

    public Transform player;
    public float interactionDistance = 1.5f;

    public TMP_Text ordersText;

    public int unhappyCustomers = 0;

    private bool[] occupiedSeats;
    private Customer[] activeCustomers;

    private string message = "Move near a customer.";

    void Start()
    {
        occupiedSeats = new bool[seats.Length];
        activeCustomers = new Customer[seats.Length];

        unhappyCustomers = 0;

        InvokeRepeating(
            "SpawnCustomer", 2f, spawnInterval
        );
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RegisterNearestOrder();
        }

        UpdateOrdersUI();
    }

    void SpawnCustomer()
    {
        for (int i = 0; i < seats.Length; i++)
        {
            if (!occupiedSeats[i] && seats[i] != null)
            {
                GameObject newCustomer = Instantiate(
                    customerPrefab,
                    spawnPoint.position,
                    Quaternion.identity
                );

                Customer customer =
                    newCustomer.GetComponent<Customer>();

                if (customer == null)
                {
                    Destroy(newCustomer);
                    Debug.LogError(
                        "Customer script is missing!"
                    );
                    return;
                }

                customer.SetSeat(
                    seats[i],
                    i,
                    this,
                    spawnPoint.position
                );

                activeCustomers[i] = customer;
                occupiedSeats[i] = true;

                return;
            }
        }
    }

    public void RegisterNearestOrder()
    {
        if (player == null || activeCustomers == null)
            return;

        Customer nearestCustomer = null;

        float nearestDistance = interactionDistance;

        foreach (Customer customer in activeCustomers)
        {
            if (customer == null ||
                !customer.hasArrived ||
                customer.orderRegistered ||
                customer.isLeaving)
            {
                continue;
            }

            float distance = Vector3.Distance(
                player.position,
                customer.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestCustomer = customer;
            }
        }

        if (nearestCustomer != null)
        {
            nearestCustomer.RegisterOrder();
            message = "Order registered!";
        }
        else
        {
            message = "No new order nearby.";
        }
    }

    void UpdateOrdersUI()
    {
        if (ordersText == null ||
            activeCustomers == null)
            return;

        string text = "ORDERS\n";

        bool hasOrders = false;

        foreach (Customer customer in activeCustomers)
        {
            if (customer != null &&
                customer.orderRegistered &&
                !customer.isLeaving)
            {
                text +=
                    "Table " +
                    (customer.tableIndex + 1) +
                    ": " +
                    customer.foodName +
                    " - " +
                    Mathf.CeilToInt(
                        customer.remainingPatience
                    ) +
                    "s\n";

                hasOrders = true;
            }
        }

        if (!hasOrders)
            text += "No orders\n";

        text += "\nMissed: " + unhappyCustomers;
        text += "\n" + message;

        ordersText.text = text;
    }

    public void FreeSeat(int index)
    {
        if (index >= 0 &&
            index < occupiedSeats.Length)
        {
            occupiedSeats[index] = false;
            activeCustomers[index] = null;
        }
    }

    public void ReportUnhappyCustomer()
    {
        unhappyCustomers++;

        message = "A customer left unhappy.";
    }
}
