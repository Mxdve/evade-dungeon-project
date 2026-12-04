
using System.Collections;
using UnityEngine;
using Unity.AI.Navigation;

public class RuntimeNavMeshBuilder : MonoBehaviour
{
    private NavMeshSurface surface;

    public TemplateRoomFiller templateRoomFiller;

    public bool NavMeshReady { get; private set; }

    private IEnumerator Start()
    {
        surface = GetComponent<NavMeshSurface>();

        if (surface == null)
        {
            Debug.LogError("No NavMeshSurface found!");
            yield break;
        }

        yield return BuildNavMesh();
    }

    public IEnumerator BuildNavMesh()
    {
        NavMeshReady = false;

        while (!templateRoomFiller.GenerationComplete)
        {
            yield return null;
        }

        // Wait for destroyed placeholders to disappear.
        yield return null;

        Debug.Log("Starting NavMesh build...");

        surface.BuildNavMesh();

        NavMeshReady = true;

        Debug.Log("Runtime NavMesh build finished.");
    }
}
