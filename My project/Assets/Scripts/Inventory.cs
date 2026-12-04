using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    void Start()
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
    }

    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;
        keyText.text = "열쇠 " + keys;
    }

    // 열쇠를 소모할 때 실행할 함수 추가
    public void UseKey()
    {
        keys--;
        GameData.keys = keys;
        keyText.text = "열쇠 " + keys;
    }
}