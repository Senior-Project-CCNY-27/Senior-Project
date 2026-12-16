using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    [SerializeField] private ParticleSystem _effectParticles;

    public Lever _lever;


    // Call this method whenever you want the effect to start
    private void Update()
    {
        if (_lever != null && _lever.CanInteract())
        {
            if (!_effectParticles.isPlaying)
            {
                _effectParticles.Play();
            }
        }
        else
        {
            if (_effectParticles.isPlaying)
            {
                _effectParticles.Stop();
            }
        }
    }

}
