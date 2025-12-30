using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Doors doorManager;
    public bool allowAdmin;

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
    public bool isDead, deathTrans, pendingBattle, inBattle, pendingChest, pendingReward, hardMode;
    Monster activeMonster;
    [SerializeField] public GameObject[] hitSprites;
    int hitCount;

    [Header("Chest")]
    [SerializeField] GameObject chest;
    Image chestImage;
    [SerializeField] Sprite chestLocked, chestUnlocked;
    [SerializeField] GameObject plusLvl, plusDmg;
    int extDmg;
    [SerializeField][Range(0,100)] float doubleChestRate;
    public bool doubleChestRound;
    [SerializeField] public GameObject x2chest, x2chestIcon;

    [SerializeField] List<GameObject> rewards = new(); //rewards[0] will always be the parent object
    [SerializeField] GameObject E;
    [SerializeField] GameObject F;

    [SerializeField] GameObject hardModeText, YouWin, winIcon;
    [SerializeField] int hardModeUnlock = 25, winnerLevel = 30;
    public bool Winner;
    [SerializeField] GameObject deathScreen;

    [Header("Sounds")]
    [SerializeField] AudioClip playerDmgClip;
    [SerializeField] AudioClip monsterDmgClip,
        chestAppearedClip, monsterAppearedClip, initiateBattleClip,
        victoryClip, fleeClip,
        openChestClip, chestRewardClip;
        
    AudioSource srce;

    void Awake()
    {
        doorManager = FindAnyObjectByType<Doors>();
        srce = GetComponent<AudioSource>();

        hearts.Add(heart);
        for (int i = 1; i < hp; i++)
        {
            hearts.Add(Instantiate(heart, health.transform));
        }

        fightOrFlee.SetActive(false);
        chest.SetActive(false);
        x2chestIcon.SetActive(false);
        E.SetActive(false);
        F.SetActive(false);
        hardModeText.SetActive(false);
        deathScreen.SetActive(false);
        YouWin.SetActive(false);
        winIcon.SetActive(false);

        chestImage = chest.GetComponent<Image>();

        newRound();
    }

    void Update()
    {
        if (allowAdmin && Keyboard.current.rKey.wasPressedThisFrame) SceneManager.LoadSceneAsync(0);

        if (!isDead)
        {
            if (inBattle && Keyboard.current.eKey.wasPressedThisFrame) //Mouse.current.leftButton.wasPressedThisFrame)
            {
                SoundManager.instance.PlayClip(
                    activeMonster.srce, activeMonster.hitClip, Random.Range(0.6f,0.7f), Random.Range(0.8f,1.2f)
                );
                StartCoroutine(showHit());
                activeMonster.monsterTakeDmg(dmg);
            }
            else if (pendingChest && chestImage.sprite == chestLocked
                    && Keyboard.current.fKey.wasPressedThisFrame)
            { unlockChest(); }
            else if (pendingChest && chestImage.sprite == chestUnlocked
                    && Keyboard.current.fKey.wasPressedThisFrame)
            {
                collectReward();
                newRound();
            }
            else if (pendingReward && Keyboard.current.fKey.wasPressedThisFrame)
            {
                pendingReward = false;
                F.SetActive(false);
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

        if (lvl == hardModeUnlock)
        {
            hardMode = true;
            hardModeText.SetActive(true);
        }
        else if (lvl == winnerLevel)
        {
            YouWin.SetActive(true);
            winIcon.SetActive(true);
            Winner = true;
        }
        else if (lvl == winnerLevel+1) YouWin.SetActive(false);
    }

    public void Chest()
    {
        chest.SetActive(true);
        F.SetActive(true);
        pendingChest = true;

        Vector3 size = chest.transform.localScale;
        chest.transform.localScale = size/8;
        chest.transform.LeanScale(size, 0.2f);
        
        SoundManager.instance.PlayClip(srce, chestAppearedClip);
    }

    void unlockChest()
    {
        chestImage.sprite = chestUnlocked;

        extDmg = 0; //initialise
        float r = Random.value;
        if (r < doubleChestRate/100) doubleChests();
        else moreDmg();

        SoundManager.instance.PlayClip(srce, openChestClip);
    }

    void collectReward()
    {
        Destroy(rewards[rewards.Count - 1]);
        rewards.Remove(rewards[rewards.Count - 1]);
        chestImage.sprite = chestLocked;
        chest.SetActive(false);
        F.SetActive(false);
        pendingChest = false;
        dmg += extDmg;
        SoundManager.instance.PlayClip(srce, chestRewardClip);
    }

    void moreDmg()
    {
        if (lvl < 7) extDmg = 1;
        else if (lvl < 11) extDmg = Random.Range(1,4);
        else extDmg = Random.Range(2,6); //only allow bonus dmg on higher level
        rewards.Add(Instantiate(plusDmg, rewards[0].transform));
        rewards[rewards.Count - 1].GetComponent<UIControls>().updateDigit(extDmg);
    }

    void doubleChests()
    {
        rewards.Add(Instantiate(x2chest, rewards[0].transform)); //double chests round
        doubleChestRound = true;
        x2chestIcon.SetActive(true);
    }

    public void MonsterCard()
    {
        int r = Random.Range(0, monsters.Length);
        int n = 0;
        while ((monsters[r].GetComponent<Monster>().minLvl > lvl
            || monsters[r].GetComponent<Monster>().maxLvl < lvl) && n < 100)
            { r = Random.Range(0, monsters.Length); n++; }
        
        activeMonster = Instantiate(monsters[r], monsterCardPos.position, Quaternion.identity, monsterCardPos.transform).GetComponent<Monster>();
        Vector3 size = activeMonster.transform.localScale;
        activeMonster.transform.localScale = size/8;
        activeMonster.transform.LeanScale(size, 0.2f);

        fightOrFlee.SetActive(true);
        pendingBattle = true;

        SoundManager.instance.PlayClip(srce, monsterAppearedClip);
    }

    public void activateMonster()
    {
        pendingBattle = false;
        fightOrFlee.SetActive(false);
        inBattle = true;
        activeMonster.enabled = true;
        activeMonster.background.enabled = false;
        activeMonster.border.SetActive(false);
        activeMonster.textBackground.SetActive(true);
        activeMonster.monster.transform.localScale = Vector2.one;
        E.SetActive(true);

        SoundManager.instance.PlayClip(srce, initiateBattleClip);
        SoundManager.instance.SwitchMusic("battle");
    }

    public void flee()
    {
        pendingBattle = false;
        fightOrFlee.SetActive(false);
        Destroy(activeMonster.gameObject);
        dmg = (dmg < 10) ? dmg - 1 : Mathf.RoundToInt(dmg * 0.9f);
        if (dmg == 0) dmg = 1;

        SoundManager.instance.PlayClip(srce, fleeClip);
        newRound();
    }

    public void Victory()
    {
        inBattle = false;
        pendingReward = true;
        E.SetActive(false);
        F.SetActive(true);
        rewards.Add(Instantiate(plusLvl, rewards[0].transform));
        rewards.Add(Instantiate(plusDmg, rewards[0].transform));

        SoundManager.instance.PlayClip(srce, victoryClip);
        SoundManager.instance.SwitchMusic("main");
    }

    public void playerTakeDmg()
    {
        Destroy(hearts[hearts.Count - 1]);
        hearts.Remove(hearts[hearts.Count - 1]);

        hp--;
        if (hp <= 0) LoseGame();
        else SoundManager.instance.PlayClip(srce, playerDmgClip);
    }

    public void LoseGame()
    {
        isDead = true;
        deathScreen.SetActive(true);
        E.SetActive(false);
        SoundManager.instance.SwitchMusic("death");
        StartCoroutine(moveObjects());
    }

    IEnumerator moveObjects()
    {
        deathTrans = true;
        LeanTween.moveLocalY(deathScreen.gameObject, deathScreen.transform.localPosition.y - 150, 5);
        LeanTween.moveLocalY(activeMonster.gameObject, activeMonster.transform.localPosition.y - 300, 5);
        yield return new WaitForSeconds(5);
        deathTrans = false;
    }

    public IEnumerator showHit()
    {
        hitCount++;
        if (hitCount > 99) hitCount = 0;
        GameObject sprite = hitSprites[hitCount];
        RectTransform rt = activeMonster.monster.GetComponent<RectTransform>();
        float x = Random.Range(rt.position.x - 80, rt.position.x + 80);
        float y = Random.Range(rt.position.y - 80, rt.position.y + 80);
        sprite.GetComponent<RectTransform>().position = new Vector2(x, y);
        sprite.transform.localScale = Vector2.one * Random.Range(0.5f, 1.2f);
        sprite.GetComponent<Image>().color = new Color(1,1,1,Random.Range(0.7f,1));
        sprite.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        sprite.SetActive(false);
    }
}