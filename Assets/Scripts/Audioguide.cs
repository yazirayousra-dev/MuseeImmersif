using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable), typeof(AudioSource))]
public class Audioguide : MonoBehaviour
{
    private AudioSource source;
    private XRSimpleInteractable bouton;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        bouton = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        bouton.selectEntered.AddListener(Basculer);
    }

    void OnDisable()
    {
        bouton.selectEntered.RemoveListener(Basculer);
    }

    private void Basculer(SelectEnterEventArgs args)
    {
        if (source.isPlaying)
            source.Stop();
        else
            source.Play();
    }
}