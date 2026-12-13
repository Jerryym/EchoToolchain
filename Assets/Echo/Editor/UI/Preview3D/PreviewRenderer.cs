using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Echo.Editor.UI
{
	/// <summary>
	/// 预览渲染器
	/// </summary>
	public class PreviewRenderer : IDisposable
	{
		/// <summary>
		/// 预览渲染工具
		/// </summary>
		private readonly PreviewRenderUtility m_previewUtil = null;
		/// <summary>
		/// 资源销毁标识符
		/// </summary>
		private bool m_isDisposed = false;

		private readonly HashSet<GameObject> m_gameObjects = new HashSet<GameObject>();

		public Camera Camera => m_previewUtil.camera;

		public PreviewRenderer()
		{
			m_previewUtil = new PreviewRenderUtility();

			//初始化
			InitCamera();
			InitLights();
		}

		public void Dispose()
		{
			if (m_isDisposed)
				return;

			m_isDisposed = true;
			//清空预览渲染工具
			m_previewUtil.Cleanup();
		}

		/// <summary>
		/// 渲染
		/// </summary>
		public Texture Render(Rect rect)
		{
			//m_previewUtil.BeginPreview(rect, GUIStyle.none);
			//m_previewUtil.Render(true, false);
			//return m_previewUtil.EndPreview();

			var sw = System.Diagnostics.Stopwatch.StartNew();

			m_previewUtil.BeginPreview(rect, GUIStyle.none);
			double beginTime = sw.Elapsed.TotalMilliseconds;

			m_previewUtil.Render(true, false);
			double renderTime = sw.Elapsed.TotalMilliseconds;

			Texture texture = m_previewUtil.EndPreview();
			double endTime = sw.Elapsed.TotalMilliseconds;

			Debug.Log(
				$"BeginPreview: {beginTime:F2}ms | " +
				$"Render: {renderTime - beginTime:F2}ms | " +
				$"EndPreview: {endTime - renderTime:F2}ms | " +
				$"Total: {endTime:F2}ms"
			);

			return texture;
		}

		/// <summary>
		/// 添加预览对象
		/// </summary>
		public void AddGameObject(GameObject go)
		{
			if (go == null)
				return;

			//判断预览对象是否已存在
			if (m_gameObjects.Contains(go))
				return;

			//判断是否为根对象
			if (go.transform.parent != null)
				throw new ArgumentException("预览对象必须为根对象", nameof(go));

			m_previewUtil.AddSingleGO(go);
			m_gameObjects.Add(go);
		}

		/// <summary>
		/// 移除预览对象
		/// </summary>
		public void RemoveGameObject(GameObject go)
		{
			if (go == null)
				return;

			if (!m_gameObjects.Remove(go))
				return;

			UnityEngine.Object.DestroyImmediate(go);
		}

		/// <summary>
		/// 清空预览
		/// </summary>
		public void Clear()
		{
			foreach (GameObject go in m_gameObjects)
			{
				if (go != null)
					UnityEngine.Object.DestroyImmediate(go);
			}

			m_gameObjects.Clear();
		}

		/// <summary>
		/// 初始化相机
		/// </summary>
		private void InitCamera()
		{
			Camera camera = m_previewUtil.camera;
			camera.clearFlags = CameraClearFlags.SolidColor;//使用纯色背景
			camera.backgroundColor = new Color(0.16f, 0.16f, 0.16f, 1.0f);//背景色
			camera.allowHDR = false;//拒绝HDR
			camera.allowMSAA = true;//开启MSAA抗锯齿
		}

		/// <summary>
		/// 初始化光照
		/// </summary>
		private void InitLights()
		{
			//默认两个光源
			Light[] lights = m_previewUtil.lights;

			//主光源
			lights[0].type = LightType.Directional;//方向光
			lights[0].color = Color.white;//颜色
			lights[0].intensity = 1.0f;//颜色
			lights[0].transform.rotation = Quaternion.Euler(45.0f, -30.0f, 0.0f);

			//补光源
			lights[1].type = LightType.Directional;//方向光
			lights[1].color = Color.white;//颜色
			lights[1].intensity = 0.5f;//强度
			lights[1].transform.rotation = Quaternion.Euler(30.0f, 150.0f, 0.0f);

			//环境光设置
			m_previewUtil.ambientColor = new Color(0.25f, 0.25f, 0.25f);
		}
	}
}
