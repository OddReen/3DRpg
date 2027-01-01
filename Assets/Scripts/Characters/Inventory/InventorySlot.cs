using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public int index;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right)
            return;

        Item item = GameManager.instance.player.GetComponent<CharacterBehaviour_Player>().inventory.items[index];
        if (item == null)
            return;

        Debug.Log("Right-clicked " + item.name + " in slot " + index);
    }
}