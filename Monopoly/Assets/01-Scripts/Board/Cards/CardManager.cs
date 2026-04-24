using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public static CardManager Instance {
        get { return instance; }
    }

    private static CardManager instance;

    private void Awake()
    {
        if (instance != null) {
            Debug.LogError("Double singleton exception!");
            enabled = false;
            gameObject.SetActive(false);
        }

        instance = this;

    }

    public Card GetChanceCard()
    {
        return null;
    }
    
    public Card GetCommunityCard()
    {
        return null;
    }
}
