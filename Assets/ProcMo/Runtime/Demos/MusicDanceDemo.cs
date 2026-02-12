using UnityEngine;

namespace ProcMo.Runtime.Demos
{
    [RequireComponent(typeof(ProcMo.Runtime.Audio.AudioDanceController))]
    public class MusicDanceDemo : MonoBehaviour
    {
        public AudioClip clip;
        private AudioSource src;
        private ProcMo.Runtime.Audio.AudioDanceController danceController;

        void Awake()
        {
            src = gameObject.AddComponent<AudioSource>();
            danceController = GetComponent<ProcMo.Runtime.Audio.AudioDanceController>();
            if (danceController != null) danceController.source = src;
        }

        void Start()
        {
            if (clip != null)
            {
                src.clip = clip;
                src.loop = true;
                src.Play();
            }

            // set mode to Dance if present on locomotion
            var loco = GetComponent<ProcMo.Runtime.Locomotion.LocomotionController>();
            loco?.SetMode(ProcMo.Runtime.BehaviorMode.Dance);
        }
    }
}
