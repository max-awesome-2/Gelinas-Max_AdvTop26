using UnityEngine.UIElements;
using UnityEngine;
using System;

namespace GraphProcessor
{
	/// <summary>
	/// Element that overlays the graph like the blackboard
	/// </summary>
	[System.Serializable]
	public class PinnedElement
	{
		public static readonly Vector2	defaultSize = new Vector2(150, 200);

		public Rect				position = new Rect(Vector2.zero, defaultSize);
		public bool				opened = true;
		public SerializableType	editorType;

		public PinnedElement(Type editorType)
		{
			this.editorType = new SerializableType(editorType);
		}

        #region Additional Methods
		/// <summary>
		/// Called when the parent graph view is closed. Do any necessary cleanup here.
		/// </summary>
        public virtual void DoCleanup()
        {

        }
        #endregion
    }
}