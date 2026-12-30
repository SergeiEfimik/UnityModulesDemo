using Cysharp.Threading.Tasks;
using Modules.Audio.Data;

namespace Modules.Audio
{
    public sealed class AudioService : IAudioService
    {
        public void Play(AudioSampleId id, float speed = 1) { }
        public void PlayOneShot(AudioSampleId id) { }
        public void SwitchMusic(AudioSampleId id) { }
        public void Stop(AudioSampleId id) { }
        public void Mute(AudioGroupId id) { }
        public void Unmute(AudioGroupId id) { }
        public void SetSpeed(AudioSampleId id, float speed) { }
        public void Crossfade(AudioSampleId fromId, AudioSampleId toId, float duration) { }
        public UniTask PlayCascade(AudioSampleId id, int count, float minDelay, float maxDelay) => default;
    }
}