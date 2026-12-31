using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// シーン遷移時のフェードイン・アウトを制御するためのクラス .
/// </summary>
public class FadeManager : MonoBehaviour
{

	#region Singleton

	private static FadeManager instance;

	public static FadeManager Instance {
		get {
			if (instance == null) {
				instance = FindFirstObjectByType<FadeManager>();

				if (instance == null) {
					Debug.LogError(typeof(FadeManager) + "is nothing");
				}
			}

			return instance;
		}
	}

	#endregion Singleton

	/// <summary>
	/// デバッグモード .
	/// </summary>
	public bool DebugMode = false;
	/// <summary>フェード中の透明度</summary>
	private float fadeAlpha = 0;
	/// <summary>フェード中かどうか</summary>
	private bool isFading = false;
	/// <summary>フェード色</summary>
	public Color fadeColor = Color.black;


	public void Awake()
	{
		if (this != Instance) {
			Destroy(this.gameObject);
			return;
		}

		DontDestroyOnLoad(this.gameObject);
	}

	/// <summary>フェードアウト完了後に暗転を維持するかどうか</summary>
	private bool holdFade = false;

	public void OnGUI()
	{
		// Fade .
		if (this.isFading || this.holdFade) {
			//色と透明度を更新して白テクスチャを描画（fadeColor 本体は書き換えない）
			Color drawColor = this.fadeColor;
			drawColor.a = this.fadeAlpha;
			GUI.color = drawColor;
			GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
		}

		if (this.DebugMode) {
			if (!this.isFading && !this.holdFade) {
				//Scene一覧を作成 .
				//(UnityEditor名前空間を使わないと自動取得できなかったので決めうちで作成) .
				List<string> scenes = new List<string>();
				scenes.Add("SampleScene");
				//scenes.Add ("SomeScene1");
				//scenes.Add ("SomeScene2");


				//Sceneが一つもない .
				if (scenes.Count == 0) {
					GUI.Box(new Rect(10, 10, 200, 50), "Fade Manager(Debug Mode)");
					GUI.Label(new Rect(20, 35, 180, 20), "Scene not found.");
					return;
				}


				GUI.Box(new Rect(10, 10, 300, 50 + scenes.Count * 25), "Fade Manager(Debug Mode)");
				GUI.Label(new Rect(20, 30, 280, 20), "Current Scene : " + SceneManager.GetActiveScene().name);

				int i = 0;
				foreach (string sceneName in scenes) {
					if (GUI.Button(new Rect(20, 55 + i * 25, 100, 20), "Load Level")) {
						LoadScene(sceneName, 1.0f);
					}
					GUI.Label(new Rect(125, 55 + i * 25, 1000, 20), sceneName);
					i++;
				}
			}
		}
	}

	/// <summary>
	/// 画面遷移 .
	/// </summary>
	/// <param name='scene'>シーン名</param>
	/// <param name='interval'>暗転にかかる時間(秒)</param>
	private Coroutine activeFadeCoroutine;

	public void LoadScene(string scene, float interval)
	{
		if (string.IsNullOrEmpty(scene)) {
			Debug.LogError("FadeManager.LoadScene: scene name is null or empty.");
			return;
		}
		if (activeFadeCoroutine != null) StopCoroutine(activeFadeCoroutine);
		activeFadeCoroutine = StartCoroutine(TransScene(scene, interval));
	}

	// フェードアウトのみ
	public void FadeOut(float interval)
	{
		if (activeFadeCoroutine != null) StopCoroutine(activeFadeCoroutine);
		activeFadeCoroutine = StartCoroutine(FadeOutOnly(interval));
	}
	// フェードインのみ
	public void FadeIn(float interval)
	{
		if (activeFadeCoroutine != null) StopCoroutine(activeFadeCoroutine);
		activeFadeCoroutine = StartCoroutine(FadeInOnly(interval));
	}

	// フェード中かチェック
	public bool IsFading() { return isFading; }

	private IEnumerator AnimateAlpha(float fromAlpha, float toAlpha, float interval)
	{
		if (interval > 0f) {
			float time = 0f;
			while (time <= interval) {
				this.fadeAlpha = Mathf.Lerp(fromAlpha, toAlpha, time / interval);
				time += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
				yield return null;
			}
		}
		this.fadeAlpha = toAlpha;
	}

	/// <summary>
	/// シーン遷移用コルーチン .
	/// </summary>
	/// <param name='scene'>シーン名</param>
	/// <param name='interval'>暗転にかかる時間(秒)</param>
	private IEnumerator TransScene (string scene, float interval)
	{
		this.holdFade = false;
		this.isFading = true;

		//だんだん暗く（現在の透明度から遷移）
		yield return AnimateAlpha(this.fadeAlpha, 1f, interval);

		//シーン切替 .
		try {
			SceneManager.LoadScene (scene);
		}
		catch (Exception e) {
			Debug.LogError("FadeManager.TransScene failed: " + e.Message);
			this.fadeAlpha = 0f;
			this.isFading = false;
			this.activeFadeCoroutine = null;
			yield break;
		}

		//だんだん明るく .
		yield return AnimateAlpha(1f, 0f, interval);

		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

	/// フェードアウト用コルーチン .
	/// <param name='interval'>暗転にかかる時間(秒)</param>
	private IEnumerator FadeOutOnly(float interval)
	{
		this.holdFade = false;
		this.isFading = true;
		yield return AnimateAlpha(this.fadeAlpha, 1f, interval);
		this.holdFade = true;
		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

	/// フェードイン用コルーチン .
	/// <param name='interval'>復帰にかかる時間(秒)</param>
	private IEnumerator FadeInOnly(float interval)
	{
		this.holdFade = false;
		this.isFading = true;
		float startAlpha = this.fadeAlpha > 0f ? this.fadeAlpha : 1f;
		yield return AnimateAlpha(startAlpha, 0f, interval);
		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

}
