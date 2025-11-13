using System.Collections.Generic;
using UnityEngine;
using ASControllerSDK;
using Assets.ASControllerAPIs;
public class CarAromaManager : MonoBehaviour
{
    readonly AromaShooterControllerUSB ASController = AromaShooterControllerUSB.SharedInstance;
    readonly AromaShooterControllerAPI controller = new AromaShooterControllerAPI("ASN2A00650");

    const int Intensity = 75;

    private void Start()
    {
        ASController.ScanAndConnect();
        //controller.GetFirmware();
    }
    private void Update()
    {
        List<string> connectedAromaShooters = ASController.getConnectedDevices();
        //connectedAromaShooters.ForEach(x => Debug.Log(x));
    }
    // Pattern 1: (AS1, AS2) cartridge 1
    public void Diffuse1()
    {
        //Debug.Log("Diffuse1");
        //ASController.DiffuseAll(3000, new int[] { 1 }, true);
        AromaPort port1 = new AromaPort();
        port1.intensity = Intensity;
        port1.number = 1;
        ASController.DiffuseAll(3000, new List<AromaPort> { port1 }, 100, 50);
    }
    // Pattern 2: (AS1, AS2) cartridges 2, 3, 4
    public void Diffuse2()
    {
        AromaPort port2 = new AromaPort();
        port2.intensity = Intensity;
        port2.number = 2;
        ASController.DiffuseAll(3000, new List<AromaPort> { port2 }, 100, 50);
    }
    // Pattern 3: (AS1, AS2) cartridges 5, 6
    public void Diffuse3()
    {
        AromaPort port3 = new AromaPort();
        port3.intensity = Intensity;
        port3.number = 3;
        ASController.DiffuseAll(3000, new List<AromaPort> { port3 }, 100, 50);
    }
    // Pattern 4: (AS2) cartridge 1 - 50%
    public void Diffuse4()
    {
        AromaPort port4 = new AromaPort();
        port4.intensity = Intensity;
        port4.number = 4;
        ASController.DiffuseAll(3000, new List<AromaPort> { port4 }, 100, 50);
    }
    // Pattern 5: (AS2) cartridges 2 - 90%; 3 - 60%
    public void Diffuse5()
    {
        AromaPort port5 = new AromaPort();
        port5.intensity = Intensity;
        port5.number = 5;
        ASController.DiffuseAll(3000, new List<AromaPort> { port5 }, 100, 50);
    }
    // Pattern 6: (AS2) cartridges 4 - 100%; 5 - 50%, 6 - 50%
    public void Diffuse6()
    {
        AromaPort port6 = new AromaPort();
        port6.intensity = Intensity;
        port6.number = 6;
        ASController.DiffuseAll(3000, new List<AromaPort> { port6 }, 100, 50);
    }
    public void DiffuseApi()
    {
        controller.Diffuse(new int[] { 2 }, new int[] { 100 }, new int[] { 1000 });
    }

    public void AromaSpread(Collider other)
    {
        if (other.CompareTag("AromaTrap1"))
        {
            Diffuse1();
        }
        else if (other.CompareTag("AromaTrap2"))
        {
            Diffuse2();
        }
        else if (other.CompareTag("AromaTrap3"))
        {
            Diffuse3();
        }
    }
}
