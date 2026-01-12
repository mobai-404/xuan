using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tanfancheck : MonoBehaviour
{
    public string[] directionStrings = new string[] { "up", "down", "left", "right" };
    public string nowtan;
    public string nowattack;
    public PlayerHealth health;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (nowtan == nowattack)
        {
            health.tanfan = true;

        }
        else { health.tanfan = false; }
    }
}
