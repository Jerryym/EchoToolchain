using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Echo.Editor.UI
{
	/// <summary>
	/// 3D预览组件
	/// </summary>
	public class Preview3DElement : VisualElement, IDisposable
	{
		/// <summary>
		/// 预览渲染器
		/// </summary>
		private PreviewRenderer m_renderer = null;
		/// <summary>
		/// 预览相机
		/// </summary>
		private PreviewCamera m_camera = null;

		/// <summary>
		/// 预览图像
		/// </summary>
		private Image m_previewImage = null;

		/// <summary>
		/// 预览区域
		/// </summary>
		private Rect m_previewRect;

		/// <summary>
		/// 渲染任务
		/// </summary>
		private IVisualElementScheduledItem m_renderSchedule;

		/// 资源销毁标识符
		/// </summary>
		private bool m_isDisposed = false;


		public Preview3DElement()
		{
			m_renderer = new PreviewRenderer();

			m_renderer = new PreviewRenderer();
			m_camera = new PreviewCamera(m_renderer.Camera);

			m_previewImage = new Image();
			m_previewImage.scaleMode = ScaleMode.StretchToFill;
			m_previewImage.pickingMode = PickingMode.Ignore;
			m_previewImage.style.position = Position.Absolute;
			m_previewImage.style.left = 0;
			m_previewImage.style.right = 0;
			m_previewImage.style.top = 0;
			m_previewImage.style.bottom = 0;
			Add(m_previewImage);

			//注册事件
			RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
			RegisterCallback<PointerDownEvent>(OnPointerDown);
			RegisterCallback<PointerMoveEvent>(OnPointerMove);
			RegisterCallback<PointerUpEvent>(OnPointerUp);
			RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
			RegisterCallback<WheelEvent>(OnWheel);
			RegisterCallback<KeyDownEvent>(OnKeyDown);
		}

		public void Dispose()
		{
			if (m_isDisposed)
				return;

			m_isDisposed = true;

			//停止渲染任务
			m_renderSchedule?.Pause();

			//注销事件
			UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
			UnregisterCallback<PointerDownEvent>(OnPointerDown);
			UnregisterCallback<PointerMoveEvent>(OnPointerMove);
			UnregisterCallback<PointerUpEvent>(OnPointerUp);
			UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
			UnregisterCallback<WheelEvent>(OnWheel);
			UnregisterCallback<KeyDownEvent>(OnKeyDown);

			//解除纹理引用
			m_previewImage.image = null;
			//清空渲染器
			m_renderer.Dispose();
		}

		/// <summary>
		/// 添加预览对象
		/// </summary>
		public void AddGameObject(GameObject go)
		{
			if (go == null)
				return;

			m_renderer.AddGameObject(go);
			ScheduleRender();
		}

		/// <summary>
		/// 移除预览对象
		/// </summary>
		public void RemoveGameObject(GameObject go)
		{
			if (go == null)
				return;

			m_renderer.RemoveGameObject(go);
			ScheduleRender();
		}

		/// <summary>
		/// 清空预览
		/// </summary>
		public void ClearPreview()
		{
			m_renderer.Clear();
			ScheduleRender();
		}

		/// <summary>
		/// 渲染
		/// </summary>
		private void Render()
		{
			if (m_previewRect.width <= 0 || m_previewRect.height <= 0)
				return;

			m_previewImage.image = m_renderer.Render(m_previewRect); ;
			m_previewImage.MarkDirtyRepaint();
		}

		private void ScheduleRender()
		{
			if (m_renderSchedule == null)
				m_renderSchedule = schedule.Execute(Render);//创建任务
			else
				m_renderSchedule.ExecuteLater(0);//取消原有执行计划
		}

		#region Event Functions
		private void OnGeometryChanged(GeometryChangedEvent evt)
		{
			Debug.Log($"旧尺寸: {evt.oldRect}, 新尺寸: {evt.newRect}");

			m_previewRect = evt.newRect;
			if (m_previewRect.width <= 0 || m_previewRect.height <= 0)
				return;

			//尺寸相同时，不触发渲染
			if (evt.oldRect.width == m_previewRect.width && evt.oldRect.height == m_previewRect.height)
				return;

			ScheduleRender();
		}

		/// <summary>
		/// 鼠标按下事件
		/// </summary>
		private void OnPointerDown(PointerDownEvent evt)
		{
			Debug.Log("OnPointerDown");
			//获取焦点
			Focus();

			if (evt.button != (int)MouseButton.MiddleMouse && evt.button != (int)MouseButton.RightMouse)
				return;

			PointerCaptureHelper.CapturePointer(this, evt.pointerId);
			evt.StopPropagation();
		}

		/// <summary>
		/// 鼠标移动事件
		/// </summary>
		private void OnPointerMove(PointerMoveEvent evt)
		{
			Debug.Log("OnPointerMove");
			if (!PointerCaptureHelper.HasPointerCapture(this, evt.pointerId))
				return;

			int rightMask = 1 << (int)MouseButton.RightMouse;
			int middleMask = 1 << (int)MouseButton.MiddleMouse;
			if ((evt.pressedButtons & rightMask) != 0)//旋转
			{
				m_camera.Rotate(evt.deltaPosition);
				ScheduleRender();
			}
			else if ((evt.pressedButtons & middleMask) != 0)//平移
			{
				m_camera.Pan(evt.deltaPosition, m_previewRect.height);
				ScheduleRender();
			}
		}

		/// <summary>
		/// 鼠标施放事件
		/// </summary>
		private void OnPointerUp(PointerUpEvent evt)
		{
			Debug.Log("OnPointerUp");
			if (!PointerCaptureHelper.HasPointerCapture(this, evt.pointerId))
				return;

			int rightMask = 1 << (int)MouseButton.RightMouse;
			int middleMask = 1 << (int)MouseButton.MiddleMouse;
			if (evt.button != (int)MouseButton.MiddleMouse && evt.button != (int)MouseButton.RightMouse)
				return;

			if ((evt.pressedButtons & (rightMask | middleMask)) != 0)
				return;

			PointerCaptureHelper.ReleasePointer(this, evt.pointerId);
			evt.StopPropagation();
		}

		/// <summary>
		/// Pointer捕获丢失事件
		/// </summary>
		private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
		{
			Debug.Log("OnPointerCaptureOut");
		}

		/// <summary>
		/// 滚轮事件
		/// </summary>
		private void OnWheel(WheelEvent evt)
		{
			Debug.Log("OnWheel");
			if (Mathf.Approximately(evt.delta.y, 0f))
				return;

			//缩放
			m_camera.Zoom(evt.delta.y);
			ScheduleRender();
			evt.StopPropagation();
		}

		/// <summary>
		/// 键盘按下事件
		/// </summary>
		private void OnKeyDown(KeyDownEvent evt)
		{
			Debug.Log("OnKeyDown");
			if (evt.keyCode != KeyCode.F)
				return;

			//居中聚焦
			//m_camera.FocusAll();
			ScheduleRender();
			evt.StopPropagation();
		}
		#endregion

	}
}
