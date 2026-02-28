using Zenject;

namespace Lines
{
    public class BallFactory
    {
        private readonly BallPool _ballPool;

        public BallFactory(BallPool pool)
        {
            _ballPool = pool;
        }

        public BallView GetBallFromPool()
        {
            return _ballPool.Spawn();
        }

        public void RemoveBallToPool(BallView view)
        {
            _ballPool.Despawn(view);
        }
    }
}
