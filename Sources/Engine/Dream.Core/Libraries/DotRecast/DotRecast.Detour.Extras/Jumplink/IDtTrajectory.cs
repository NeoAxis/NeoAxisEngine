using Dream.DotRecast.Core.Numerics;

namespace Dream.DotRecast.Detour.Extras.Jumplink
{
    public interface IDtTrajectory
    {
        RcVec3f Apply(RcVec3f start, RcVec3f end, float u);
    }
}