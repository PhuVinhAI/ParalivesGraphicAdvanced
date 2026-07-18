using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	public HybridPlayer HybridPlayer1;

	private List<HybridPlayer> _hybridPlayers = new List<HybridPlayer>();

	private static WallVisibilityState _wallVisibility;

	public static bool OverrideFull;

	public static PlayerManager Instance { get; private set; }

	public int PlayerCount => Players.Count;

	public int MaxPlayerCount => 4;

	public List<Player> Players { get; set; } = new List<Player>();

	public static WallVisibilityState WallVisibility
	{
		get
		{
			if (OverrideFull)
			{
				return WallVisibilityState.Full;
			}
			return _wallVisibility;
		}
		set
		{
			_wallVisibility = value;
		}
	}

	private void Awake()
	{
		Instance = this;
		ResetAllPlayers();
	}

	public HybridPlayer GetHybridPlayer(int index)
	{
		return _hybridPlayers[index];
	}

	public HybridPlayer GetHybridPlayer(Player player)
	{
		return _hybridPlayers[player.PlayerIndex];
	}

	public void AddPlayer()
	{
		if (PlayerCount == MaxPlayerCount)
		{
			return;
		}
		Player player = new Player();
		int count = Players.Count;
		player.PlayerIndex = count;
		Players.Add(player);
		foreach (Player player2 in Players)
		{
			RefreshPlayerInputs(player2);
		}
		RefreshHybridPlayers();
	}

	public void RefreshPlayerInputs(Player player)
	{
		player.MouseAndKeyboardOwner = PlayerCount == 1 || player.PlayerIndex == 0;
		player.GamePadIndex = ((PlayerCount != 1) ? ((PlayerCount > 1 && player.PlayerIndex == 0) ? (-1) : (player.PlayerIndex - 1)) : 0);
	}

	public void RefreshHybridPlayers()
	{
		for (int i = 0; i < PlayerCount; i++)
		{
			if (i >= _hybridPlayers.Count)
			{
				HybridPlayer hybridPlayer = ((i == 0) ? HybridPlayer1 : Object.Instantiate(HybridPlayer1, HybridPlayer1.transform.parent));
				hybridPlayer.Player = Players[i];
				_hybridPlayers.Add(hybridPlayer);
				if (i > 0)
				{
					hybridPlayer.name = "Player" + i;
					Object.Destroy(hybridPlayer.gameObject.GetComponentInChildren<AudioListener>(includeInactive: true));
				}
			}
		}
		for (int j = 0; j < _hybridPlayers.Count; j++)
		{
			if (j >= PlayerCount)
			{
				Object.Destroy(_hybridPlayers[j]);
				j--;
			}
		}
		RefreshCameraViewports();
	}

	public void ResetAllPlayers()
	{
		for (int i = 1; i < _hybridPlayers.Count; i++)
		{
			Object.Destroy(_hybridPlayers[i].gameObject);
		}
		HybridPlayer1.UIManager.HideAllWindows();
		Players.Clear();
		_hybridPlayers.Clear();
		AddPlayer();
		WallVisibility = WallVisibilityState.Full;
	}

	private void RefreshCameraViewports()
	{
		if (PlayerCount == 1)
		{
			_hybridPlayers[0].SetCameraRect(new Rect(0f, 0f, 1f, 1f));
		}
		else if (PlayerCount == 2)
		{
			_hybridPlayers[0].SetCameraRect(new Rect(0f, 0f, 0.5f, 1f));
			_hybridPlayers[1].SetCameraRect(new Rect(0.5f, 0f, 0.5f, 1f));
		}
		else if (PlayerCount == 3)
		{
			_hybridPlayers[0].SetCameraRect(new Rect(0f, 0.5f, 1f, 0.5f));
			_hybridPlayers[1].SetCameraRect(new Rect(0f, 0f, 0.5f, 0.5f));
			_hybridPlayers[2].SetCameraRect(new Rect(0.5f, 0f, 0.5f, 0.5f));
		}
		else if (PlayerCount == 4)
		{
			_hybridPlayers[0].SetCameraRect(new Rect(0f, 0.5f, 0.5f, 0.5f));
			_hybridPlayers[1].SetCameraRect(new Rect(0.5f, 0.5f, 0.5f, 0.5f));
			_hybridPlayers[2].SetCameraRect(new Rect(0f, 0f, 0.5f, 0.5f));
			_hybridPlayers[3].SetCameraRect(new Rect(0.5f, 0f, 0.5f, 0.5f));
		}
	}

	public void SetTempVisibility(ItemObjectRoot item)
	{
		if (item.IsWallItem && !(item.Hole == null))
		{
			OverrideFull = true;
			BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		}
	}

	public void ResetWallVisibility(ItemObjectRoot item)
	{
		if (item.IsWallItem)
		{
			OverrideFull = false;
			BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		}
	}

	public void SetPlayerCameraLayer(Player player, int layer, ulong lotGUID)
	{
		if (player.LotLayers.ContainsKey(lotGUID) && (!TownManager.Instance.HasCurrentTown || TownManager.Instance.CurrentTown.TownLotGUID != lotGUID))
		{
			(int, int, int) tuple = player.LotLayers[lotGUID];
			int num = math.clamp(layer, tuple.Item2, tuple.Item3);
			if (num != tuple.Item1)
			{
				player.SetLayerInLot(lotGUID, num);
				BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
			}
		}
	}
}
