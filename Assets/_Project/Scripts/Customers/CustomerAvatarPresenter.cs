// Placeholder visuals: shows a customer stand-in at the window while they're being served.
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Customers
{
    public class CustomerAvatarPresenter : MonoBehaviour
    {
        [SerializeField] private Transform standPoint;
        [SerializeField] private GameObject customerPrefab;

        // NOTE: Spawned once and toggled (a tiny object pool) – only one customer is ever visible.
        private GameObject _avatar;

        private void Awake()
        {
            if (!customerPrefab)
                return;
            Transform point = standPoint ? standPoint : transform;
            _avatar = Instantiate(customerPrefab, point.position, point.rotation, point);
            _avatar.SetActive(false);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.AddListener(HandleCustomerArrived);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        private void OnDisable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnCustomerArrived.RemoveListener(HandleCustomerArrived);
            relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
        }

        private void HandleCustomerArrived(CustomerData customer) => SetVisible(true);
        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason) => SetVisible(false);

        private void SetVisible(bool isVisible)
        {
            if (_avatar)
                _avatar.SetActive(isVisible);
        }
    }
}