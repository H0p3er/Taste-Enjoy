
using System.Collections;
using UnityEngine;


public abstract class PickableSystem : MonoBehaviour, IPickable
{
    #region References

    [SerializeField] protected PickableData _pickupData;
    [SerializeField] protected Collider _collider;
    [SerializeField] protected Vector3 _placePosition = Vector3.up;

    [SerializeField] protected IPlaceable _placeable;


    private void Awake()
    {
/*        if (TryGetComponent(out Rigidbody rb)) _rb = rb;*/
        
        _collider = gameObject.GetOrAddComponent<Collider>();


    }
    #endregion

    #region IPickable Implementation
    public GameObject Instance => gameObject;

    /*    public void Pickup(Transform targetTransform)
        {
            _rb.isKinematic = true;
            _collider.isTrigger = true;
            Vector3 target = targetTransform != null ? targetTransform.position : transform.position;

            StartCoroutine(MoveToPosition(target, moveDuration));

            transform.SetParent(targetTransform,false);

            transform.localRotation = Quaternion.identity;

            transform.localPosition = Vector3.zero;
        }*/
    /*
        public void Pickup(Transform targetTransform)
        {
            Debug.Log("Picked Up");
            gameObject.tag = "Inventory Item";
            *//*   spriteRenderer.sprite = inventorySprite;*/
    /*        InventorySystem.instance.AddItem(this);*//*
    // mở 1 trong 2 cái dưới khi chạy chính thức
    gameObject.SetActive(false);
    // Destroy(gameObject);
}*/


    public float moveDuration = 0.25f; // Thời gian di chuyển


    public virtual void OnPickup()
    {
        if (_placeable != null) {
            _placeable.OnPlace<IInteractable>(null);
            _placeable = null;

        }
        _collider.enabled = false;

        /*        transform.localRotation = Quaternion.identity;
                if (gameObject.transform == null)
                {
                    transform.SetParent(null, true);

                    StartCoroutine(MoveToPosition(position + offset, moveDuration));
                }
                else
                {
                    transform.SetParent(gameObject.transform, true);

                    StartCoroutine(MoveToPosition(gameObject.transform.position + offset, moveDuration));

                }
                _collider.isTrigger = false;*/
    }

    public virtual void Place(IPlaceable placeable)
    {
        if (_placeable != null) {
            _placeable = placeable;
            if (gameObject.TryGetComponent(out IInteractable interactable)) placeable.OnPlace(interactable);
        }

        _collider.enabled = true;
    }

    public bool TryGetValue(out PickableData data)
    {
        data = _pickupData;
        return true;
    }

    public void TrySetValue(in PickableData data)
    {
        _pickupData = data;
    }

    #endregion

    IEnumerator MoveToPosition(Vector3 target, float duration)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(start, target, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = target; // Đảm bảo vị trí chính xác sau khi hoàn tất
    }

}
