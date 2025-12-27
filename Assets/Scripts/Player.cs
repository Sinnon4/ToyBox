using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Doors doorManager;

    [Header("Player")]
    [SerializeField] public int lvl;
    [SerializeField] public int hp, dmg;
    [SerializeField] TextMeshProUGUI lvlText, dmgText;
    [SerializeField] GameObject health, heart;
    public List<GameObject> hearts = new();

    [Header("Monsters")]
    [SerializeField] Transform monsterCardPos;
    [SerializeField] GameObject[] monsters;
    [SerializeField] GameObject fightOrFlee;
    public bool isDead, pendingBattle, inBattle, pendingChest, pendingReward;
    Monster activeMonster;
    [SerializeField] public TextMeshProUGUI attackTimer;

    [Header("Chest")]
    [SerializeField] GameObject chest;
    GameObject activeChest;
    [SerializeField] Sprite chestUnlocked;
    [SerializeField] GameObject plusLvl, plusDmg;
    int extDmg;

    [SerializeField] List<GameObject> rewards = new(); //rewards[0] will always be the parent object

    void Awake()
    {
        doorManager = FindAnyObjectByType<Doors>();

        hearts.Add(heart);
        for (int i = 1; i < hp; i++)
        {
            hearts.Add(Instantiate(heart, health.transform));
        }

        fightOrFlee.SetActive(false);

        newRound();
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame) SceneManager.LoadSceneAsync(0);

        if (!isDead)
        {
            if (inBattle && Mouse.current.leftButton.wasPressedThisFrame)
            {
                activeMonster.monsterTakeDmg(dmg);
            }
            else if (pendingChest && activeChest.GetComponent<Image>().sprite.name == "chestLocked"
                    && Keyboard.current.eKey.wasPressedThisFrame)
            {
                activeChest.GetComponent<Image>().sprite = chestUnlocked;
                TextMeshProUGUI txt = Instantiate(plusDmg, activeChest.transform).GetComponent<TextMeshProUGUI>();
                txt.transform.localPosition = new Vector2(0,70);

                if (lvl < 7) extDmg = 1;
                else if (lvl < 11) extDmg = Random.Range(1,3);
                else extDmg = Random.Range(1,4); //only allow bonus dmg on higher level
                txt.text = $"+{extDmg}DMG";
            }
            else if (pendingChest && activeChest.GetComponent<Image>().sprite.name == "chestUnlocked"
                    && Keyboard.current.eKey.wasPressedThisFrame)
            {
                Destroy(activeChest);
                pendingChest = false;
                dmg += extDmg;

                newRound();
            }
            else if (pendingReward && Keyboard.current.eKey.wasPressedThisFrame)
            {
                pendingReward = false;
                dmg++;
                lvl++;
                for (int i = rewards.Count - 1; i > 0; i--)
                {
                    Destroy(rewards[i]);
                    rewards.Remove(rewards[i]);
                }
                newRound();
            }
        }
    }

    public void newRound()
    {
        doorManager.arrowDoors.gameObject.SetActive(true);
        updateStats();
        doorManager.RefreshDoors();
    }

    void updateStats()
    {
        lvlText.text = lvl.ToString();
        dmgText.text = dmg.ToString();
    }

    public void Chest()
    {
        activeChest = Instantiate(chest, FindAnyObjectByType<Canvas>().transform);
        pendingChest = true;
    }

    public void MonsterCard()
    {
        int r = Random.Range(0, monsters.Length);
        int n = 0;
        while ((monsters[r].GetComponent<Monster>().minLvl > lvl
            || monsters[r].GetComponent<Monster>().maxLvl < lvl) && n < 100) { r = Random.Range(0, monsters.Length); n++; }
        
        activeMonster = Instantiate(monsters[r], monsterCardPos.position, Quaternion.identity, FindAnyObjectByType<Canvas>().transform).GetComponent<Monster>();
        
        fightOrFlee.SetActive(true);
        pendingBattle = true;
    }

    public void activateMonster()
    {
        pendingBattle = false;
        fightOrFlee.SetActive(false);
        inBattle = true;
        activeMonster.enabled = true;
        activeMonster.background.enabled = false;
        activeMonster.border.SetActive(false);
        activeMonster.monster.transform.localScale = Vector2.one;
        // activeMonster = Instantiate(monsters[Random.Range(0, monsters.Length)], Vector2.zero, Quaternion.identity).GetComponent<Monster>();
    }

    public void flee()
    {
        pendingBattle = false;
        fightOrFlee.SetActive(false);
        Destroy(activeMonster.gameObject);
        dmg = (dmg < 10) ? dmg - 1 : Mathf.RoundToInt(dmg * 0.9f);
        if (dmg == 0) dmg = 1;
        newRound();
    }

    public void Victory()
    {
        inBattle = false;
        pendingReward = true;
        rewards.Add(Instantiate(plusLvl, rewards[0].transform));
        rewards.Add(Instantiate(plusDmg, rewards[0].transform));
    }

    public void playerTakeDmg()//int monsterDmg
    {
        Destroy(hearts[hearts.Count - 1]);
        hearts.Remove(hearts[hearts.Count - 1]);

        hp--;
        if (hp <= 0) LoseGame();
    }

    public void LoseGame()
    {
        print("loser");
        isDead = true;
        Time.timeScale = 0;
    }
}
