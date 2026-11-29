using UnityEngine;

namespace ChristmasCheer;

/// <summary>
/// Lets players start and stop an animated piece from its hover text ([E] Start / Stop), like CoreWoodExtras' fish pond.
/// Whether it is running is kept in the piece's ZDO, so everyone sees the same; stopping pauses the animation where it
/// is. If the piece has an AudioSource and <see cref="SoundVolume"/> is above 0, its sound plays while it runs, and
/// pauses and carries on with it. Each piece has its own subclass, naming the ZDO key its state is saved under.
/// </summary>
internal abstract class AnimatedPieceToggle : MonoBehaviour, Hoverable, Interactable
{
	private ZNetView _nview;
	private Piece _piece;
	private Animator _animator;
	private AudioSource _sound;
	private bool _soundPaused;

	/// <summary>The ZDO key that holds whether the piece is stopped (it runs by default).</summary>
	protected abstract int StoppedKey { get; }

	/// <summary>The volume of the piece's sound, from 0 (off) to 1. Pieces without a sound leave it at 0.</summary>
	protected virtual float SoundVolume => 0f;

	protected virtual void Awake()
	{
		_nview = GetComponent<ZNetView>();
		_piece = GetComponent<Piece>();
		_animator = GetComponentInChildren<Animator>();
		_sound = GetComponent<AudioSource>();
		if (_nview == null || !_nview.IsValid())
		{
			return;   // (the build ghost, or not yet in the world)
		}
		if (_sound != null && AudioMan.instance != null)
		{
			_sound.outputAudioMixerGroup = AudioMan.instance.m_ambientMixer;   // follows the game's ambient volume
		}
		SyncState();
		// Picks up changes made by other players, and to the sound's volume
		InvokeRepeating(nameof(SyncState), 0.5f, 0.5f);
	}

	private bool IsStopped => _nview != null && _nview.IsValid() && _nview.GetZDO().GetBool(StoppedKey);

	/// <summary>Whether the piece is placed in the world and running (never for the build ghost).</summary>
	protected bool IsRunning => _nview != null && _nview.IsValid() && !_nview.GetZDO().GetBool(StoppedKey);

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
		if (_sound != null && _sound.clip != null)
		{
			float volume = SoundVolume;
			_sound.volume = volume;
			bool play = running && volume > 0f;
			if (play && !_sound.isPlaying)
			{
				// Carries on from where it was paused
				if (_soundPaused)
				{
					_sound.UnPause();
				}
				else
				{
					_sound.Play();
				}
				_soundPaused = false;
			}
			else if (!play && _sound.isPlaying)
			{
				_sound.Pause();
				_soundPaused = true;
			}
		}
	}

	public string GetHoverText()
	{
		if (_nview == null || !_nview.IsValid())
		{
			return "";
		}
		string action = IsStopped ? "$text_xmas_start" : "$text_xmas_stop";
		return Localization.instance.Localize(GetHoverName() + "\n[<color=yellow><b>$KEY_Use</b></color>] " + action);
	}

	public string GetHoverName() => _piece != null ? _piece.m_name : "";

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
		_nview.GetZDO().Set(StoppedKey, !IsStopped);
		SyncState();
		return true;
	}

	public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
}
