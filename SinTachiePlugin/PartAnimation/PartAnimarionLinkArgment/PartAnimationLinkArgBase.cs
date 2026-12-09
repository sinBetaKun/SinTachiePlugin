using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.PartAnimation.PartAnimarionLinkArgment
{
    internal abstract class PartAnimationLinkArgBase : SharedParameterBase
    {
        public PartAnimationLinkArgBase()
        {
        }

        public PartAnimationLinkArgBase(SharedDataStore? store = null) : base(store)
        {
        }

        public abstract void CopyFrom(PartAnimationLinkArgBase? origin);

        public abstract PartAnimationLinkArgBase GetClone();
    }
}
