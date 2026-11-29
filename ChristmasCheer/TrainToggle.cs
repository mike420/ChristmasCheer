using UnityEngine;

namespace ChristmasCheer;

/// <summary>
/// [E] to start and stop the toy train (see <see cref="AnimatedPieceToggle"/>). While it runs it chugs, and blows its
/// whistle now and then, both at the Christmas Toy Train / Sound Volume setting.
/// </summary>
internal class TrainToggle : AnimatedPieceToggle
{
	internal const string WhistleChild = "whistle";   // the child object holding the whistle's AudioSource
	private const float WhistleMinDelay = 20f;        // seconds of running between whistles, chosen at random
	private const float WhistleMaxDelay = 60f;

	private static readonly int s_stopped = "mm_xmas_train_stopped".GetStableHashCode();

	private AudioSource _whistle;
	private float _nextWhistle;

	protected override int StoppedKey => s_stopped;

	protected override float SoundVolume => MainConfig.trainSoundVolume.Value;

	protected override void Awake()
	{
		base.Awake();
		Transform child = transform.Find(WhistleChild);
		_whistle = child != null ? child.GetComponent<AudioSource>() : null;
		if (_whistle != null && AudioMan.instance != null)
		{
			_whistle.outputAudioMixerGroup = AudioMan.instance.m_ambientMixer;   // follows the game's ambient volume
		}
		_nextWhistle = Random.Range(WhistleMinDelay, WhistleMaxDelay);
	}

	private void Update()
	{
		// Counts down only while the train runs, so a stopped train never whistles (nor does the build ghost)
		if (_whistle == null || _whistle.clip == null || !IsRunning)
		{
			return;
		}
		_nextWhistle -= Time.deltaTime;
		if (_nextWhistle > 0f)
		{
			return;
		}
		_nextWhistle = Random.Range(WhistleMinDelay, WhistleMaxDelay);
		float volume = SoundVolume;
		if (volume > 0f)
		{
			_whistle.PlayOneShot(_whistle.clip, volume);
		}
	}
}
