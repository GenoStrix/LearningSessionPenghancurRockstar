using UnityEngine;

public class Item : Interactable 
{
    public int pointValue = 10;

    public override void Interact()
    {
        if (interactUI != null)
        {
            interactUI.SetActive(false);
        }
        
        ScoreManager.instance.AddScore(pointValue);
        
        Debug.Log("POin bertambah: " + pointValue );

        Destroy(gameObject);
    }
}