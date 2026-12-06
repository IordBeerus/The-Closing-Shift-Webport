using System.Linq;
using System.Threading;
using UnityEngine;

namespace ThunderWire.Utility
{
	public static class Tools
	{
		public static Camera MainCamera()
		{
			Camera[] array = (from x in Object.FindObjectsOfType<Camera>()
				where x.gameObject.tag == "MainCamera"
				select x).ToArray();
			if (array.Length <= 1)
			{
				return array.FirstOrDefault();
			}
			// Several cameras are tagged MainCamera (the main menu has three): prefer Camera.main.
			Camera main = Camera.main;
			if (main != null && array.Contains(main))
			{
				return main;
			}
			return array[0];
		}

		public static void PlayOneShot2D(Vector3 position, AudioClip clip, float volume = 1f)
		{
			GameObject gameObject = new GameObject("OneShotAudio");
			gameObject.transform.position = position;
			AudioSource audioSource = gameObject.AddComponent<AudioSource>();
			audioSource.spatialBlend = 0f;
			audioSource.clip = clip;
			audioSource.volume = volume;
			audioSource.Play();
			Object.Destroy(gameObject, clip.length);
		}

		public static string GameObjectPath(this GameObject obj)
		{
			return string.Join("/", (from t in obj.GetComponentsInParent<Transform>()
				select t.name).Reverse().ToArray());
		}

		public static string GetBetween(this string str, char start, char end)
		{
			str.IndexOf(start);
			str.IndexOf(end);
			string text = str.Substring(start, end - start + 1);
			return text.Substring(1, text.Length - 2);
		}

		public static string ReplacePart(this string str, char start, char end, string replace)
		{
			str.IndexOf(start);
			str.IndexOf(end);
			string text = str.Substring(start, end - start + 1);
			text.Substring(1, text.Length - 2);
			return str.Replace(text, replace);
		}

		public static string TitleCase(this string str)
		{
			return Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(str);
		}

		public static Vector3 Clamp(this Vector3 vec, float max)
		{
			return new Vector3(Mathf.Clamp(vec.x, 0f, 1f), Mathf.Clamp(vec.y, 0f, 1f), Mathf.Clamp(vec.z, 0f, 1f));
		}
	}
}
