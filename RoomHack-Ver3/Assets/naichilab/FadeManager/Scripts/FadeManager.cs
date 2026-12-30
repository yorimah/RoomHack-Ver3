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

	public void OnGUI()
	{
		// Fade .
		if (this.isFading) {
			//色と透明度を更新して白テクスチャを描画 .
			this.fadeColor.a = this.fadeAlpha;
			GUI.color = this.fadeColor;
			GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
		}

		if (this.DebugMode) {
			if (!this.isFading) {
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


	/// <summary>
	/// シーン遷移用コルーチン .
	/// </summary>
	/// <param name='scene'>シーン名</param>
	/// <param name='interval'>暗転にかかる時間(秒)</param>
	private IEnumerator TransScene (string scene, float interval)
	{
		//だんだん暗く .
		this.isFading = true;
		if (interval > 0f) {
			float time = 0;
			while (time <= interval) {
				this.fadeAlpha = Mathf.Lerp (0f, 1f, time / interval);
				time += Time.unscaledDeltaTime;
				yield return null;
			}
		}
		this.fadeAlpha = 1f;

		//シーン切替 .
		SceneManager.LoadScene (scene);

		//だんだん明るく .
		if (interval > 0f) {
			float time = 0;
			while (time <= interval) {
				this.fadeAlpha = Mathf.Lerp (1f, 0f, time / interval);
				time += Time.unscaledDeltaTime;
				yield return null;
			}
		}
		this.fadeAlpha = 0f;

		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

	/// フェードアウト用コルーチン .
	/// <param name='interval'>暗転にかかる時間(秒)</param>
	private IEnumerator FadeOutOnly(float interval)
	{
		this.isFading = true;
		if (interval > 0f) {
			float time = 0;
			while (time <= interval)
			{
				this.fadeAlpha = Mathf.Lerp(0f, 1f, time / interval);
				time += Time.unscaledDeltaTime;
				yield return null;
			}
		}
		this.fadeAlpha = 1.0f;
		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

	/// フェードイン用コルーチン .
	/// <param name='interval'>復帰にかかる時間(秒)</param>
	private IEnumerator FadeInOnly(float interval)
	{
		this.isFading = true;
		if (interval > 0f) {
			float time = 0;
			while (time <= interval)
			{
				this.fadeAlpha = Mathf.Lerp(1f, 0f, time / interval);
				time += Time.unscaledDeltaTime;
				yield return null;
			}
		}
		this.fadeAlpha = 0.0f;
		this.isFading = false;
		this.activeFadeCoroutine = null;
	}

}
