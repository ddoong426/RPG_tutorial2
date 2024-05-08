using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 
/// </summary>
public class ShakeCamera : SingletonMonoBehaviour<ShakeCamera>
{
    [SerializeField] private float shakeTime;   // 카메라 흔들리는 시간
    [SerializeField] private float shakeIntensity; // 카메라 흔들림 크기
    [SerializeField] private int rotationModify = 10;

    public void OnShakeCamera(float shakeTime = 1.0f, float shakeIntensity = 0.1f,
        bool positionShake = true)
    {
        this.shakeTime = shakeTime;
        this.shakeIntensity = shakeIntensity;

        if (positionShake)
        {
            StartCoroutine(ShakeByPosition());
        }
        else
        {
            StartCoroutine(ShakeByRotation());
        }

        StartCoroutine(ShakeByPosition());
    }

    IEnumerator ShakeByPosition()
    {
        // 현재 카메라의 위치 저장.
        Vector3 startCameraPos = transform.position;
    
        while(shakeTime > 0.0f)
        {
            transform.position = startCameraPos + UnityEngine.Random.insideUnitSphere * shakeIntensity;

            shakeTime -= Time.deltaTime;

            yield return null;
        }
    }

    IEnumerator ShakeByRotation()
    {
        Vector3 startCameraRot = transform.eulerAngles;    // 현재 카메라의 각도 저장

        float power = 10f;

        while(shakeTime > 0.0f) 
        {
            float x = 0;
            float y = 0;
            float z = UnityEngine.Random.Range(-1, 1);

            transform.rotation = Quaternion.Euler
                (startCameraRot + new Vector3(x, y, z) * shakeIntensity * power);

            shakeTime -= Time.deltaTime;

            yield return null;
        }
    }
}
