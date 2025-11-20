using Zenject;

namespace Lines
{
    public class BallFactory
    {
        private readonly MonoMemoryPool<BallView> _ballPool;

        public BallFactory(MonoMemoryPool<BallView> pool)
        {
            _ballPool = pool;
        }

        public BallView GetBallFromPool()
        {
            BallView newBall = _ballPool.Spawn();
            return newBall;
        }

        public void RemoveBallToPool(BallView view)
        {
            _ballPool.Despawn(view);
        }
    }
}
