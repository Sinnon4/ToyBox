using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIControls : MonoBehaviour
{
    [SerializeField] Image lvlText, dmgText;
    public Sprite
        a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,
        n0,n1,n2,n3,n4,n5,n6,n7,n8,n9,
        colon;
    List<Sprite> sprites = new();

    void Awake()
    {
        sprites.Add(a);
    }

    public void updateStats(int lvl, int dmg)
    {
        foreach (Sprite letter in sprites)
        {
            if (letter.name == $"n{lvl}") print(1);
        }
        // lvlText.sprite = $"n{lvl}";
        // dmgText.sprite = $"n{dmg}";
    }
}
