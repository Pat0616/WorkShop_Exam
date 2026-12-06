using System;
using UnityEngine;

public class DeviceIdentity : MonoBehaviour
{
    private const string DeviceIdKey = "API_DEVICE_ID";

    public string DeviceId { get; private set; }


    private void Awake()
    {
        InitializeDeviceId();
    }


    private void InitializeDeviceId()
    {
        if (PlayerPrefs.HasKey(DeviceIdKey))
        {
            DeviceId =
                PlayerPrefs.GetString(DeviceIdKey);
        }
        else
        {
            DeviceId =
                Guid.NewGuid().ToString();

            PlayerPrefs.SetString(
                DeviceIdKey,
                DeviceId
            );

            PlayerPrefs.Save();
        }

        Debug.Log(
            "API Device ID: " +
            DeviceId
        );
    }
}