using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brick : MonoBehaviour, IRestart
{
    public void Restart()
    {
        gameObject.SetActive(true);
    }
}
