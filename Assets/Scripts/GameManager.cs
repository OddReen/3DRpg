using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] public GameObject socialButton;

    [SerializeField] public GameObject destinationHighlight;
    [SerializeField] public GameObject hoverHighlight;
    [SerializeField] public GameObject rotationHighlight;
    [SerializeField] public GameObject interactionOptionsUI;
    [SerializeField] public GameObject inventoryUI;

    [SerializeField] public List<GameObject> npcs = new List<GameObject>();
    [SerializeField] public List<Wall> walls = new List<Wall>();
    [SerializeField] public List<Floor> floors = new List<Floor>();
    [SerializeField] public List<Interactable_Chair> chairs = new List<Interactable_Chair>();

    public GameObject player;
    public GameObject camera;

    [SerializeField, Range(-1.0f, 1.0f)] float cuttoutThreshold;

    private void Awake()
    {
        instance = this;

        npcs.AddRange(FindObjectsByType<CharacterBehaviour_NPC>(FindObjectsSortMode.None).Select(npc => npc.gameObject));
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