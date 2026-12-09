using SinTachiePlugin.Enums;
using SinTachiePlugin.LayerValueListController;
using SinTachiePlugin.PartAnimation.PartAnimarionLinkArgment;
using SinTachiePlugin.PartAnimation.PartAnimarionLinkArgment.Parameter;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Parameter;
using SinTachiePlugin.Properties;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.PartAnimation
{
    internal class PartAnimationValueExtra : Animatable, IFileItem
    {
        [Display(GroupName= nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationOpeArg_AnimationTag), ResourceType = typeof(TextResource))]
        [TextEditor]
        public string AnimationTag { get; set => Set(ref field, value); } = string.Empty;

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationOpeArg_Index), ResourceType = typeof(TextResource))]
        [TextBoxSlider("F0", "", 0, 3)]
        [DefaultValue(0d)]
        [Range(0, 16)]
        public int Index { get; set => Set(ref field, value); } = 0;

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationOpeMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartAnimationOpeMode AnmOpeMode { get; set => Set(ref field, value); } = PartAnimationOpeMode.Simple;

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationNormalizationMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartAnimationNormalizationMode NormalizationMode { get; set => Set(ref field, value); } = PartAnimationNormalizationMode.Limit;

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), AutoGenerateField = true, ResourceType = typeof(TextResource))]
        public PartAnimationOpeArgBase AnmOpeArgments { get; set => Set(ref field, value); } = new SimpleParameter();

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationLink_LinkOpeMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartAnimationLinkOpeMode LinkOpeMode { get; set => Set(ref field, value); } = PartAnimationLinkOpeMode.DontLink;

        [Display(GroupName = nameof(TextResource.PartAnimationOpeArg_GroupName), Name = nameof(TextResource.PartAnimationOpeArg_Comment), ResourceType = typeof(TextResource))]
        [TextEditor(PropertyEditorSize = PropertyEditorSize.FullWidth)]
        public string Comment { get; set => Set(ref field, value); } = string.Empty;

        [Display(GroupName = nameof(TextResource.PartAnimationLink_GroupName), AutoGenerateField = true, ResourceType = typeof(TextResource))]
        public PartAnimationLinkArgBase LinkArgments { get; set => Set(ref field, value); } = new DontLinkParameter();

        public PartAnimationValueExtra()
        {
        }

        public PartAnimationValueExtra(PartAnimationValue origin)
        {
            AnmOpeMode = origin.AnmOpeMode;
            NormalizationMode = origin.NormalizationMode;
            AnmOpeArgments = origin.AnmOpeArgments.GetClone();
        }

        public PartAnimationValueExtra(PartAnimationValueExtra origin)
        {
            AnmOpeMode = origin.AnmOpeMode;
            NormalizationMode = origin.NormalizationMode;
            AnmOpeArgments = origin.AnmOpeArgments.GetClone();
            AnimationTag = origin.AnimationTag;
            Index = origin.Index;
            LinkOpeMode = origin.LinkOpeMode;
            LinkArgments = origin.LinkArgments.GetClone();
            Comment = origin.Comment;
        }

        public override void BeginEdit()
        {
            base.BeginEdit();
        }

        public override ValueTask EndEditAsync()
        {
            AnmOpeArgments = AnmOpeMode.Convert(AnmOpeArgments);
            LinkArgments = LinkOpeMode.Convert(LinkArgments);

            return base.EndEditAsync();
        }

        [Obsolete]
        public PartAnimationValueExtra(LayerValue layerValue)
        {
            PartAnimationValue pav_0 = new(layerValue);
            AnmOpeMode = pav_0.AnmOpeMode;
            NormalizationMode = pav_0.NormalizationMode;
            AnmOpeArgments = pav_0.AnmOpeArgments.GetClone();
            Comment = layerValue.Comment;
        }

        public IEnumerable<string> GetFiles()
        {
            if (AnmOpeArgments is IFileItem fi)
                foreach (string st in fi.GetFiles())
                    yield return st;
        }

        public void ReplaceFile(string from, string to)
        {
            if (AnmOpeArgments is IFileItem fi)
                fi.ReplaceFile(from, to);
        }

        public IEnumerable<TimelineResource> GetResources()
        {
            if (AnmOpeArgments is IFileItem fi)
                foreach (TimelineResource tr in fi.GetResources())
                    yield return tr;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [AnmOpeArgments, LinkArgments];
    }
}
