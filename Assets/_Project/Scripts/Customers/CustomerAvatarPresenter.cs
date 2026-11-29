// Placeholder visuals: shows a customer or inspector stand-in at the window while they're being served.
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerAvatarPresenter : MonoBehaviour
    {
        [SerializeField] private Transform standPoint;
        [SerializeField] private GameObject customerPrefab;
        [SerializeField] private GameObject inspectorPrefab;

        // NOTE: Spawned once and toggled (a tiny object pool) – only one visitor is ever visible.
        private GameObject _customerAvatar;
        private GameObject _inspectorAvatar;

        private void Awake()
        {
            _customerAvatar = Spawn(customerPrefab);
            _inspectorAvatar = Spawn(inspectorPrefab);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.AddListener(HandleCustomerArrived);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
            relay.OnInspectorArrived.AddListener(HandleInspectorArrived);
            relay.OnInspectionCompleted.AddListener(HideAll);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.RemoveListener(HandleCustomerArrived);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
            relay.OnInspectorArrived.RemoveListener(HandleInspectorArrived);
            relay.OnInspectionCompleted.RemoveListener(HideAll);
        }

        private GameObject Spawn(GameObject prefab)
        {
            if (!prefab)
                return null;
            Transform point = standPoint ? standPoint : transform;
            GameObject avatar = Instantiate(prefab, point.position, point.rotation, point);
            avatar.SetActive(false);
            return avatar;
        }

        private void HandleCustomerArrived(CustomerData customer) => Show(_customerAvatar);
        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason) => HideAll();
        private void HandleInspectorArrived() => Show(_inspectorAvatar);

        private void Show(GameObject avatar)
        {
            HideAll();
            if (avatar)
                avatar.SetActive(true);
        }

        private void HideAll()
        {
            if (_customerAvatar)
                _customerAvatar.SetActive(false);
            if (_inspectorAvatar)
                _inspectorAvatar.SetActive(false);
        }
    }
}