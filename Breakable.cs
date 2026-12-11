using DV.CabControls;
using UnityEngine;

namespace RailRider
{
    /// <summary>Glass bottle: shatters from an eligible shot or a hard collision.</summary>
    public class Breakable : MonoBehaviour
    {
        public float breakSpeed = 4.5f;
        float born; bool broken;
        Rigidbody bbKnockBody;

        void Start() { born = Time.time; }

        internal void ProtectDuringBBKnock(Rigidbody body) => bbKnockBody = body;

        void FixedUpdate()
        {
            if (!bbKnockBody) return;
            var item = GetComponent<ItemBase>();
            if (bbKnockBody.IsSleeping() || (item != null && item.IsGrabbed())) bbKnockBody = null;
        }

        void OnCollisionEnter(Collision c)
        {
            if (broken || bbKnockBody || Time.time - born < 3f) return;
            if (c.relativeVelocity.magnitude < breakSpeed) return;
            var item = GetComponent<ItemBase>();
            if (item != null && item.IsGrabbed()) return;
            Break(c.contactCount > 0 ? c.GetContact(0).point : transform.position, c.relativeVelocity.normalized);
        }

        public void Break(Vector3 point, Vector3 dir)
        {
            if (broken) return;
            broken = true;
            Fx.Glass(point, dir);
            Destroy(gameObject);
            Main.Verbose("bottle shattered");
        }
    }
}
