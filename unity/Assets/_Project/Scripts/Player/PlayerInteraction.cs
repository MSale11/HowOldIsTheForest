using UnityEngine;
using HowOldIsTheForest.Trees;

namespace HowOldIsTheForest.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction")]
        public float interactionRange = 3f;
        public LayerMask interactableMask;
        public Camera playerCamera;

        [Header("References")]
        public PlayerInventory inventory;

        private IInteractable currentInteractable;

        void Update()
        {
            CheckForInteractable();

            if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
            {
                currentInteractable.Interact(this);
            }
        }

        void CheckForInteractable()
        {
            Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactionRange, interactableMask))
            {
                IInteractable interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    currentInteractable = interactable;
                    currentInteractable.OnFocus();
                    return;
                }
            }

            if (currentInteractable != null)
            {
                currentInteractable.OnLoseFocus();
                currentInteractable = null;
            }
        }
    }

    public interface IInteractable
    {
        void Interact(PlayerInteraction player);
        void OnFocus();
        void OnLoseFocus();
    }
}
