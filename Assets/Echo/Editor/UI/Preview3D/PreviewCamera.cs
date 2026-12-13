using UnityEngine;

namespace Echo.Editor.UI
{
	/// <summary>
	/// 预览相机
	/// </summary>
	public class PreviewCamera
	{
		private Camera m_camera;

		public Vector3 Position
		{
			get => m_camera.transform.position;
			set => m_camera.transform.position = value;
		}

		public Quaternion Rotation
		{
			get => m_camera.transform.rotation;
			set => m_camera.transform.rotation = value;
		}

		/// <summary>
		/// 近平面
		/// </summary>
		public float NearClipPlane
		{
			get => m_camera.nearClipPlane;
			set => m_camera.nearClipPlane = value;
		}

		/// <summary>
		/// 远平面
		/// </summary>
		public float FarClipPlane
		{
			get => m_camera.farClipPlane;
			set => m_camera.farClipPlane = value;
		}

		/// <summary>
		/// 视野角度
		/// </summary>
		public float FieldOfView
		{
			get => m_camera.fieldOfView;
			set => m_camera.fieldOfView = value;
		}

		/// <summary>
		/// 正交投影
		/// </summary>
		public bool Orthographic
		{
			get => m_camera.orthographic;
			set => m_camera.orthographic = value;
		}

		/// <summary>
		/// 正交投影大小
		/// </summary>
		public float OrthographicSize
		{
			get => m_camera.orthographicSize;
			set => m_camera.orthographicSize = value;
		}

		/// <summary>
		/// 旋转中心
		/// </summary>
		private Vector3 m_pivot = Vector3.zero;
		/// <summary>
		/// 垂直旋转角度
		/// </summary>
		private float m_pitch;
		/// <summary>
		/// 旋转速度
		/// </summary>
		private const float RotationSpeed = 0.5f;
		/// <summary>
		/// 最小垂直旋转角度
		/// </summary>
		private const float MinPitch = -89f;
		/// <summary>
		/// 最大垂直旋转角度
		/// </summary>
		private const float MaxPitch = 89f;

		/// <summary>
		/// 缩放速度
		/// </summary>
		private const float ZoomSpeed = 0.03f;
		/// <summary>
		/// 最小缩放距离或正交尺寸
		/// </summary>
		private const float MinZoom = 0.01f;
		/// <summary>
		/// 最大缩放距离或正交尺寸
		/// </summary>
		private const float MaxZoom = 1000f;

		public PreviewCamera(Camera camera)
		{
			m_camera = camera;
			m_camera.transform.position = new Vector3(0f, 3f, -5f);
			m_camera.transform.LookAt(m_pivot);

			NearClipPlane = 0.01f;
			FarClipPlane = 1000f;
			FieldOfView = 60f;

			Orthographic = false;
			OrthographicSize = 5f;

			//初始化俯仰角
			Vector3 offset = m_camera.transform.position - m_pivot;
			m_pitch = Mathf.Atan2(offset.y, new Vector2(offset.x, offset.z).magnitude) * Mathf.Rad2Deg;
		}

		/// <summary>
		/// 平移
		/// </summary>
		public void Pan(Vector2 delta, float viewportHeight)
		{
			if (viewportHeight <= 0f)
				return;

			Transform transform = m_camera.transform;
			float viewHeight;
			if (m_camera.orthographic)
			{
				viewHeight = 2f * m_camera.orthographicSize;
			}
			else
			{
				float distance = Vector3.Distance(transform.position, m_pivot);
				viewHeight = 2f * distance * Mathf.Tan(m_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
			}

			float scale = viewHeight / viewportHeight;
			Vector3 offset = (-transform.right * delta.x + transform.up * delta.y) * scale;
			transform.position += offset;
			m_pivot += offset;
		}

		/// <summary>
		/// 旋转
		/// </summary>
		public void Rotate(Vector2 delta)
		{
			//水平旋转
			float yawDelta = delta.x * RotationSpeed;
			m_camera.transform.RotateAround(m_pivot, Vector3.up, yawDelta);
			
			//垂直旋转
			float pitchDelta = -delta.y * RotationSpeed;
			float targetPitch = Mathf.Clamp(m_pitch + pitchDelta, MinPitch,MaxPitch);

			
			float pitch = targetPitch - m_pitch;
			m_camera.transform.RotateAround(m_pivot, m_camera.transform.right, pitch);

			//更新俯仰角
			m_pitch = targetPitch;
		}

		/// <summary>
		/// 缩放
		/// </summary>
		public void Zoom(float delta)
		{
			float factor = Mathf.Exp(delta * ZoomSpeed);
			if (m_camera.orthographic)
			{
				m_camera.orthographicSize = Mathf.Clamp(m_camera.orthographicSize * factor, MinZoom, MaxZoom);
				return;
			}

			Transform transform = m_camera.transform;
			Vector3 offset = transform.position - m_pivot;
			float distance = Mathf.Clamp(offset.magnitude * factor, MinZoom, MaxZoom);
			transform.position = m_pivot + offset.normalized * distance;
		}
	}
}
