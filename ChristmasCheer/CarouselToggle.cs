using UnityEngine;

namespace ChristmasCheer;

/// <summary>
/// [E] to start and stop the carousel (see <see cref="AnimatedPieceToggle"/>). While it turns it plays its waltz, at the
/// Christmas Carousel / Music Volume setting.
/// </summary>
internal class CarouselToggle : AnimatedPieceToggle
{
	private static readonly int s_stopped = "mm_xmas_carousel_stopped".GetStableHashCode();

	protected override int StoppedKey => s_stopped;

	protected override float SoundVolume => MainConfig.carouselMusicVolume.Value;
}
