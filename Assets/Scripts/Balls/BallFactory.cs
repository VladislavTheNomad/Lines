using Zenject;

namespace Lines
{
    public class BallFactory
    {
        private MonoMemoryPool<BallView> ballPool;

        public BallFactory(MonoMemoryPool<BallView> pool)
        {
            ballPool = pool;
        }

        public BallView GetBallFromPool()
        {
            BallView newBall = ballPool.Spawn();
            return newBall;
        }

        public void RemoveBallToPool(BallView view)
        {
            ballPool.Despawn(view);
        }
    }
}
