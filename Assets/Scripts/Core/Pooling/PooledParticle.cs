using Project.Core.Services;
using UnityEngine;

namespace Project.Core.Pooling
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class PooledParticle : MonoBehaviour, IPoolable
    {
        private ParticleSystem _particleSystem;

        private void Awake() => _particleSystem = GetComponent<ParticleSystem>();

        public void OnSpawn() => _particleSystem.Play(true);

        public void OnDespawn() => _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        private void OnParticleSystemStopped() => AppServices.Get<PoolService>().Despawn(this);
    }
}
