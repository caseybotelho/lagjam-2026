using System;
using UnityEngine;
using UnityEngine.Playables;

public class ActTwoCinematicDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector OnClickProfA2Cine1;
    [SerializeField] private PlayableDirector OnClickDetectA2Cine1;
    [SerializeField] private PlayableDirector OnClickPuntherA2Cine1;
    [SerializeField] private PlayableDirector OnClickLimaA2Cine1;
    [SerializeField] private PlayableDirector OnClickPapaA2Cine1;
    [SerializeField] private PlayableDirector OnClickBlueA2Cine1;
    [SerializeField] private PlayableDirector OnClickRoyalA2Cine1;
    [SerializeField] private PlayableDirector OnClickVenessaA2Cine1;
    [SerializeField] private PlayableDirector OnClickCostumesA2Cine1;
    [SerializeField] private PlayableDirector OnClickMarionetteA2Cine1;
    [SerializeField] private PlayableDirector OnClickTrashA2Cine1;
    [SerializeField] private PlayableDirector OnClickVaseA2Cine1;
    [SerializeField] private PlayableDirector OnClickMikeA2Cine1;
    [SerializeField] private PlayableDirector OnClickBloodA2Cine1;

    void Start()
    {
        SubscribeToStoryEvents();
    }

    private void SubscribeToStoryEvents()
    {
        //CHARACTERS

        //professor
        InteractableProfessorA2.OnClickProfA2Cine1 += PlayProfA2Cine1;

        //limabear
        InteractableLimabearA2.OnClickLimaA2Cine1 += PlayLimaA2Cine1;

        //papa
        InteractablePapaA2.OnClickPapaA2Cine1 += PlayPapaA2Cine1;

        //blueberry
        InteractableBlueberryA2.OnClickBlueA2Cine1 += PlayBlueA2Cine1;

        //royal
        InteractableRoyalA2.OnClickRoyalA2Cine1 += PlayRoyalA2Cine1;

        //venessa
        InteractableVenessaA2.OnClickVenessaA2Cine1 += PlayVenessaA2Cine1;


        //OBJECTS

        //detective
        InteractableDetectiveA2.OnClickDetectA2Cine1 += PlayDetectA2Cine1;
        //punther
        InteractablePuntherA2.OnClickPuntherA2Cine1 += PlayPuntherA2Cine1;
        //mike bath
        InteractableMikeBathA2.OnClickMikeA2Cine1 += PlayMikeA2Cine1;
        //costumes
        InteractableCostumesA2.OnClickCostumesA2Cine1 += PlayCostumesA2Cine1;
        //marionette
        InteractableMarionetteA2.OnClickMarionetteA2Cine1 += PlayMarionetteA2Cine1;
        //trash
        InteractableTrashA2.OnClickTrashA2Cine1 += PlayTrashA2Cine1;
        //vase
        InteractableVaseA2.OnClickVaseA2Cine1 += PlayVaseA2Cine1;
        //bloody sword
        InteractableBloodySwordA2.OnClickBloodA2Cine1 += PlayBloodA2Cine1;
    }
    

    //CHARACTERS

    // Professor
    private void PlayProfA2Cine1()
    {
        OnClickProfA2Cine1.Play();
        InteractableProfessorA2.OnClickProfA2Cine1 -= PlayProfA2Cine1;
    }

    // Limabear
    private void PlayLimaA2Cine1()
    {
        OnClickLimaA2Cine1.Play();
        InteractableLimabearA2.OnClickLimaA2Cine1 -= PlayLimaA2Cine1;
    }

    // Papa
    private void PlayPapaA2Cine1()
    {
        OnClickPapaA2Cine1.Play();
        InteractablePapaA2.OnClickPapaA2Cine1 -= PlayPapaA2Cine1;
    }

    // Blueberry
    private void PlayBlueA2Cine1()
    {
        OnClickBlueA2Cine1.Play();
        InteractableBlueberryA2.OnClickBlueA2Cine1 -= PlayBlueA2Cine1;
    }

    // Royal
    private void PlayRoyalA2Cine1()
    {
        OnClickRoyalA2Cine1.Play();
        InteractableRoyalA2.OnClickRoyalA2Cine1 -= PlayRoyalA2Cine1;
    }

    // Venessa
    private void PlayVenessaA2Cine1()
    {
        OnClickVenessaA2Cine1.Play();
        InteractableVenessaA2.OnClickVenessaA2Cine1 -= PlayVenessaA2Cine1;
    }

    //OBJECTS

    //Detective
    private void PlayDetectA2Cine1()
    {
        OnClickDetectA2Cine1.Play();
        InteractableDetectiveA2.OnClickDetectA2Cine1 -= PlayDetectA2Cine1;
    }

    //Punther
    private void PlayPuntherA2Cine1()
    {
        OnClickPuntherA2Cine1.Play();
        InteractablePuntherA2.OnClickPuntherA2Cine1 -= PlayPuntherA2Cine1;
    }

    //Mike Bath
    private void PlayMikeA2Cine1()
    {
        OnClickMikeA2Cine1.Play();
        InteractableMikeBathA2.OnClickMikeA2Cine1 -= PlayMikeA2Cine1;
    }

    //Costumes
    private void PlayCostumesA2Cine1()
    {
        OnClickCostumesA2Cine1.Play();
        InteractableCostumesA2.OnClickCostumesA2Cine1 -= PlayCostumesA2Cine1;
    }

    //Marionette
    private void PlayMarionetteA2Cine1()
    {
        OnClickMarionetteA2Cine1.Play();
        InteractableMarionetteA2.OnClickMarionetteA2Cine1 -= PlayMarionetteA2Cine1;
    }

    //Trash
    private void PlayTrashA2Cine1()
    {
        OnClickTrashA2Cine1.Play();
        InteractableTrashA2.OnClickTrashA2Cine1 -= PlayTrashA2Cine1;
    }

    //Vase
    private void PlayVaseA2Cine1()
    {
        OnClickVaseA2Cine1.Play();
        InteractableVaseA2.OnClickVaseA2Cine1 -= PlayVaseA2Cine1;
    }

    //Bloody Sword
    private void PlayBloodA2Cine1()
    {
        OnClickBloodA2Cine1.Play();
        InteractableBloodySwordA2.OnClickBloodA2Cine1 -= PlayBloodA2Cine1;
    }
}
