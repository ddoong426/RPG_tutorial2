using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerActionManager : MonoBehaviour
{
    PlayerManager player;

    public Camera camera;

    public float maxDistance = 50f;
    public LayerMask actionMask;

    private void Awake()
    {
        player = GetComponent<PlayerManager>();
    }

    private void SearchInterectObject()
    {
        RaycastHit hit;

        if(Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, maxDistance,actionMask))
        {

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 조건문 사용해서 GroundItem을 검색해서
        var item = other.GetComponent<GroundItem>();
        if (item)
        {
            // itemObject의 data에 접근하여 Buff 클래스의 -> StatType + playerData 비교 해주는 코드를 작성해야함

            foreach (Buff buff in item.itemObject.data.buffs)
            {
                foreach(Stat stat in player.playerData.stats)
                {
                    if (stat.type == buff.type)
                    {
                        stat.value.Addmodifier(buff);
                    }
                }
            }

            Destroy(other.gameObject);
        }
        // Debug로 해당 클래스의 오브젝트 이름을 출력하도록 작성.
        
        // Item 클래스를 만들어서 조건안에 호출하도록 구현
    }

    private void OnDrawGizmos()
    {
        RaycastHit hit;

        bool isHit = Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, maxDistance);


        if (isHit)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(camera.transform.position, camera.transform.forward * hit.distance);
        }
        else
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(camera.transform.position, camera.transform.forward * maxDistance);
        }
    }
}
