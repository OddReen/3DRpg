using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] public CharacterSpawner spawner;

    [SerializeField] public GameObject socialButton;

    [SerializeField] public GameObject destinationHighlight;
    [SerializeField] public GameObject hoverHighlight;
    [SerializeField] public GameObject rotationHighlight;
    [SerializeField] public GameObject interactionOptionsUI;

    [Header("Inventory")]
    public int slotAmount;
    [SerializeField] public GameObject inventoryUI;
    [SerializeField] public Sprite slotSprite;
    [SerializeField] public Color slotSpriteColor;
    [SerializeField] public GridLayoutGroup inventoryGridLayoutUI;
    [SerializeField] public List<GameObject> inventorySlots;
    [SerializeField] public List<GameObject> storedItemsUI;

    [Header("UI")]
    [SerializeField] public Image bloodUI;
    [SerializeField] public Image staminaUI;
    [SerializeField] public Image restUI;
    [SerializeField] public Image foodUI;
    [SerializeField] public Image stressUI;

    [Header("World Objects")]
    [SerializeField] public List<CharacterBehaviour> npcs = new List<CharacterBehaviour>();
    [SerializeField] public List<Wall> walls = new List<Wall>();
    [SerializeField] public List<Floor> floors = new List<Floor>();
    [SerializeField] public List<Interactable_Chair> chairs = new List<Interactable_Chair>();

    public GameObject player;
    public GameObject camera;

    [SerializeField, Range(-1.0f, 1.0f)] float cuttoutThreshold;

    public bool isInventoryOpen = false;

    private void Awake()
    {
        instance = this;

        player = spawner.SpawnPlayer();
        spawner.SpawnNPCs();

        npcs.AddRange(FindObjectsByType<CharacterBehaviour>(FindObjectsSortMode.None));
        walls.AddRange(FindObjectsByType<Wall>(FindObjectsSortMode.None));
        floors.AddRange(FindObjectsByType<Floor>(FindObjectsSortMode.None));
        chairs.AddRange(FindObjectsByType<Interactable_Chair>(FindObjectsSortMode.None));

        for (int i = 0; i < slotAmount; i++)
        {
            GameObject newSlot = new GameObject();
            inventorySlots.Add(newSlot);

            InventorySlot newInventorySlot = newSlot.AddComponent<InventorySlot>();
            newInventorySlot.index = i;

            Image newImage = newSlot.AddComponent<Image>();
            newImage.sprite = slotSprite;
            newImage.color = slotSpriteColor;

            newSlot.transform.SetParent(inventoryGridLayoutUI.transform);
        }
    }

    private void Update()
    {
        WallCuttout();
        FloorCuttout();
        TimeScaleController();
        
        InventoryController();
        InventoryHandler();
    }

    public void InventoryAdd(CharacterBehaviour InBehaviour, Item InItem)
    {
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (!InBehaviour.inventory.items[i])
            {
                InBehaviour.inventory.items[i] = InItem;

                GameObject newItemUI = new GameObject();
                newItemUI.transform.SetParent(inventorySlots[i].transform, false);
                newItemUI.transform.localPosition = Vector3.zero;

                Image newImage = newItemUI.AddComponent<Image>();
                newImage.sprite = InItem.sprite;

                GameObject newTextUI = new GameObject();
                newTextUI.transform.SetParent(newItemUI.transform);

                TextMeshProUGUI text = newTextUI.AddComponent<TextMeshProUGUI>();
                text.transform.localPosition = Vector3.zero;
                text.alignment = TextAlignmentOptions.Center;
                text.text = InItem.name;

                storedItemsUI.Add(newItemUI);
                return;
            }
        }
    }
    public void InventoryRemove()
    {

    }
    private void InventoryHandler()
    {
        if (isInventoryOpen)
        {

        }
    }

    private void InventoryController()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            isInventoryOpen = !isInventoryOpen;
            inventoryUI.SetActive(isInventoryOpen);
        }
    }

    private void WallCuttout()
    {
        foreach (var wall in walls)
        {
            Vector3 cameraForward = new Vector3(camera.transform.forward.x, 0.0f, camera.transform.forward.z).normalized;
            Vector3 playerToWall = ((wall.transform.position - player.transform.position)).normalized;

            float cameraOrbitY = GameManager.instance.rotationHighlight.transform.position.y;
            float wallY = wall.transform.position.y;

            bool cuttout = (Vector3.Dot(cameraForward, playerToWall) < cuttoutThreshold);
            bool enableWall = wallY > cameraOrbitY;

            if ((wallY + 3) < cameraOrbitY)
            {
                cuttout = false;
            }

            wall.GetComponent<Wall>().SetVisual(cuttout, enableWall);
        }
    }
    private void FloorCuttout()
    {
        foreach (var floor in floors)
        {
            float cameraOrbitY = GameManager.instance.rotationHighlight.transform.position.y;
            float floorY = floor.transform.position.y;

            float cameraY = GameManager.instance.camera.transform.position.y;

            bool enableFloor = cameraOrbitY < floorY && cameraY > floorY -.1f;

            floor.GetComponent<Floor>().SetVisual(enableFloor);
        }
    }

    private static void TimeScaleController()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (Time.timeScale <= 0.1f)
            {
                Time.timeScale = 1.0f;
            }
            else
            {
                Time.timeScale = 0.0f;
            }
        }
        else if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Time.timeScale = 1.0f;
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Time.timeScale = 3.0f;
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            Time.timeScale = 6.0f;
        }
        else if (Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            Time.timeScale = .25f;
        }
    }
}