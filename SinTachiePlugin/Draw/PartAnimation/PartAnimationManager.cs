using SinTachiePlugin.Enums;
using SinTachiePlugin.Informations;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg;
using SinTachiePlugin.Properties;
using System.Collections.Immutable;
using System.IO;

namespace SinTachiePlugin.Draw.PartAnimation
{
    internal static class PartAnimationManager
    {
        /// <summary>
        /// 描画順序リスト上の全パーツの全ｱﾆﾒｰｼｮﾝﾚｲﾔｰの出力を導出する。
        /// <br/>
        /// 別パーツのｱﾆﾒｰｼｮﾝﾚｲﾔｰと連動するｱﾆﾒｰｼｮﾝﾚｲﾔｰもあるのでその処理も行う。
        /// </summary>
        /// <param name="pns">描画順序リスト全体</param>
        /// <exception cref="Exception"></exception>
        public static void Generate(IEnumerable<PartNode> pns)
        {
            // 描画順序リスト全体
            PartNode[] overall = [.. pns];

            foreach (PartNode pn_0 in overall)
            {
                if (pn_0.Params.SourceGroup.ThisLayerType == LayerType.Image && File.Exists(pn_0.Params.SourceGroup.FilePath))
                {
                    ImmutableList<PartAnimationArg> paa_l0 = pn_0.Params.PartAnimationValueGroup.PartAnimationArgs;

                    // 次元別のPartAnimationArg
                    List<PartAnimationArg?> paa_l1 = [];

                    // 次元別にPartAnimationArgを整理
                    foreach (PartAnimationArg paa_0 in paa_l0)
                    {
                        if (paa_0.Index < 0)
                            continue;

                        // 値が指定されず飛ばされたｱﾆﾒｰｼｮﾝﾚｲﾔｰ次元軸の情報を埋める。
                        while (paa_l1.Count <= paa_0.Index)
                            paa_l1.Add(null);

                        paa_l1[paa_0.Index] = paa_0;
                    }

                    // 次元別のｱﾆﾒｰｼｮﾝ処理結果
                    List<PartAnimationResultA> parA_l0 = [];

                    // リンクの親子系列（先頭にリンク元を挿入）
                    List<PartAnimationArg> paa_l2 = [];

                    // 次元ごとにPartAnimationArgを処理
                    foreach (PartAnimationArg? paa_0 in paa_l1)
                    {
                        // 値が指定されず飛ばされたｱﾆﾒｰｼｮﾝﾚｲﾔｰ次元の値を1.0とする。
                        if (paa_0 is null)
                        {
                            parA_l0.Add(PartAnimationResultA.FromVolume(1.0));
                            continue;
                        }

                        paa_l2.Clear();
                        paa_l2.Add(paa_0);
                        PartAnimationArg paa_1 = paa_0;

                        // LinkOpeModeの処理（他のパーツのｱﾆﾒｰｼｮﾝﾚｲﾔｰとの連動を処理）
                        while (true)
                        {
                            // 演算不可能な状態。そもそもこの状態になることは理論上無い。
                            if (paa_1.LinkOpeMode == PartAnimationLinkOpeMode.DontOverride)
                            {
                                SinTachieDialog.ShowError(new(TextResource.PartNode_Error_InvalidAnimationLinkMode));
                                throw new Exception(TextResource.PartNode_Error_InvalidAnimationLinkMode);
                            }

                            // 連動しない。（独立）
                            if (paa_1.LinkOpeMode == PartAnimationLinkOpeMode.DontLink)
                                break;

                            // 連動の参照先パーツが指定されていない、又は該当する参照先が存在しない。
                            if (string.IsNullOrEmpty(paa_1.TargetPartTag)
                                || overall.FirstOrDefault(y => y.Tag == paa_1.TargetPartTag) is not PartNode pn_1)
                                break;

                            // 連動の参照先ｱﾆﾒｰｼｮﾝﾚｲﾔｰが指定されていない、又は該当する参照先が存在しない。
                            if (string.IsNullOrEmpty(paa_1.TargetAnimationTag)
                                || pn_1.Params.PartAnimationValueGroup.PartAnimationArgs
                                    .FirstOrDefault(y => y.AnimationTag == paa_1.TargetAnimationTag) is not PartAnimationArg paa_2)
                                break;

                            // ループを発見した場合（リンク先のPartAnimationArgがループしている場合）
                            if (paa_l2.Contains(paa_2))
                            {
                                paa_l2.Clear();
                                paa_l2.Add(paa_0);
                                break;
                            }

                            paa_l2.Add(paa_2);
                            paa_1 = paa_2;
                        }

                        paa_l2.Reverse();
                        paa_1 = paa_l2.First();
                        PartAnimationResultA parA_0 = new(paa_1.IsVolume, paa_1.Text, paa_1.Volume);
                        paa_l2.RemoveAt(0); // 先頭はたった今処理したので除外。

                        foreach (PartAnimationArg paa_2 in paa_l2)
                        {
                            if (paa_2.IsVolume)
                            {
                                switch (paa_2.LinkOpeMode)
                                {
                                    case PartAnimationLinkOpeMode.Add:
                                        parA_0 = new(true, parA_0.Text, parA_0.Volume + paa_2.Volume);
                                        break;

                                    case PartAnimationLinkOpeMode.Multiply:
                                        parA_0 = new(true, parA_0.Text, parA_0.Volume * paa_2.Volume);
                                        break;
                                }
                            }
                            else
                            {
                                parA_0 = new(false, paa_2.Text, parA_0.Volume);
                            }
                        }

                        parA_l0.Add(parA_0);
                        continue;
                    }

                    List<PartAnimationNormalizationMode> panm_l0 = [.. paa_l1.Select(x =>
                    {
                        if (x is null)
                            return PartAnimationNormalizationMode.Limit;
                        else
                            return x.NormalizationMode;
                    })];

                    pn_0.UpdateIfnm(parA_l0, panm_l0);
                }
                else
                {
                    pn_0.ClearIfnm();
                }
            }
        }
    }
}
