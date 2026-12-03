
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class CafeteriaPortalSequence : MonoBehaviour
{
    [Header("Portal")]
    public GameObject portal;
    public Transform portalSpawnPoint;

    [Header("Portal Cutscene")]
    public GameObject cutsceneCanvas;
    public VideoPlayer videoPlayer;

    public AudioSource portalAudioSource;
    public PortalEndingManager portalEndingManager;

    [Header("Table")]
    public CafeteriaTableLaunch table;

    [Header("Animation Settings")]
    public float emergenceDistance = 3f;
    public float emergenceDuration = 2f;
    public float tableLaunchAt = 0.5f;

    public IEnumerator EmergePortal()
    {
        Debug.Log("=== PORTAL SEQUENCE STARTED ===");

        if (portal == null)
        {
            Debug.LogError("Portal prefab is missing!");
            yield break;
        }

        // Find the cutscene Canvas, even if it is inactive.
        if (cutsceneCanvas == null)
        {
            foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (obj.name == "PortalCutsceneCanvas" &&
                    obj.scene.IsValid())
                {
                    cutsceneCanvas = obj;
                    break;
                }
            }
        }

        // Find the VideoPlayer, even if its GameObject is inactive.
        if (videoPlayer == null)
        {
            foreach (VideoPlayer player in Resources.FindObjectsOfTypeAll<VideoPlayer>())
            {
                if (player.gameObject.name == "PortalVideoPlayer" &&
                    player.gameObject.scene.IsValid())
                {
                    videoPlayer = player;
                    break;
                }
            }
        }

        // Find the dedicated portal audio source.
        if (portalAudioSource == null)
        {
            GameObject audioObject = GameObject.Find("PortalCutsceneAudio");

            if (audioObject != null)
            {
                portalAudioSource = audioObject.GetComponent<AudioSource>();
            }
        }

        if (portalAudioSource != null)
        {
            portalAudioSource.ignoreListenerPause = true;
        }
        else
        {
            Debug.LogError("PortalCutsceneAudio could not be found!");
        }

        // Make sure both references were found.
        if (cutsceneCanvas == null || videoPlayer == null)
        {
            Debug.LogError("Could not find PortalCutsceneCanvas or PortalVideoPlayer!");
            yield break;
        }

        portal.SetActive(true);

        PortalEntrySequence entrySequence =
            portal.GetComponent<PortalEntrySequence>();

        if (entrySequence == null)
        {
            Debug.LogError("PortalEntrySequence component not found!");
            yield break;
        }

        entrySequence.cutsceneCanvas = cutsceneCanvas;
        entrySequence.videoPlayer = videoPlayer;
        entrySequence.portalEndingManager =
            FindFirstObjectByType<PortalEndingManager>();

        Debug.Log("Portal cutscene references assigned successfully!");

        Vector3 finalPosition = portalSpawnPoint.position;
        Vector3 startPosition =
            finalPosition - portalSpawnPoint.up * emergenceDistance;

        portal.transform.position = startPosition;

        float elapsed = 0f;
        bool tableLaunched = false;

        while (elapsed < emergenceDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / emergenceDuration
            );

            portal.transform.position = Vector3.Lerp(
                startPosition,
                finalPosition,
                progress
            );

            Debug.Log("Portal position: " + portal.transform.position);

            if (!tableLaunched && progress >= tableLaunchAt)
            {
                table.LaunchTable();
                tableLaunched = true;
            }

            yield return null;
        }

        portal.transform.position = finalPosition;
    }
}
