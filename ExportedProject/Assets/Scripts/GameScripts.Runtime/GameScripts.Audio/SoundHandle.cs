namespace GameScripts.Audio
{
	public readonly struct SoundHandle
	{
		private readonly SoundVoice voice;

		private readonly int playbackId;

		public bool IsActive => voice != null && voice.IsActive(playbackId); // [recovered] (SoundVoice.IsActive inlined)

		// [recovered]
		public SoundHandle(SoundVoice voice, int playbackId)
		{
			this.voice = voice;
			this.playbackId = playbackId;
		}

		// [recovered] (SoundVoice.SetVolumeScale inlined)
		public void SetVolumeScale(float volumeScale)
		{
			if (IsActive)
			{
				voice.SetVolumeScale(volumeScale);
			}
		}

		// [recovered] (SoundVoice.Stop inlined)
		public void Stop(float fadeOutSeconds = 0f)
		{
			if (voice != null)
			{
				voice.Stop(playbackId, fadeOutSeconds);
			}
		}
	}
}
