using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HanguelTester : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private HangulDrawerWithGuidence hangulDrawerWithGuidence;
    private List<HangulData> hangulDatas;


    void Awake()
    {
        gameObject.AddComponent<GameManager>();
        GameManager.Instance.hanguelManager.LoadHangulData("HangulJsonDatabaseSesi31");
        hangulDatas = GameManager.Instance.hanguelManager.listHangulData;
    }

    public void StartDrawing(int index)
    {
        hangulDrawerWithGuidence.PlayHanguel(hangulDatas[index].strokes);
    }
}
