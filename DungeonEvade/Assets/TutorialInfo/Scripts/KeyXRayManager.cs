
using UnityEngine;

public class KeyXRayManager : MonoBehaviour
{
    public Material xrayMaterial;

    private bool xrayActive = false;

    public void ActivateXRay()
    {
        xrayActive = true;
        UpdateKeyVisibility();
        Debug.Log("X-ray activated!");
    }

    public void DeactivateXRay()
    {
        xrayActive = false;
        UpdateKeyVisibility();
        Debug.Log("X-ray deactivated!");
    }

    private void UpdateKeyVisibility()
    {
        KeyPickup[] keys = FindObjectsOfType<KeyPickup>();

        foreach (KeyPickup key in keys)
        {
            MeshRenderer[] renderers =
                key.GetComponentsInChildren<MeshRenderer>();

            foreach (MeshRenderer renderer in renderers)
            {
                Material[] materials = renderer.sharedMaterials;

                if (xrayActive)
                {
                    bool alreadyAdded = false;

                    foreach (Material material in materials)
                    {
                        if (material == xrayMaterial)
                            alreadyAdded = true;
                    }

                    if (!alreadyAdded)
                    {
                        Material[] newMaterials =
                            new Material[materials.Length + 1];

                        materials.CopyTo(newMaterials, 0);
                        newMaterials[newMaterials.Length - 1] = xrayMaterial;

                        renderer.sharedMaterials = newMaterials;
                    }
                }
                else
                {
                    System.Collections.Generic.List<Material> newMaterials =
                        new System.Collections.Generic.List<Material>();

                    foreach (Material material in materials)
                    {
                        if (material != xrayMaterial)
                            newMaterials.Add(material);
                    }

                    renderer.sharedMaterials = newMaterials.ToArray();
                }
            }
        }
    }
}
