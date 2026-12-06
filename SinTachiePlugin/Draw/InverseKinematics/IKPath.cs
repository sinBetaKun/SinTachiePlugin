namespace SinTachiePlugin.Draw.InverseKinematics
{
    internal record IKPath(PartNode Root, PartNode[] BTW_RJ, PartNode Joint, PartNode[] BTW_JP, PartNode PreEndEffect, PartNode? EndEffect)
    {
        public PartNode[] GetUnsettleds() => [Root, .. BTW_RJ, Joint, .. BTW_JP, PreEndEffect];

        public PartNode[] GetJ2P() => [Joint, .. BTW_JP, PreEndEffect];
    }
}
