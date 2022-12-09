using UnityEngine;
using UnityEngine.UIElements;

namespace Undermine.Utilities
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip dig;
        [SerializeField] private AudioClip flag;
        [SerializeField] private AudioClip explosion;
        [SerializeField] private AudioClip victory;
        [SerializeField] private AudioClip defeat;
        [SerializeField] private AudioClip click;

        private static SoundPlayer instance;
        private AudioSource source;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            source = GetComponent<AudioSource>();
            DontDestroyOnLoad(gameObject);
        }

        public static void Play(Sound sound, float pitch = 1f, float volume = 1f)
        {
            if (instance == null) return;

            AudioClip clip = instance.Clip(sound);
            if (clip == null) return;

            instance.source.pitch = pitch;
            instance.source.PlayOneShot(clip, volume);
        }

        public static void AddClickSounds(VisualElement root) =>
            root.Query<Button>().ForEach(button => button.clicked += () => Play(Sound.Click));

        private AudioClip Clip(Sound sound)
        {
            switch (sound)
            {
                case Sound.Dig: return dig;
                case Sound.Flag: return flag;
                case Sound.Explosion: return explosion;
                case Sound.Victory: return victory;
                case Sound.Defeat: return defeat;
                default: return click;
            }
        }
    }
}
