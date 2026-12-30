using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class EffectScreenManager : MonoBehaviour
{
    // Singletonパターン
    public static EffectScreenManager Instance { get; private set; }
    private void Awake()
    {
        // 重複を防止
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public enum ScreenTag
    {
        blackScreen,
        whiteScreen,
    }

    [SerializeField, Header("アタッチしてね")]
    List<Image> screenList = new List<Image>();
    private readonly Dictionary<int, Coroutine> activeFadeCoroutines = new Dictionary<int, Coroutine>();

    // 透過度セット
    // フェードとセットで使用すること
    public void SetScreenOpacity(int _index, float _opacity)
    {
        if (_index < 0 || _index >= screenList.Count || screenList[_index] == null)
        {
            return;
        }
        Color c = screenList[_index].color;
        screenList[_index].color = new Color(c.r, c.g, c.b, _opacity);
    }

    // フェード、ratioが1以上でフェードイン、1未満でフェードアウト
    // フェード前にSetScreenOpacityを起動すること
    public void ScreenFade(int _index, float _ratio)
    {
        if (_index < 0 || _index >= screenList.Count || screenList[_index] == null)
        {
            return;
        }
        if (activeFadeCoroutines.TryGetValue(_index, out Coroutine running) && running != null)
        {
            StopCoroutine(running);
        }
        activeFadeCoroutines[_index] = StartCoroutine(FadeSequence(_index, _ratio));
    }

    IEnumerator FadeSequence(int _index, float _ratio)
    {
        // エラーチェック
        if (_ratio > 0f && _ratio != 1f)
        {
            // フェードインかアウトか判定
            bool isFadeOut = _ratio < 1f;
            if (!isFadeOut && screenList[_index].color.a <= 0f)
            {
                SetScreenOpacity(_index, 0.01f);
            }

            bool isFadeNow = true;

            while (isFadeNow && screenList[_index] != null)
            {
                // 数値変更
                float transparency = screenList[_index].color.a;
                transparency *= _ratio;
                SetScreenOpacity(_index, transparency);
                
                // ループ脱出判定
                if (isFadeOut)
                {
                    if (screenList[_index].color.a < 0.01f)
                    {
                        SetScreenOpacity(_index, 0);
                        isFadeNow = false;
                    }
                }
                else
                {
                    if (screenList[_index].color.a >= 1f)
                    {
                        SetScreenOpacity(_index, 1);
                        isFadeNow = false;
                    }
                }
                
                yield return null;
            }
            activeFadeCoroutines.Remove(_index);
        }
        else
        {
            Debug.LogError("_ratioに0以下や1は指定できません");
        }
    }
}
