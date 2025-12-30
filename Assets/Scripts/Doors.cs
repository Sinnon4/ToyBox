using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Doors : MonoBehaviour
{
    Player player;
    PlayerInput playerInput;
    InputAction nav, deathNav;

    [SerializeField] SpriteRenderer[] doors;
    [SerializeField] public Transform arrowDoors;
    Vector2 arrowDoorsDist;
    int activeDoor = 0, chestDoor, monsterDoor;

    [SerializeField] GameObject fight, flee;
    [SerializeField] Transform arrowFOF;
    Vector2 arrowFOFDist;

    [SerializeField] GameObject restart, quit;
    [SerializeField] Transform arrowDead;
    Vector2 arrowDeadDist;
    int activeButton = 0;
    bool started;

    [Header("Sounds")]
    [SerializeField] AudioClip selectionClip;
    [SerializeField] AudioClip selectClip;
    AudioSource srce;

    void Awake()
    {
        player = FindAnyObjectByType<Player>();
        playerInput = GetComponent<PlayerInput>();
        nav = playerInput.actions["Navigate"];
        deathNav = playerInput.actions["DeathNav"];
        srce = GetComponent<AudioSource>();

        doors[activeDoor].color = Color.gray8;
        fight.GetComponent<Image>().color = Color.gray9;
        restart.GetComponent<Image>().color = Color.gray9;

        arrowDoorsDist = arrowDoors.localPosition;
        arrowFOFDist = arrowFOF.localPosition;
        arrowDeadDist = arrowDead.localPosition;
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
                        if (i == activeDoor) doors[i].color = Color.gray8;
                        else doors[i].color = Color.white;
                    }

                    if (player.Winner)
                    {
                        if (activeDoor == chestDoor) arrowDoors.GetComponent<SpriteRenderer>().color = Color.green;
                        else arrowDoors.GetComponent<SpriteRenderer>().color = Color.white;
                    }

                    arrowDoors.SetParent(doors[activeDoor].transform);
                    arrowDoors.localPosition = arrowDoorsDist;

                    SoundManager.instance.PlayClip(srce, selectionClip);
                }

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    arrowDoors.gameObject.SetActive(false);
                    
                    if (activeDoor == chestDoor) player.Chest();
                    else if (player.doubleChestRound && activeDoor != monsterDoor) player.Chest();
                    else player.MonsterCard(); //normal round consists of 2 monster doors

                    if (player.doubleChestRound)
                    {
                        player.doubleChestRound = false;
                        player.x2chestIcon.SetActive(false);
                    }

                    SoundManager.instance.PlayClip(srce, selectClip);
                }
            }
            else if (player.pendingBattle) //MonsterCard scene
            {
                if (nav.WasPressedThisFrame())
                {
                    activeButton += (int)nav.ReadValue<float>();
                    activeButton = Mathf.Clamp(activeButton, 0, 1);

                    GameObject button;
                    if (activeButton == 0)
                    {
                        fight.GetComponent<Image>().color = Color.gray9;
                        flee.GetComponent<Image>().color = Color.white;
                        button = fight;
                    }
                    else
                    {
                        fight.GetComponent<Image>().color = Color.white;
                        flee.GetComponent<Image>().color = Color.gray9;
                        button = flee;
                    }
                    arrowFOF.SetParent(button.transform);
                    arrowFOF.localPosition = arrowFOFDist;

                    SoundManager.instance.PlayClip(srce, selectionClip);
                }

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    if (activeButton == 0) player.activateMonster(); //fight
                    else player.flee(); //flee

                    activeButton = 0; //reinitialise for next round
                    fight.GetComponent<Image>().color = Color.gray9;
                    arrowFOF.SetParent(fight.transform);
                    arrowFOF.localPosition = arrowFOFDist;

                    SoundManager.instance.PlayClip(srce, selectClip);
                }
            }
        }
        else if (player.isDead && !player.deathTrans) //player is dead
        {
            if (deathNav.WasPressedThisFrame())
            {
                activeButton += (int)deathNav.ReadValue<float>();
                activeButton = Mathf.Clamp(activeButton, -1, 0);

                GameObject button;
                if (activeButton == 0)
                {
                    restart.GetComponent<Image>().color = Color.gray9;
                    quit.GetComponent<Image>().color = Color.white;
                    button = restart;
                }
                else
                {
                    restart.GetComponent<Image>().color = Color.white;
                    quit.GetComponent<Image>().color = Color.gray9;
                    button = quit;
                }
                arrowDead.SetParent(button.transform);
                arrowDead.localPosition = arrowDeadDist;

                SoundManager.instance.PlayClip(srce, selectionClip);
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                SoundManager.instance.PlayClip(srce, selectClip);

                if (activeButton == 0) Restart();
                else Quit();
            }
        }
    }

    public void RefreshDoors()
    {
        chestDoor = Random.Range(0,3);
        monsterDoor = chestDoor;
        while (monsterDoor == chestDoor) monsterDoor = Random.Range(0,3);

        if (!started) started = true;
        else if (player.Winner)
        {
            if (activeDoor == chestDoor) arrowDoors.GetComponent<SpriteRenderer>().color = Color.green;
            else arrowDoors.GetComponent<SpriteRenderer>().color = Color.white;
        }
    }

    void Restart()
    {
        SceneManager.LoadSceneAsync(1);
    }

    void Quit()
    {
        SceneManager.LoadSceneAsync(0); //menu
    }
}
