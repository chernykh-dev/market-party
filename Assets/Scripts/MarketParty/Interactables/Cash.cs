using System.Collections.Generic;
using System.Linq;
using MarketParty.Characters;
using MarketParty.Characters.Customers;
using MarketParty.Characters.Players;
using MarketParty.Characters.Players.Pickables;
using MarketParty.Managers;
using UnityEngine;

namespace MarketParty.Interactables
{
    public class Cash : MonoBehaviour, ILongInteractable
    {
        [field: SerializeField]
        public float TimeForInteract { get; set; } = 0.5f;

        private CustomerQueuePoint _customersEnterPoint;

        private Queue<Customer> _customers = new Queue<Customer>();

        private void Awake()
        {
            _customersEnterPoint = GetComponentInChildren<CustomerQueuePoint>();
        }

        public CustomerQueuePoint QueuePositionForCustomer(Customer customer)
        {
            if (_customers.Count == 0)
            {
                AddCustomer(customer);
                return Instantiate(_customersEnterPoint, _customersEnterPoint.transform.position, Quaternion.identity);
            }

            var lastCustomerQueuePoint = Instantiate(_customersEnterPoint,
                _customersEnterPoint.transform.position - Vector3.right * _customers.Count * 0.5f, Quaternion.identity);

            AddCustomer(customer);

            return lastCustomerQueuePoint;
        }

        public void AddCustomer(Customer customer)
        {
            _customers.Enqueue(customer);
        }

        public bool LongInteract(PlayerHands playerHands)
        {
            if (playerHands.CurrentPickable is not EmptyHands)
                return false;

            if (LevelManager.Instance.IsFinished || _customers.Count == 0 || !_customers.Peek().IsReadyForCheckout)
                return false;

            var customer = _customers.Dequeue();
            customer.ServeCustomer();

            LevelManager.Instance.AddReceivedExperience(20);
            LevelManager.Instance.ServeCustomer(customer);
            RepositionQueue();

            return true;
        }

        public void RemoveCustomer(Customer customer)
        {
            var remainingCustomers = _customers.ToList();
            if (!remainingCustomers.Remove(customer))
                return;

            _customers = new Queue<Customer>(remainingCustomers);
            LevelManager.Instance.FailCustomer(customer);
            RepositionQueue();
        }

        private void RepositionQueue()
        {
            var index = 0;
            foreach (var customer in _customers)
            {
                var position = _customersEnterPoint.transform.position - Vector3.right * index * 0.5f;
                customer.MoveInQueue(Instantiate(_customersEnterPoint, position, Quaternion.identity));
                index++;
            }
        }
    }
}
