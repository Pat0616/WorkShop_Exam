using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamFollow : MonoBehaviour
{
    [SerializeField] private float _heightOffSet = 1f;
    public Transform target;

    void Start()
    {
        if (target == null)
        {
            Debug.Log("Target is not assigned. Please assign a target Transform in the inspector.");
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = target.position + new Vector3(0f, _heightOffSet, 0f);
    }
}
