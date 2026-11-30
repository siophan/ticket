namespace GameScripts.Audio
{
	public readonly struct SoundVariation
	{
		public int ClipIndex { get; }

		public float Volume { get; }

		public float Pitch { get; }

		public float StartPosition { get; }

		public SoundVariation(int clipIndex, float volume, float pitch, float startPosition)
		{
			ClipIndex = 0;
			Volume = 0f;
			Pitch = 0f;
			StartPosition = 0f;
		}
	}
}
