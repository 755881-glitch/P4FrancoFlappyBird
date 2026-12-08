using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Column : MonoBehaviour
{
    private void OnCollisonEnter2D (Collider2D other)
    {
        if (other.GetComponent<bird>() != null)
        {
            gamecontrol.instance.BirdScored();
        }
    }
}
