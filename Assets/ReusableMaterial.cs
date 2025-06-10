using UnityEngine;
using UnityEngine.UI;

public abstract class ReusableMaterial : MonoBehaviour
{
    protected Image image;
    protected Material instantiatedMaterial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        image = GetComponent<Image>();
        if(image == null || image.material == null)
        {
            Debug.LogError("Renderer component or material not found on this GameObject.");
            return;
        }
        
        instantiatedMaterial = Instantiate(image.material);
        image.material = instantiatedMaterial;
    }
}
