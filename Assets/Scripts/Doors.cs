using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Doors : MonoBehaviour
{
    Player player;
    PlayerInput playerInput;
    InputAction nav;

    [SerializeField] SpriteRenderer[] doors;
    [SerializeField] public Transform arrowDoors;
    Vector2 arrowDoorsDist;
    int activeDoor = 0, chestDoor, monsterDoor;

    [SerializeField] GameObject fight, flee;
    [SerializeField] Transform arrowFOF;
    Vector2 arrowFOFDist;
    int activeButton = 0;

    void Awake()
    {
        player = FindAnyObjectByType<Player>();
        playerInput = GetComponent<PlayerInput>();
        nav = playerInput.actions["Navigate"];

        doors[activeDoor].color = Color.gray;

        arrowDoorsDist = arrowDoors.localPosition;
        arrowFOFDist = arrowFOF.localPosition;
    }

    void Update()
    {
        if (!player.isDead)
        {
            if (!player.inBattle && !player.pendingBattle && !player.pendingChest && !player.pendingReward) //Door selection scene
            {
                if (nav.WasPressedThisFrame())
                {
                    activeDoor += (int)nav.ReadValue<float>();
                    activeDoor = Mathf.Clamp(activeDoor, 0, doors.Length - 1);

                    for (int i = 0; i < doors.Length; i++)
                    {
                        if (i == activeDoor) doors[i].color = Color.gray;
                        else doors[i].color = Color.white;
                    }

                    arrowDoors.SetParent(doors[activeDoor].transform);
                    arrowDoors.localPosition = arrowDoorsDist;
                }

                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    arrowDoors.gameObject.SetActive(false);
                    
                    if (activeDoor == chestDoor) player.Chest();
                    else if (activeDoor == monsterDoor) player.MonsterCard();
                    else if (activeDoor != monsterDoor) player.MonsterCard(); //add 3rd option here
                }
            }
            else if (player.pendingBattle) //MonsterCard scene
            {
                if (nav.WasPressedThisFrame())
                {
                    activeButton += (int)nav.ReadValue<float>();
                    activeButton = Mathf.Clamp(activeButton, 0, 1);

                    GameObject button;
                    if (activeButton == 0) button = fight;
                    else button = flee;
                    arrowFOF.SetParent(button.transform);
                    arrowFOF.localPosition = arrowFOFDist;
                }

                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    if (activeButton == 0) player.activateMonster(); //fight
                    else player.flee(); //flee

                    activeButton = 0; //reinitialise for next round
                    arrowFOF.SetParent(fight.transform);
                    arrowFOF.localPosition = arrowFOFDist;
                }
            }
        }
    }

    public void RefreshDoors()
    {
        chestDoor = Random.Range(0,3);
        monsterDoor = chestDoor;
        while (monsterDoor == chestDoor) monsterDoor = Random.Range(0,3);
        // for (int i = 0; i < doors.Length; i++)
        // {
            // if (i != chestDoor && i != monsterDoor) OTHERDoor = i; //add 3rd option here
        // }
        // Debug.Log($"The chest door is #{chestDoor + 1}");
    }
}
