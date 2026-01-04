using System;
using System.Collections.Concurrent;
using System.Numerics;
using BWorld = Box2D.NetStandard.Dynamics.World.World;
namespace Physic2D
{
    public class World
    {
        private BWorld world;
        public Vector2 Gravity => world.Gravity;
        private readonly ConcurrentQueue<Action> commands = new ConcurrentQueue<Action>();
        public float TimeStep { get; set; } = 1f / 60;
        public World(Vector2 gravity)
        {
            world = new BWorld(gravity);
            world.SetContactListener(new MyListener());
        }

        public void PostUpdate()
        {
            while (commands.TryDequeue(out Action command))
            {
                command?.Invoke();
            }
        }
        public void Update()
        {
            world.Step(TimeStep, 8, 3);
        }
        public void AddEntity(Entity entity)
        {
            commands.Enqueue(() =>
            {
                var bodyDef = entity.CreateBodyDef();
                var body = world.CreateBody(bodyDef);
                var fixtureDefs = entity.CreateFixtureDef();
                foreach (var fixtureDef in fixtureDefs)
                {
                    body.CreateFixture(fixtureDef);
                }
                body.SetAwake(true);
                entity.Body = body;
            });
        }
    }
}