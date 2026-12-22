
using UnityEngine;

public class PorteAuto : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float angleOuvert = -90f;
    [SerializeField] private float distance = 3.5f;
    [SerializeField] private float vitesse = 120f;

    [Header("Visitor Camera")]
    [SerializeField] private Transform tete;

    private Quaternion rotationFermee;
    private Quaternion rotationOuverte;

    private void Start()
    {
        // Find the visitor camera automatically.
        if (tete == null && Camera.main != null)
        {
            tete = Camera.main.transform;
        }

        // Save the original and open rotations.
        rotationFermee = transform.localRotation;

        rotationOuverte = rotationFermee *
            Quaternion.Euler(0f, angleOuvert, 0f);
    }

    private void Update()
    {
        // Try to find the camera if it was not available at Start.
        if (tete == null)
        {
            if (Camera.main == null)
                return;

            tete = Camera.main.transform;
        }

        // Check the distance between the visitor and the door.
        float distanceVisiteur = Vector3.Distance(
            tete.position,
            transform.position
        );

        bool visiteurProche = distanceVisiteur <= distance;

        // Open or close the door smoothly.
        Quaternion rotationCible = visiteurProche
            ? rotationOuverte
            : rotationFermee;

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            rotationCible,
            vitesse * Time.deltaTime
        );
    }
}
