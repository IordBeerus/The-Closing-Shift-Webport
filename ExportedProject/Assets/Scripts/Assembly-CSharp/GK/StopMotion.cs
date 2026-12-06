using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GK
{
	public class StopMotion : MonoBehaviour
	{
		private struct STransform
		{
			public Vector3 LocalPosition;

			public Quaternion LocalRotation;

			public Vector3 LocalScale;

			public static STransform FromTransform(Transform t)
			{
				return new STransform
				{
					LocalPosition = t.localPosition,
					LocalRotation = t.localRotation,
					LocalScale = t.localScale
				};
			}

			public void WriteTo(Transform t)
			{
				t.localPosition = LocalPosition;
				t.localRotation = LocalRotation;
				t.localScale = LocalScale;
			}
		}

		public Transform RootBone;

		public int StoppedFrameCount = 5;

		private int recordedFrame = -1;

		private List<Transform> transforms;

		private List<STransform> actualPositions;

		private List<STransform> renderedPositions;

		private IEnumerator endOfFrameCoroutine;

		private void OnEnable()
		{
			transforms = null;
			actualPositions = null;
			renderedPositions = null;
			endOfFrameCoroutine = EndOfFrameCoroutine();
			StartCoroutine(endOfFrameCoroutine);
		}

		private void OnDisable()
		{
			StopCoroutine(endOfFrameCoroutine);
		}

		private void LateUpdate()
		{
			if (transforms == null)
			{
				transforms = new List<Transform>(RootBone.GetComponentsInChildren<Transform>());
			}
			RecordTransform(ref actualPositions);
			if (renderedPositions == null || Time.frameCount - recordedFrame >= StoppedFrameCount)
			{
				recordedFrame = Time.frameCount;
				RecordTransform(ref renderedPositions);
			}
			else
			{
				RestoreRecord(renderedPositions);
			}
		}

		private IEnumerator EndOfFrameCoroutine()
		{
			WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();
			while (true)
			{
				yield return endOfFrame;
				RestoreRecord(actualPositions);
			}
		}

		private void RecordTransform(ref List<STransform> record)
		{
			if (record == null)
			{
				record = new List<STransform>(transforms.Count);
				{
					foreach (Transform transform in transforms)
					{
						record.Add(STransform.FromTransform(transform));
					}
					return;
				}
			}
			for (int i = 0; i < transforms.Count; i++)
			{
				record[i] = STransform.FromTransform(transforms[i]);
			}
		}

		private void RestoreRecord(List<STransform> record)
		{
			for (int i = 0; i < transforms.Count; i++)
			{
				record[i].WriteTo(transforms[i]);
			}
		}

		private void Reset()
		{
			SkinnedMeshRenderer componentInChildren = GetComponentInChildren<SkinnedMeshRenderer>();
			if (componentInChildren != null)
			{
				RootBone = componentInChildren.rootBone;
			}
			else
			{
				RootBone = null;
			}
			StoppedFrameCount = 5;
		}
	}
}
