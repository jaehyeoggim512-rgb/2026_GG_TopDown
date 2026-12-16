using UnityEngine;
using UnityEngine.InputSystem;

public class LockedObstacle : MonoBehaviour
{
    [Header("Key & Target")]
    public Inventory inventory;
    public Transform player;
    public Key interactKey = Key.E;
    public float interactRange = 2f;

    [Header("Optional Sound")]
    public AudioSource audioSource;
    public AudioClip unlockSound;

    private bool isUnlocked = false;

    void Update()
    {
        if (isUnlocked || player == null || inventory == null || Keyboard.current == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= interactRange && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (inventory.keys > 0)
            {
                inventory.UseKey();
                isUnlocked = true;

                if (audioSource != null && unlockSound != null)
                {
                    audioSource.PlayOneShot(unlockSound);
                }

                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("열쇠가 없습니다!");
            }
        }
    }
}