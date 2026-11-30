namespace GameScripts.Audio;

public struct SoundVariation
{
	public int ClipIndex => field;

	public float Volume => field;

	public float Pitch => field;

	public float StartPosition => field;

	public SoundVariation(int clipIndex, float volume, float pitch, float startPosition)
	{
		float num = default;
		StartPosition = num;
		Volume = volume;
		Pitch = pitch;
		ClipIndex = clipIndex;
	}
}
