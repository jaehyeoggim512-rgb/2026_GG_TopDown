using UnityEngine;
using System;

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea]
    public string text;

    public Sprite portrait;

    // 캐릭터 이미지 크기 (가로, 세로)
    public Vector2 portraitSize = new Vector2(300, 600);
}