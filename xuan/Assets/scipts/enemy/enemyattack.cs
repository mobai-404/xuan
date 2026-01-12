using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyattack : MonoBehaviour
{
    public MeshCollider MeshCollider;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   public void weapons()
    {
        if (MeshCollider.enabled == true)
        {
            MeshCollider.enabled = false;


        }
        else
        {
            MeshCollider.enabled = true;
        }
    }
}
