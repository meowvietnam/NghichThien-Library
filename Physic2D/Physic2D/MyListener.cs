using System;
using Box2D.NetStandard.Collision;
using Box2D.NetStandard.Dynamics.Contacts;
using Box2D.NetStandard.Dynamics.World;
using Box2D.NetStandard.Dynamics.World.Callbacks;

namespace Physic2D
{
    public class MyListener : ContactListener
    {
        public override void BeginContact(in Contact contact)
        {
            Console.WriteLine("BeginContact");
        }

        public override void EndContact(in Contact contact)
        {
            Console.WriteLine("EndContact");
        }

        public override void PreSolve(in Contact contact, in Manifold oldManifold)
        {
            // Console.WriteLine("PreSolve");
        }

        public override void PostSolve(in Contact contact, in ContactImpulse impulse)
        {
            // Console.WriteLine("PostSolve");
        }
    }

}