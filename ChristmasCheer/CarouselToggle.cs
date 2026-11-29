using UnityEngine;

namespace ChristmasCheer;

/// <summary>
/// Lets players start and stop the carousel from its hover text ([E] Start / Stop), like CoreWoodExtras' fish pond.
/// Whether it is running is kept in the piece's ZDO, so everyone sees the same; stopping pauses the animation where it is.
/// While it runs it plays its music (if the piece has an AudioSource), which pauses and carries on with it.
/// </summary>
internal class CarouselToggle : MonoBehaviour, Hoverable, Interactable
{
	private static readonly int s_stopped = "mm_xmas_carousel_stopped".GetStableHashCode();

	private ZNetView _nview;
	private Piece _piece;
	private Animator _animator;
	private AudioSource _music;
	private bool _musicPaused;

	private void Awake()
	{
		_nview = GetComponent<ZNetView>();
		_piece = GetComponent<Piece>();
		_animator = GetComponentInChildren<Animator>();
		_music = GetComponent<AudioSource>();
		if (_nview == null || !_nview.IsValid())
		{
			return;   // (the build ghost, or not yet in the world)
		}
		if (_music != null && AudioMan.instance != null)
		{
			_music.outputAudioMixerGroup = AudioMan.instance.m_ambientMixer;   // follows the game's ambient volume
		}
		SyncState();
		// Picks up changes made by other players, and to the music volume
		InvokeRepeating(nameof(SyncState), 0.5f, 0.5f);
	}

	private bool IsStopped => _nview != null && _nview.IsValid() && _nview.GetZDO().GetBool(s_stopped);

	private void SyncState()
	{
		if (_nview == null || !_nview.IsValid())
		{
			return;
		}
		bool running = !IsStopped;
		if (_animator != null)
		{
			float speed = running ? 1f : 0f;
			if (_animator.speed != speed)
			{
				_animator.speed = speed;
			}
		}
		if (_music != null && _music.clip != null)
		{
			float volume = MainConfig.carouselMusicVolume.Value;
			_music.volume = volume;
			bool play = running && volume > 0f;
			if (play && !_music.isPlaying)
			{
				// Carries on from where it was paused
				if (_musicPaused)
				{
					_music.UnPause();
				}
				else
				{
					_music.Play();
				}
				_musicPaused = false;
			}
			else if (!play && _music.isPlaying)
			{
				_music.Pause();
				_musicPaused = true;
			}
		}
	}

	public string GetHoverText()
	{
		if (_nview == null || !_nview.IsValid())
		{
			return "";
		}
		string action = IsStopped ? "$text_xmas_carousel_start" : "$text_xmas_carousel_stop";
		return Localization.instance.Localize(GetHoverName() + "\n[<color=yellow><b>$KEY_Use</b></color>] " + action);
	}

	public string GetHoverName() => _piece != null ? _piece.m_name : "$piece_xmas_carousel";

	public float GetHoverOffset() => 0f;

	public bool Interact(Humanoid user, bool hold, bool alt)
	{
		if (hold || !(user is Player) || _nview == null || !_nview.IsValid())
		{
			return false;
		}
		// Only players with access to the ward it stands in (like a door)
		if (!PrivateArea.CheckAccess(transform.position))
		{
			return true;
		}
		_nview.ClaimOwnership();
		_nview.GetZDO().Set(s_stopped, !IsStopped);
		SyncState();
		return true;
	}

	public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
}
