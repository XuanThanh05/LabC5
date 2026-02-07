using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogOnTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log("Trigger detected with " + other.gameObject.name);
        }
}
