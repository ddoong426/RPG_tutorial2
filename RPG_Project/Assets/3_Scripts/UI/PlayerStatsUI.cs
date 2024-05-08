using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour
{
    public PlayerData playerData;
    public InventoryObject equipment;

    public TextMeshProUGUI[] statText;

    // ScriptableObject를 코드를 작성할 때
    // Reference의 데이터를 변경시키지 않게 하기 위해서 데이터를 Instance(Copy)해서 사용한다. 
    private void Awake()
    {
        // playerData = Instantiate(playerData) as PlayerData;

        if (equipment == null || playerData == null)
        {
            Debug.LogError("인벤토리 또는 플레이어 데이터  오브젝트가 null인지 확인해주세요.");
            return;
        }

        foreach (var slot in equipment.Slots)
        {
            slot.OnPreUpdate += OnRemoveItem;
            slot.OnPostUpdate += OnEquipItem;
        }
    }

    public void OnRemoveItem(InventorySlot slot)
    {
        if (slot.itemObject == null)
            return;

        if(slot.parent.type == InterfaceType.Equipment)
        {
            foreach(var buff in slot.item.buffs)
            {
                foreach(var stat in playerData.stats)
                {
                    if(stat.type == buff.type)
                    {
                        stat.value.RemoveModifier(buff);
                    }
                }
            }
        }

    }

    public void OnEquipItem(InventorySlot slot)
    {
        if (slot.itemObject == null)
            return;

        if (slot.parent.type == InterfaceType.Equipment)
        {
            foreach (var buff in slot.item.buffs)
            {
                foreach (var stat in playerData.stats)
                {
                    if (stat.type == buff.type)
                    {
                        stat.value.Addmodifier(buff);
                    }
                }
            }
        }

    }

    public bool Test = false;

    private void Update()
    {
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
