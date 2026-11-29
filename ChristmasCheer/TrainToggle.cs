using UnityEngine;

namespace ChristmasCheer;

/// <summary>[E] to start and stop the toy train (see <see cref="AnimatedPieceToggle"/>).</summary>
internal class TrainToggle : AnimatedPieceToggle
{
	private static readonly int s_stopped = "mm_xmas_train_stopped".GetStableHashCode();

	protected override int StoppedKey => s_stopped;
}
