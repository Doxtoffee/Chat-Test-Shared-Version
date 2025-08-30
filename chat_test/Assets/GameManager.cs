using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 싱글톤 패턴

    // 인스턴스에 접근하기 위한 프로퍼티 (대문자 i)
    public static GameManager Instance
    {
        get
        {
            // 인스턴스가 없는 경우에 접근하려 하면 인스턴스 할당
            if (!instance)
            {
                instance = FindObjectOfType(typeof(GameManager)) as GameManager;
                if (instance == null) Debug.Log("싱글톤 오브젝트 없음");
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(gameObject); //새로 생기는 인스턴스 삭제

        DontDestroyOnLoad(gameObject); //씬이 전환되어도 파괴되지 않음
    }

    void Update()
    {
        Screen.SetResolution(400, 720, false); //화면비율 고정 및 전체화면 비활성화
    }
}