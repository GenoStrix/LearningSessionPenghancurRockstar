using UnityEngine;

public class ItemDestroyOnInteract : Interactable 
{
    [Header("Destroy Settings")]
    [Tooltip("Jika dicentang, objek langsung hancur. Jika tidak, objek hanya mati komponennya.")]
    public bool destroyCompletely = true;

    public override void Interact()
    {
        base.Interact();

        if (interactUI != null)
        {
            interactUI.SetActive(false);
        }

        if (destroyCompletely)
        {
            Destroy(gameObject);
        }
        else
        {
            GetComponent<MeshRenderer>().enabled = false;
            this.enabled = false;
        }

        Debug.Log(gameObject.name + " telah diambil dan dihancurkan!");
    }
}