using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractablesManager : MonoBehaviour
{
    [SerializeField] Camera targetCamera;
    Camera _mainCamera;

    [SerializeField] private List<Transform> interactables;
    public List<Transform> Interactables
    {
        get => interactables;
    }

    public static Action<Transform> AddToInteractablesEvent;
    public static Action<Transform> RemoveFromInteractablesEvent;

    private void Awake()
    {
        AddToInteractablesEvent += AddToListOfInteractables;
        RemoveFromInteractablesEvent += RemoveFromListOfInteractables;
    }

    private void AddToListOfInteractables(Transform transformToAddToList)
    {
        interactables.Add(transformToAddToList);
    }
    

    private void RemoveFromListOfInteractables(Transform transformToRemoveFromList)
    {
        interactables.Remove(transformToRemoveFromList);
    }
    
    void Start()
    {
        if (targetCamera != null)
        {
            _mainCamera = targetCamera;
        }  

        AllChildrenWorldToScreenPoint();
    }

    private void AllChildrenWorldToScreenPoint()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            transform.GetChild(i).position = _mainCamera.WorldToScreenPoint(transform.GetChild(i).position);

            transform.GetChild(i).localScale = Vector3.one *100;
        }
    }
}
