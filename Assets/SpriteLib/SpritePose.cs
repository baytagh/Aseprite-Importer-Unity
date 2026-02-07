using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 姿势
    /// </summary>
    public class SpritePose {
        public string title; // pose的title
        internal META varcon; // 变量item
        public string comment; // pose的comment字串
        public int width;
        public int height;
        public SpriteCharacter schara; // 父级character
        public SpriteSequence[] Aseq; // 子sequence
        public bool auto_flipx = true;
        public bool auto_flipy = false;
        public string end_jump_title; // pose的结束跳转title
        public int end_jump_loop_count; // pose在循环多少次后跳转到end_jump_title的pose
        private int _flip_copy_bit; // flip复制的bit
        private int _aim_fill_bit; // flip方向填充的bit，填充时不进行方向相关复制

        public const int AIM_L = 0;
        public const int AIM_T = 1;
        public const int AIM_R = 2;
        public const int AIM_B = 3;
        public const int AIM_LT = 4;
        public const int AIM_RT = 5;
        public const int AIM_LB = 6;
        public const int AIM_RB = 7;
        public const int AIM_MAX = 8;

        public static Regex regAim = new Regex(@"^([LTRB]{0-2})_");

        /// <summary>
        /// 比较器
        /// </summary>
        public static Comparison<SpritePose> Compare = (pa, pb) =>
            pa.schara == pb.schara
                ? pa.schara.GetIndex(pa) - pb.schara.GetIndex(pb)
                : SpriteCharacter.Compare(pa.schara, pb.schara);

        #region ctor

        public SpritePose(SpriteCharacter schara, string title) : this(schara) {
            this.title = title;
        }

        public SpritePose(SpriteCharacter schara) {
            this.schara = schara;
            Aseq = new SpriteSequence[AIM_MAX];
            auto_flipx = this.schara.auto_flipx;
            auto_flipy = this.schara.auto_flipy;
        }

        #endregion

        #region pose加载方法

        /// <summary>
        /// 转换comment
        /// </summary>
        private void ParseComment() {
            auto_flipx = varcon.Get("flip_x", auto_flipx ? 1 : 0) != 0;
            auto_flipy = varcon.Get("flip_y", auto_flipy ? 1 : 0) != 0;
            end_jump_title = varcon.Get("end_jump_title", null);
            end_jump_loop_count = varcon.Get("end_jump_loop_count", 0);
            string detail_comment_path = varcon.Get("comment") + ".comment";
            if (detail_comment_path != "") {
                comment = Helper.ReadText(detail_comment_path); // 从streaming text内读取对应的文本
            }
            varcon = null;
        }

        /// <summary>
        /// 从file读取sequence
        /// </summary>
        /// <param name="pose_data"></param>
        /// <returns></returns>
        internal bool LoadSequenceA(AseJsonCharacter._PoseData pose_data) {
            AseJsonCharacter._AimData[] AsequenceTag = pose_data.Aaim; // sequence的标签
            // parse metadata
            varcon = pose_data.meta;
            ParseComment();

            width = pose_data.width;
            height = pose_data.height;
            
            if (AsequenceTag.Length > 0) {
                // 遍历tag即sequence
                int len = AsequenceTag.Length;
                for (int i = 0; i < len; i++) {
                    AseJsonCharacter._AimData sequence_tag = AsequenceTag[i];
                    int aim = sequence_tag.aim; // 获取aim
                    if (aim < 0) { // 不进行加载这个aim
                        continue;
                    }

                    SpriteSequence sequence = new SpriteSequence(this, aim);

                    Aseq[aim] = sequence;
                    // sequence读取file
                    sequence.LoadFrameA(pose_data, sequence_tag);
                }
            }

            // 填充剩余的empty pose
            FillEmptyPose();

            return true;
        }

        #endregion

        /// <summary>
        /// 填充方向
        /// </summary>
        /// <returns></returns>
        public void FillEmptyPose() {
            int hasSq_dir = -1;
            for (int aim_i = 0; aim_i < AIM_MAX; aim_i++) {
                if (Aseq[aim_i] != null) {
                    hasSq_dir = aim_i;
                    break;
                }
            }

            if (hasSq_dir < 0) {
                return;
            }

            // x方向flip
            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null && auto_flipx && (_aim_fill_bit & 1 << i) == 0) {
                    switch (i) {
                        case AIM_L:
                            FlipCheck(i, AIM_R);
                            continue;
                        case AIM_R:
                            FlipCheck(i, AIM_L);
                            continue;
                        case AIM_LT:
                            FlipCheck(i, AIM_RT);
                            continue;
                        case AIM_RT:
                            FlipCheck(i, AIM_LT);
                            continue;
                        case AIM_LB:
                            FlipCheck(i, AIM_RB);
                            continue;
                        case AIM_RB:
                            FlipCheck(i, AIM_LB);
                            continue;
                        default:
                            continue;
                    }
                }
            }

            // y方向flip
            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null && auto_flipy && (_aim_fill_bit & 1 << i) == 0) {
                    switch (i) {
                        case AIM_T:
                            FlipCheck(i, AIM_B);
                            continue;
                        case AIM_B:
                            FlipCheck(i, AIM_T);
                            continue;
                        case AIM_LT:
                            FlipCheck(i, AIM_LB);
                            continue;
                        case AIM_LB:
                            FlipCheck(i, AIM_LT);
                            continue;
                        case AIM_RT:
                            FlipCheck(i, AIM_RB);
                            continue;
                        case AIM_RB:
                            FlipCheck(i, AIM_RT);
                            continue;
                        default:
                            continue;
                    }
                }
            }

            // x方向flip
            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null && auto_flipx && (_aim_fill_bit & 1 << i) == 0) {
                    switch (i) {
                        case AIM_L: // 左方向为主方向，左下，左上；对向：右，右下，右上
                            FlipCheck(i, AIM_LB, AIM_LT, AIM_R, AIM_RB, AIM_RT);
                            continue;
                        case AIM_R: // 右方向为主方向，右上，右下；对向：左，左上，左下
                            FlipCheck(i, AIM_RT, AIM_RB, AIM_L, AIM_LT, AIM_LB);
                            continue;
                        case AIM_LT: // 左上方向为主方向，左，上；对向：右上
                            FlipCheck(i, AIM_L, AIM_T, AIM_RT, AIM_R, AIM_RB);
                            continue;
                        case AIM_RT:
                            FlipCheck(i, AIM_T, AIM_R, AIM_LT, AIM_L, AIM_LB);
                            continue;
                        case AIM_LB:
                            FlipCheck(i, AIM_B, AIM_L, AIM_RB, AIM_R, AIM_RT);
                            continue;
                        case AIM_RB:
                            FlipCheck(i, AIM_R, AIM_B, AIM_LB, AIM_L, AIM_LT);
                            continue;
                        default:
                            continue;
                    }
                }

                // backup
                // if (Asequence[i] == null && autoFlipX && (_aim_fill_bit & 1 << i) == 0) {
                //     switch (i) {
                //         case AIM_L: // 左方向为主方向，左下，左上；对向：右，右下，右上
                //             FlipCheck(i, AIM_LB, AIM_LT, AIM_R, AIM_RB, AIM_RT);
                //             continue;
                //         case AIM_R: // 右方向为主方向，右上，右下；对向：左，左上，左下
                //             FlipCheck(i, AIM_RT, AIM_RB, AIM_L, AIM_LT, AIM_LB);
                //             continue;
                //         case AIM_LT: // 左上方向为主方向，左，上；对向：右上
                //             FlipCheck(i, AIM_L, AIM_T, AIM_RT, AIM_R, AIM_RB);
                //             continue;
                //         case AIM_RT:
                //             FlipCheck(i, AIM_T, AIM_R, AIM_LT, AIM_L, AIM_LB);
                //             continue;
                //         case AIM_LB:
                //             FlipCheck(i, AIM_B, AIM_L, AIM_RB, AIM_R, AIM_RT);
                //             continue;
                //         case AIM_RB:
                //             FlipCheck(i, AIM_R, AIM_B, AIM_LB, AIM_L, AIM_LT);
                //             continue;
                //         default:
                //             continue;
                //     }
                // }
            }

            // y方向flip
            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null && auto_flipy && (_aim_fill_bit & 1 << i) == 0) {
                    switch (i) {
                        case AIM_T:
                            FlipCheck(i, AIM_LT, AIM_RT, AIM_B, AIM_LB, AIM_RB);
                            continue;
                        case AIM_B:
                            FlipCheck(i, AIM_RB, AIM_LB, AIM_T, AIM_RT, AIM_LT);
                            continue;
                        case AIM_LT:
                            FlipCheck(i, AIM_L, AIM_T, AIM_LB, AIM_B, AIM_RB);
                            continue;
                        case AIM_RT:
                            FlipCheck(i, AIM_T, AIM_R, AIM_RB, AIM_B, AIM_LB);
                            continue;
                        case AIM_LB:
                            FlipCheck(i, AIM_B, AIM_L, AIM_LT, AIM_T, AIM_RT);
                            continue;
                        case AIM_RB:
                            FlipCheck(i, AIM_R, AIM_B, AIM_RT, AIM_T, AIM_LT);
                            continue;
                        default:
                            continue;
                    }
                }
            }

            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null) {
                }
            }

            // 填充剩余的方向
            for (int i = 0; i < AIM_MAX; i++) {
                if (Aseq[i] == null) {
                    Aseq[i] = Aseq[hasSq_dir];
                    _aim_fill_bit |= 1 << i;
                }
            }
        }

        /// <summary>
        /// 检查是否要flip并进行flip
        /// </summary>
        /// <param name="aim_i"></param>
        /// <param name="aim_src"></param>
        private void FlipCheck(int aim_i, int aim_src) {
            if (Aseq[aim_src] == null) {
                return;
            }

            CopyFlip(aim_i, Aseq[aim_src], auto_flipx, auto_flipy);
        }

        /// <summary>
        /// 进行方向的check以及方向填充复制
        /// </summary>
        /// <param name="aim_i"></param>
        /// <param name="aim_l">左一</param>
        /// <param name="aim_r">左二</param>
        /// <param name="ops_1">对向1</param>
        /// <param name="ops_2">对向2</param>
        /// <param name="ops_3">对象3</param>
        /// <returns></returns>
        private bool FlipCheck(int aim_i, int aim_l, int aim_r, int ops_1, int ops_2, int ops_3) {
            if (Aseq[aim_l] != null) {
                // 大致相同方向的进行fill填充
                Aseq[aim_i] = Aseq[aim_l];
                _aim_fill_bit |= 1 << aim_i;
            }
            else if (Aseq[aim_r] != null) {
                Aseq[aim_i] = Aseq[aim_r];
                _aim_fill_bit |= 1 << aim_i;
            }
            else if (Aseq[ops_1] != null) {
                CopyFlip(aim_i, ops_1); // 对向的进行sequence复制
            }
            else if (Aseq[ops_2] != null) {
                CopyFlip(aim_i, ops_2);
            }
            else if (Aseq[ops_3] != null) {
                CopyFlip(aim_i, ops_3);
            }

            return true;
        }

        /// <summary>
        /// 复制flip
        /// </summary>
        /// <param name="aim_i"></param>
        /// <param name="src_i"></param>
        /// <param name="flip_x"></param>
        /// <param name="flip_y"></param>
        private void CopyFlip(int aim_i, int src_i, bool flip_x = true, bool flip_y = false) {
            SpriteSequence src = Aseq[src_i];
            CopyFlip(aim_i, src, flip_x, flip_y);
        }

        /// <summary>
        /// 复制flip
        /// </summary>
        /// <param name="aim_i"></param>
        /// <param name="src"></param>
        /// <param name="flip_x"></param>
        /// <param name="flip_y"></param>
        /// <returns></returns>
        private SpriteSequence CopyFlip(int aim_i, SpriteSequence src, bool flip_x = true, bool flip_y = false) {
            _flip_copy_bit |= 1 << aim_i; // copy的bit
            return Aseq[aim_i] = src.CopyFlip(aim_i, flip_x, flip_y);
        }

        /// <summary>
        /// 获取sequence
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public SpriteSequence GetSequence(int i) => Aseq[i];

        /// <summary>
        /// 获取sequence
        /// </summary>
        /// <param name="aim"></param>
        /// <returns></returns>
        public SpriteSequence GetSequence(AIM aim) => Aseq[(int)aim];

        /// <summary>
        /// 获取sequence所在的方向
        /// </summary>
        /// <param name="sequence"></param>
        /// <returns></returns>
        public int GetAim(SpriteSequence sequence) {
            for (int aim_i = 0; aim_i < AIM_MAX; aim_i++) {
                if (Aseq[aim_i] == sequence) {
                    return aim_i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 获取方向string
        /// </summary>
        /// <param name="aim"></param>
        /// <returns></returns>
        public string GetAim(int aim) {
            switch (aim) {
                case AIM_L:
                    return "L";
                case AIM_T:
                    return "T";
                case AIM_R:
                    return "R";
                case AIM_B:
                    return "B";
                case AIM_LT:
                    return "LT";
                case AIM_RT:
                    return "RT";
                case AIM_LB:
                    return "LB";
                case AIM_RB:
                    return "RB";
                default:
                    return "";
            }
        }

        /// <summary>
        /// 获取方向
        /// </summary>
        /// <param name="aim"></param>
        /// <returns></returns>
        public int GetAim(string aim) {
            switch (aim.ToUpper()) {
                case "L":
                case "0":
                    return AIM_L;
                case "T":
                case "1":
                    return AIM_T;
                case "R":
                case "2":
                    return AIM_R;
                case "B":
                case "3":
                    return AIM_B;
                case "LT":
                case "TL":
                case "4":
                    return AIM_LT;
                case "RT":
                case "TR":
                case "5":
                    return AIM_RT;
                case "LB":
                case "BL":
                case "6":
                    return AIM_LB;
                case "RB":
                case "BR":
                case "7":
                    return AIM_RB;
                default:
                    return -1;
            }
        }

        /// <summary>
        /// 判断是否是合法的aim
        /// </summary>
        /// <param name="aim"></param>
        /// <returns></returns>
        public bool IsValidAim(int aim) => Aseq[aim] != null && (_aim_fill_bit & (1 << aim)) == 0;

        /// <summary>
        /// pose的某个方向是否是flip了
        /// </summary>
        /// <param name="aim"></param>
        /// <returns></returns>
        public bool IsFlipped(int aim) => (_flip_copy_bit & (1 << aim)) != 0;

        public override string ToString() => "[" + schara.title + "]." + title;

        /// <summary>
        /// 获取pose的正交投影矩阵
        /// </summary>
        /// <param name="znear"></param>
        /// <param name="zfar"></param>
        /// <returns></returns>
        public Matrix4x4 GetMatrixForProjection(float znear = -10f, float zfar = 1000f) {
            float ppur = 1f / schara.ppu;
            return Matrix4x4.Ortho(-width * 0.5f * ppur, width * 0.5f * ppur, -height * 0.5f * ppur,
                height * 0.5f * ppur, znear, zfar);
        }
    }
}