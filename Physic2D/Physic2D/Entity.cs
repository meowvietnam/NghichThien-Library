using Box2D.NetStandard.Dynamics.Bodies;
using Box2D.NetStandard.Dynamics.Fixtures;

namespace Physic2D
{
    public abstract class Entity
    {
        public Body Body { get; internal set; }
        public abstract BodyDef CreateBodyDef();
        public abstract FixtureDef[] CreateFixtureDef();
    }
}