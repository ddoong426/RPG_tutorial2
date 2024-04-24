using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Data/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    public ItemObject[] itemObjects;

    private void OnValidate()
    {
        // 인스펙터 창에서 변경사항이 발생했을 때 이 함수가 호출된다.
        for(int i = 0; i < itemObjects.Length; i++)
        {
            itemObjects[i].data.id = i;
        }
    }
}
