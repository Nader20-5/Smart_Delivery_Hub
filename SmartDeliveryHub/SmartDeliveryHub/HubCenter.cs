using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SmartDeliveryHub
{
    internal class HubCenter : IEnumerable<Shipment>
    {
        private sealed record ShipmentUndoSnapshot(string TrackingId, ShipmentStatus PreviousStatus);

        private readonly StorageManagement<string, Shipment> _storage = new();
        private readonly Queue<Shipment> _dispatchQueue = new();
        private readonly Stack<ShipmentUndoSnapshot> _undoStack = new();

        public event EventHandler<ShipmentStatusEventArgs>? ShipmentStatusChanged;

        public int TotalShipments => _storage.Count;
        public int QueuedForDispatch => _dispatchQueue.Count;
        public int CanUndoCount => _undoStack.Count;

        public Shipment this[string trackingId]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingId))
                    throw new ArgumentException("Tracking ID cannot be empty.", nameof(trackingId));

                var shipment = _storage.Search(trackingId);
                if (shipment is null)
                    throw new KeyNotFoundException($"Shipment '{trackingId}' was not found.");

                return shipment;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(trackingId))
                    throw new ArgumentException("Tracking ID cannot be empty.", nameof(trackingId));

                ArgumentNullException.ThrowIfNull(value);
                value.TrackingId = trackingId;
                RegisterShipment(value);
            }
        }

        public void RegisterShipment(Shipment shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);

            if (string.IsNullOrWhiteSpace(shipment.TrackingId))
                throw new ArgumentException("Shipment TrackingId cannot be empty.", nameof(shipment));

            if (_storage.Search(shipment.TrackingId) is not null)
                throw new InvalidOperationException($"Shipment '{shipment.TrackingId}' is already registered.");

            _storage.Add(shipment.TrackingId, shipment);
            _dispatchQueue.Enqueue(shipment); // bnd5l kol shipment el dispatchqueue
        }

        public Shipment? DispatchNext()
        {
            while (_dispatchQueue.Count > 0)
            {
                var next = _dispatchQueue.Dequeue();
                var current = _storage.Search(next.TrackingId);

                if (current is not null && current.Status == ShipmentStatus.Pending)
                {
                    ChangeShipmentStatus(current.TrackingId, ShipmentStatus.Dispatched);
                    return current;
                }
            }

            return null;
        }

        public void ChangeShipmentStatus(string trackingId, ShipmentStatus newStatus)
        {
            var shipment = this[trackingId];
            var previousStatus = shipment.Status;

            if (previousStatus == newStatus)
                return;

            switch (newStatus)
            {
                case ShipmentStatus.Dispatched:
                    shipment.Dispatch();
                    break;
                case ShipmentStatus.Delivered:
                    shipment.MarkDelivered();
                    break;
                case ShipmentStatus.Cancelled:
                    shipment.Cancel();
                    break;
                default:
                    throw new InvalidOperationException($"Cannot transition shipment to {newStatus} via ChangeShipmentStatus.");
            }

            _undoStack.Push(new ShipmentUndoSnapshot(shipment.TrackingId, previousStatus));

            OnShipmentStatusChanged(new ShipmentStatusEventArgs(
                shipment.TrackingId,
                shipment.CustomerName,
                shipment.Status,
                DateTime.UtcNow
            ));
        }

        public bool TryUndoLastStatusChange(out string? message)
        {
            if (_undoStack.Count == 0)
            {
                message = "Nothing to undo.";
                return false;
            }

            var last = _undoStack.Peek();
            var shipment = _storage.Search(last.TrackingId);

            if (shipment is null)
            {
                _undoStack.Pop();
                message = "Shipment no longer exists.";
                return false;
            }

            message = $"Last recorded transition for '{last.TrackingId}' was from {last.PreviousStatus} to {shipment.Status}, which cannot be reverted under current Shipment rules.";
            return false;
        }

        public IEnumerable<Shipment> FindShipments(Func<Shipment, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return _storage.GetAll().Values.Where(predicate);
        }

        public void ForEachShipment(Action<Shipment> action)
        {
            ArgumentNullException.ThrowIfNull(action);
            foreach (var shipment in _storage.GetAll().Values)
            {
                action(shipment);
            }
        }

        public IEnumerator<Shipment> GetEnumerator() => _storage.GetAll().Values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        protected virtual void OnShipmentStatusChanged(ShipmentStatusEventArgs e)
        {
            ShipmentStatusChanged?.Invoke(this, e);
        }
    }
}