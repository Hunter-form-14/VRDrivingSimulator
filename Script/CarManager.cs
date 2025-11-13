using System;
using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor; //このホイールがエンジンにアタッチされているかどうか
    public bool steering; // このホイールがハンドルの角度を反映しているかどうか
}

public class CarManager : MonoBehaviour
{
    public List<AxleInfo> axleInfos; // 個々の車軸の情報
    public float maxMotorTorque; //ホイールに適用可能な最大トルク
    public float maxSteeringAngle; // 適用可能な最大ハンドル角度

    public WheelCollider wheelFL;
    public WheelCollider wheelFR;
    public WheelCollider wheelBL;
    public WheelCollider wheelBR;

    public Transform wheelFLTrans;
    public Transform wheelFRTrans;
    public Transform wheelBLTrans;
    public Transform wheelBRTrans;

    private InputDevice controller;

    [SerializeField] GameObject handleObj;
    [SerializeField] GameObject accelObj;
    [SerializeField] GameObject brakeObj;
    [SerializeField] GameObject speedPointerObj;

    AudioSource audioSource;
    Rigidbody rb;

    void Start()
    {
        // Application.targetFrameRate = 60;

        controller = InputSystem.GetDevice<InputDevice>("XRController");

        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //wheelcolliderの回転速度に合わせてタイヤモデルを回転させる
        wheelFLTrans.Rotate(wheelFL.rpm / 60 * 360 * Time.deltaTime, 0, 0);
        wheelFRTrans.Rotate(wheelFR.rpm / 60 * 360 * Time.deltaTime, 0, 0);
        wheelBLTrans.Rotate(wheelBL.rpm / 60 * 360 * Time.deltaTime, 0, 0);
        wheelBRTrans.Rotate(wheelBR.rpm / 60 * 360 * Time.deltaTime, 0, 0);

        //wheelcolliderの角度に合わせてタイヤモデルを回転する（フロントのみ）
        wheelFLTrans.localEulerAngles = new Vector3(wheelFLTrans.localEulerAngles.x, wheelFL.steerAngle - wheelFLTrans.localEulerAngles.z, wheelFLTrans.localEulerAngles.z);
        wheelFRTrans.localEulerAngles = new Vector3(wheelFRTrans.localEulerAngles.x, wheelFR.steerAngle - wheelFRTrans.localEulerAngles.z, wheelFRTrans.localEulerAngles.z);
    }

    public void FixedUpdate()
    {
        // コントローラーの入力を取得
        var VecX = Input.GetAxis("Horizontal");
        var VecY = Input.GetAxis("Accelerator") + Input.GetAxis("Brake");

        Vector2 movementInput = new Vector2(VecX, VecY);

        float motor = maxMotorTorque * movementInput.y;
        float steering = maxSteeringAngle * movementInput.x;

        foreach (AxleInfo axleInfo in axleInfos)
        {
            if (axleInfo.steering)
            {
                axleInfo.leftWheel.steerAngle = steering;
                axleInfo.rightWheel.steerAngle = steering;
            }
            if (axleInfo.motor)
            {
                axleInfo.leftWheel.motorTorque = motor;
                axleInfo.rightWheel.motorTorque = motor;
            }
        }

        // change engine pitch
        audioSource.pitch = 1f + VecY * 0.5f;
        audioSource.volume = 0.75f + VecY * 0.25f;

        handleObj.transform.localEulerAngles = new Vector3(0f, 0f, VecX * -90);
        accelObj.transform.localEulerAngles = new Vector3(Input.GetAxis("Accelerator") * 15f, 0f, 0f);
        brakeObj.transform.localEulerAngles = new Vector3(Input.GetAxis("Brake") * -15f, 0f, 0f);
        speedPointerObj.transform.localEulerAngles = new Vector3(0f, rb.velocity.magnitude*10f, 0f);
    }
}


