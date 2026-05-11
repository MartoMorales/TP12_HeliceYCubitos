using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelixRotation : MonoBehaviour
{
        public float rotspeed = 1f;
        private GameObject helix;
    // Start is called before the first frame update
    void Start()
    {
    helix = GameObject.FindWithTag("Helix");
    }

   void Update(){
    helix.transform.Rotate(0,rotspeed,0);
}
   void OnCollisionEnter(Collision col)
   {
    if(col.gameObject.CompareTag("Player"))
    {
        Destroy(col.gameObject);
    } else if(col.gameObject.CompareTag("Invisible"))
    {
        rotspeed++;
        Debug.Log("Se aumentó la velocidad a "+rotspeed);
    }
   }
}