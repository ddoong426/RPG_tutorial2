using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour
{
    public Buff buff;

    public PlayerData playerData;

    public TextMeshProUGUI[] statText;

    // ScriptableObject를 코드를 작성할 때
    // Reference의 데이터를 변경시키지 않게 하기 위해서 데이터를 Instance(Copy)해서 사용한다. 
    private void Awake()
    {
        // playerData = Instantiate(playerData) as PlayerData;
    }
    public void OnStatChangeTest()
    {
        foreach(var stat in playerData.stats)
        {
            if(stat.type == buff.type)
            {
                stat.value.Addmodifier(buff);
            }
        }
    }

    public bool Test = false;

    private void Update()
    {
        if(Test)
        {
            Test = false;
            OnStatChangeTest();
        }

        int tempValue = playerData.MaxHp + 100;

        UpdateStatText();
    }

    private void OnEnable()
    {
        playerData.OnChangedStats += OnChangedStats;
    }


    private void UpdateStatText()
    {
        //statText 이용해서 playerData를 받아오는 코드
        statText[0].text = playerData.GetModifiedValue(StatType.HP).ToString();
        statText[1].text = playerData.GetModifiedValue(StatType.Mana).ToString();
        statText[2].text = playerData.GetModifiedValue(StatType.Attack).ToString();
        statText[3].text = playerData.GetModifiedValue(StatType.Defense).ToString();
    }

    public void OnChangedStats(PlayerData playerData)
    {
        UpdateStatText();
    }
}
