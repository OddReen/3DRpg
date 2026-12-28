using System.Collections.Generic;
using System.Linq;
using Unity.AppUI.UI;
using Unity.VisualScripting;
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
    [SerializeField] public GameObject inventoryUI;
    [SerializeField] public Image bloodUI;
    [SerializeField] public Image staminaUI;
    [SerializeField] public Image restUI;
    [SerializeField] public Image foodUI;
    [SerializeField] public Image stressUI;

    [SerializeField] public List<CharacterBehaviour> npcs = new List<CharacterBehaviour>();
    [SerializeField] public List<Wall> walls = new List<Wall>();
    [SerializeField] public List<Floor> floors = new List<Floor>();
    [SerializeField] public List<Interactable_Chair> chairs = new List<Interactable_Chair>();

    public GameObject player;
    public GameObject camera;

    [SerializeField, Range(-1.0f, 1.0f)] float cuttoutThreshold;

    private void Awake()
    {
        instance = this;

        player = spawner.SpawnPlayer();
        spawner.SpawnNPCs();

        npcs.AddRange(FindObjectsByType<CharacterBehaviour>(FindObjectsSortMode.None));
        walls.AddRange(FindObjectsByType<Wall>(FindObjectsSortMode.None));
        floors.AddRange(FindObjectsByType<Floor>(FindObjectsSortMode.None));
        chairs.AddRange(FindObjectsByType<Interactable_Chair>(FindObjectsSortMode.None));
    }

    private void Update()
    {
        WallCuttout();
        FloorCuttout();
        TimeScaleController();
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