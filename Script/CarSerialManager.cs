using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarSerialManager : MonoBehaviour
{
    [SerializeField] GameObject serialCommunicationObj;
    SerialCommunication serialCommunication;

    Rigidbody rb;    
    int serialInterval = 0;

    void Start()
    {
        serialCommunication = serialCommunicationObj.GetComponent<SerialCommunication>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Serial();
    }
    
    void Serial()
    {
        if (serialInterval % 100 == 0)
        {
            serialCommunication.SerialSend(rb.velocity.magnitude*10);
        }
        serialInterval++;
    }
}
