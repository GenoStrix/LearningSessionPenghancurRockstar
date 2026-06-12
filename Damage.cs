using UnityEngine;
using System.Collections;

public class Damage : MonoBehaviour {

  

    void OnTriggerEnter (Collider col) {      
        if (col.gameObject.CompareTag("Obstacle")) {
            print("Baku sontong deng hantu");
        }
    } 

    void OnCollisionEnter (Collision col) { 
        if (col.gameObject.CompareTag("Obstacle")) {
            print("Batabrak");
        }
    } 
}