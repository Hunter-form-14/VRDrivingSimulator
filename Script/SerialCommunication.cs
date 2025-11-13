using System;
using System.IO.Ports;
using UnityEngine;

public class SerialCommunication : MonoBehaviour
{
    SerialPort serialPort;

    void Start()
    {
        try
        {
            serialPort = new SerialPort("COM9", 9600);
            serialPort.Open();
            Debug.Log("Serial port opened: " + serialPort.IsOpen);
        }
        catch (Exception e)
        {
            Debug.LogError("Error opening serial port: " + e.Message);
        }
    }

    public void SerialSend(float speed)
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Write(speed.ToString());
            Debug.Log("Sent: " + speed.ToString());
        }
        else
        {
            // Debug.LogWarning("Serial port not open");
        }
    }

    void OnApplicationQuit()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
            Debug.Log("Serial port closed");
        }
    }
}
