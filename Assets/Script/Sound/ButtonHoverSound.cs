using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverSound : MonoBehaviour, IPointerEnterHandler
{
    public AudioSource audioSource;
    public AudioClip hoverSound;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // ไม่เล่นเสียงถ้าปุ่มถูก Disable
        if (!GetComponent<Button>().interactable)
            return;

        audioSource.PlayOneShot(hoverSound);
    }
}