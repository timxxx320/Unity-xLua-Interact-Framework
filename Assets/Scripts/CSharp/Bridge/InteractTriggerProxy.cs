using System;
using UnityEngine;

//负责Trigger检测，具体逻辑交给lua
public class InteractTriggerProxy : MonoBehaviour
{
    //给策划填的参数
    public int entityId;
    public string interactType;
    public Transform visualRoot;
    public Transform linkedTarget;
    
    private Renderer _visualRenderer;
    private Vector3 _linkedInitialPos;

    private void Awake()
    {
        Transform target = visualRoot != null ? visualRoot : transform;

        _visualRenderer = target.GetComponentInChildren<Renderer>();

        if (linkedTarget != null)
            _linkedInitialPos = linkedTarget.position;
        
        LuaBridge.RegisterInteractProxy(this);
    }

   

    private void OnDestroy()
    {
        LuaBridge.UnregisterInteractProxy(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        LuaBridge.NotifyInteractTrigger(entityId,true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        LuaBridge.NotifyInteractTrigger(entityId,false);
    }

    //给lua调用的方法
    public void SetVisualActive(bool active)
    {
        if (visualRoot != null && visualRoot != transform)
        {
            visualRoot.gameObject.SetActive(active);
        }
        else if (_visualRenderer != null)
        {
            _visualRenderer.enabled = active;
        }
    }

    public void SetVisualColor(float r, float g, float b)
    {
        if (_visualRenderer != null)
            _visualRenderer.material.color = new Color(r, g, b);
    }

    public void SetLinkedTargetOffsetY(float offsetY)
    {
        if (linkedTarget == null) return;

        linkedTarget.position = new Vector3(
            _linkedInitialPos.x,
            _linkedInitialPos.y + offsetY,
            _linkedInitialPos.z
        );
    }
}