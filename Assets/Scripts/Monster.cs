using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Monster : MonoBehaviour
{
    Player player;

    [SerializeField] public Image background;
    [SerializeField] public GameObject border, monster;

    [SerializeField] public int minLvl, maxLvl, HPMultiplier;
    int lvl, hp;
    [SerializeField] TextMeshProUGUI lvlText, hpText;
    [SerializeField] float minTimeToAttack, animateAttack = 1.5f;
    float attackTime;
    bool attacking;
    // int spDef; //takes more dmg if an item is equipped?

    void Awake()
    {
        player = FindAnyObjectByType<Player>();
        
        lvl = UnityEngine.Random.Range(minLvl, Mathf.Min(maxLvl,player.lvl+3));
        hp = HPMultiplier * lvl;

        lvlText.text = lvl.ToString();
        hpText.text = hp.ToString();

        attackTime = UnityEngine.Random.Range(minTimeToAttack, minTimeToAttack + 1);
    }

    void Update()
    {
        if (!player.isDead)
        {
            attackTime -= Time.deltaTime;
            if (attackTime <= animateAttack && !attacking) //animate the attack 2 seconds before
            {
                StartCoroutine(Attack());
            }
        }
    }

    public void monsterTakeDmg(int playerDmg)
    {
        hp -= playerDmg;
        hpText.text = hp.ToString();
        if (hp <= 0)
        {
            player.Victory();
            Destroy(gameObject);
        }
    }

    IEnumerator Attack()
    {
        attacking = true;
        LeanTween.moveLocalX(monster, monster.transform.localPosition.x - 30, animateAttack * 3/4);
        yield return new WaitForSeconds(animateAttack * 3/4);
        
        LeanTween.moveLocalX(monster, monster.transform.localPosition.x + 30, animateAttack / 4);
        yield return new WaitForSeconds(animateAttack / 4);

        player.playerTakeDmg();
        attackTime = UnityEngine.Random.Range(minTimeToAttack, minTimeToAttack + 2);
        attacking = false;
        yield return null;
    }
}
