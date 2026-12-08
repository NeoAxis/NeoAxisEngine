using System;
using Dream.DotRecast.Core.Numerics;

namespace Dream.DotRecast.Detour
{
    public class DtNoOpDtPolygonByCircleConstraint : IDtPolygonByCircleConstraint
    {
        public static readonly DtNoOpDtPolygonByCircleConstraint Shared = new DtNoOpDtPolygonByCircleConstraint();

        private DtNoOpDtPolygonByCircleConstraint()
        {
        }

        public bool Apply(Span<float> polyVerts, RcVec3f circleCenter, float radius, Span<float> constrainedVerts, out int constrainedVertCount)
        {
            polyVerts.CopyTo(constrainedVerts);
            constrainedVertCount = polyVerts.Length;
            return true;
        }
    }
}