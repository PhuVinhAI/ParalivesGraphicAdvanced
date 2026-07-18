using System;
using UnityEngine;

public sealed class UnityLayersManager
{
	public struct GameObjectsLayers
	{
		public int Default;

		public int TransparentFX;

		public int UI;

		public int IgnoreRaycast;

		public int Water;

		public int PostProcess;

		public int Wall;

		public int Floor;

		public int Object;

		public int Terrain;

		public int ResizeWidget;

		public int CharacterVisual;

		public int ThumbnailGeneration;

		public int NavmeshOnly;

		public int FloorNavmeshColliderOnTerrain;

		public int ObjectWithStencilBufferHole;

		public int AfterStencilBuffer;

		public int ObjectUnraycastable;

		public int FloorInvisible;

		public int WallInvisible;

		public int SurfaceLayerMask;

		public int SuperRaycast;
	}

	public struct NavmeshAreaLayers
	{
		public int AllAreas;

		public int Walkable;

		public int NotWalkable;

		public int Jump;

		public int Floor;

		public int Terrain;

		public int Stairs;
	}

	private static readonly Lazy<UnityLayersManager> lazy = new Lazy<UnityLayersManager>(() => new UnityLayersManager());

	public GameObjectsLayers GameObjects;

	public NavmeshAreaLayers NavmeshArea;

	public int RaycastLayerMask;

	public int AllWalkableAreaMask;

	public int AllFloorsLayerMask;

	public static UnityLayersManager Instance => lazy.Value;

	private UnityLayersManager()
	{
		GameObjects = new GameObjectsLayers
		{
			Default = 0,
			TransparentFX = 1,
			IgnoreRaycast = 2,
			Water = 4,
			UI = 5,
			PostProcess = LayerMask.NameToLayer("PostProcess"),
			Wall = LayerMask.NameToLayer("Wall"),
			Floor = LayerMask.NameToLayer("Floor"),
			Object = LayerMask.NameToLayer("Object"),
			Terrain = LayerMask.NameToLayer("Terrain"),
			ResizeWidget = LayerMask.NameToLayer("ResizeWidget"),
			CharacterVisual = LayerMask.NameToLayer("CharacterVisual"),
			ThumbnailGeneration = LayerMask.NameToLayer("ThumbnailGeneration"),
			NavmeshOnly = LayerMask.NameToLayer("NavmeshOnly"),
			FloorNavmeshColliderOnTerrain = LayerMask.NameToLayer("FloorNavmeshColliderOnTerrain"),
			ObjectUnraycastable = LayerMask.NameToLayer("ObjectUnraycastable"),
			FloorInvisible = LayerMask.NameToLayer("FloorInvisible"),
			WallInvisible = LayerMask.NameToLayer("WallInvisible"),
			ObjectWithStencilBufferHole = LayerMask.NameToLayer("ObjectWithStencilBufferHole"),
			AfterStencilBuffer = LayerMask.NameToLayer("AfterStencilBuffer"),
			SuperRaycast = LayerMask.NameToLayer("SuperRaycast")
		};
		RaycastLayerMask = ~((1 << GameObjects.FloorNavmeshColliderOnTerrain) | (1 << GameObjects.FloorInvisible) | (1 << GameObjects.WallInvisible) | (1 << GameObjects.NavmeshOnly) | (1 << GameObjects.ObjectUnraycastable));
		AllFloorsLayerMask = (1 << GameObjects.Floor) | (1 << GameObjects.FloorInvisible);
		GameObjects.SurfaceLayerMask = (1 << GameObjects.Floor) | (1 << GameObjects.NavmeshOnly) | (1 << GameObjects.Object) | (1 << GameObjects.FloorInvisible) | (1 << GameObjects.ObjectUnraycastable);
		NavmeshArea = new NavmeshAreaLayers
		{
			AllAreas = -1,
			Walkable = 0,
			NotWalkable = 1,
			Jump = 2,
			Floor = 3,
			Terrain = 4,
			Stairs = 5
		};
		AllWalkableAreaMask = (1 << NavmeshArea.Walkable) | (1 << NavmeshArea.Jump) | (1 << NavmeshArea.Floor) | (1 << NavmeshArea.Terrain);
	}
}
