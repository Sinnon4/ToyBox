using UnityEngine;
using UnityEngine.UI;

public class UIControls : MonoBehaviour
{
    [SerializeField] Sprite
        n0,n1,n2,n3,n4,n5,n6,n7,n8,n9;

    [SerializeField] Image digit;

    public void updateDigit(int amount)
    {
        if (amount == 1) digit.sprite = n1;
        else if (amount == 2) digit.sprite = n2;
        else if (amount == 3) digit.sprite = n3;
        else if (amount == 4) digit.sprite = n4;
        else if (amount == 5) digit.sprite = n5;
        else Debug.LogError("DMG amount not added");
    }
}
