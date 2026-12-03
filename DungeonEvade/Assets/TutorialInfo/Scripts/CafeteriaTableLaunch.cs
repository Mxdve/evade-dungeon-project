
using UnityEngine;
using Unity.Cinemachine;

public class CafeteriaTableLaunch : MonoBehaviour
{
    public float launchForce = 1000f;

    [Header("Sound Effects")]
    public AudioClip launchSound;
    public AudioClip ceilingImpactSound;
    private AudioSource audioSource;

    private Rigidbody tableRigidbody;
    private bool hasLaunched = false;
    private PortalTableAudio tableAudio;
    private CameraShake cameraShake;
    private CinemachineImpulseSource impulseSource;

    private void Start()
    {
        tableRigidbody = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        tableAudio = FindObjectOfType<PortalTableAudio>();
        cameraShake = FindObjectOfType<CameraShake>();
        impulseSource = GetComponent<CinemachineImpulseSource>();

        tableRigidbody.isKinematic = true;
    }

    public void LaunchTable()
    {
        if (tableAudio != null)
        {
            tableAudio.PlaySound(launchSound);
        }

        if (hasLaunched) return;

        hasLaunched = true;

        tableRigidbody.isKinematic = false;

        tableRigidbody.AddForce(
            Vector3.up * launchForce,
            ForceMode.Impulse
        );

        Debug.Log("CAFETERIA TABLE LAUNCHED! Called by: " +
        gameObject.name + " at " + Time.time);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Table collided with: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Ceiling"))
        {
            Debug.Log("TABLE HIT THE CEILING!");

            if (impulseSource != null)
            {
                impulseSource.GenerateImpulse();
            }

            if (tableAudio != null)
            {
                tableAudio.PlaySound(ceilingImpactSound);
            }

            Destroy(gameObject);
        }
    }

    public void SetTablePhysics(bool enabled)
    {
        if (tableRigidbody != null)
        {
            tableRigidbody.isKinematic = !enabled;
        }
    }
}
