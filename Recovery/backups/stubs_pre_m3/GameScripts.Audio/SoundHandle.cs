namespace GameScripts.Audio
{
	public readonly struct SoundHandle
	{
		private readonly SoundVoice voice;

		private readonly int playbackId;

		public bool IsActive => false;

		public SoundHandle(SoundVoice voice, int playbackId)
		{
			this.voice = null;
			this.playbackId = 0;
		}

		public void SetVolumeScale(float volumeScale)
		{
		}

		public void Stop(float fadeOutSeconds = 0f)
		{
		}
	}
}
