using SinTachiePlugin.Draw;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Argument.Abrir;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Argument.Cerrar;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Argument.Theta;
using SinTachiePlugin.Properties;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Parameter
{
    internal class SinParameter : PartAnimationOpeArgBase, IAbrirParameter, ICerrarParameter, IThetaParameter
    {
        [Display(Name = nameof(TextResource.PartAnimationOpeArg_Intercept), ResourceType = typeof(TextResource))]
        [AnimationSlider("F1", "%", -100, 100)]
        public Animation Abrir { get; } = new Animation(100, -10000, 10000);

        [Display(Name = nameof(TextResource.PartAnimationOpeArg_Amplitude), ResourceType = typeof(TextResource))]
        [AnimationSlider("F1", "%", -100, 100)]
        public Animation Cerrar { get; } = new Animation(0, -10000, 10000);

        [Display(Name = nameof(TextResource.PartAnimationOpeArg_Theta), ResourceType = typeof(TextResource))]
        [AnimationSlider("F1", "°", -360, 360)]
        public Animation Theta { get; } = new Animation(0, -36000, 36000, 360);

        /// <summary>
        /// 制御モードが周期的往復/ループのとき、差分を指定する値を返す。
        /// </summary>
        /// <param name="fl">アイテムのフレームと長さ</param>
        /// <param name="fps">fps</param>
        /// <returns>出力</returns>
        public override PartAnimationResultA GetResult(TachieSourceDescription desc)
        {
            FrameAndLength fl = new(desc);
            int fps = desc.FPS;
            double inc = fl.GetValue(Abrir, fps) / 100;
            double amp = fl.GetValue(Cerrar, fps) / 100;
            double theta = fl.GetValue(Theta, fps);

            return PartAnimationResultA.FromVolume(inc + amp * Math.Sin(theta * Math.PI / 180));
        }

        public SinParameter()
        {
        }

        public SinParameter(SharedDataStore? store) : base(store)
        {
        }

        public override void CopyFrom(PartAnimationOpeArgBase? origin)
        {
            if (origin is IAbrirParameter abrirParam)
                Abrir.CopyFrom(abrirParam.Abrir);
            if (origin is ICerrarParameter cerrarParam)
                Cerrar.CopyFrom(cerrarParam.Cerrar);
            if (origin is IThetaParameter thetaParam)
                Theta.CopyFrom(thetaParam.Theta);
        }

        public override PartAnimationOpeArgBase GetClone()
        {
            SinParameter clone = new();
            clone.CopyFrom(this);
            return clone;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [Abrir, Cerrar, Theta];

        protected override void SaveSharedData(SharedDataStore store)
        {
            store.Save(new AbrirSharedData(this));
            store.Save(new CerrarSharedData(this));
            store.Save(new ThetaSharedData(this));
        }

        protected override void LoadSharedData(SharedDataStore store)
        {
            if (store.Load<AbrirSharedData>() is AbrirSharedData abrirParameter)
                abrirParameter.CopyTo(this);
            if (store.Load<CerrarSharedData>() is CerrarSharedData cerrarParameter)
                cerrarParameter.CopyTo(this);
            if (store.Load<ThetaSharedData>() is ThetaSharedData thetaParameter)
                thetaParameter.CopyTo(this);
        }
    }
}