
using UnityEngine;

// Displays the artwork information panel when the visitor approaches.
public class PanneauInfo : MonoBehaviour
{
    [SerializeField] private GameObject panneau;
    [SerializeField] private float distanceAffichage = 3.5f;

    private Transform tete;

    void Start()
    {
        tete = Camera.main.transform;
        panneau.SetActive(false);
    }

    void Update()
    {
        float d = Vector3.Distance(tete.position, transform.position);
        bool proche = d < distanceAffichage;

        if (panneau.activeSelf != proche)
            panneau.SetActive(proche);

        if (proche)
        {
            Vector3 dir = panneau.transform.position - tete.position;
            dir.y = 0;
            panneau.transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
