using System;
using System.Text;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    public class SpriteSequence {
        public SpriteCharacter schara; // 父级character
        public SpritePose spose; // 父级pose
        internal META varitem;
        public int aim; // sequence朝向方向
        public int width;
        public int height;
        public int loop_to = -1; // 从末端返回的帧
        public byte flipped;
        public const byte FLIPX_BIT = 1;
        public const byte FLIPY_BIT = 2;

        public SpriteFrame[] Aframe; // 内部的frame表

        /// <summary>
        /// 比较器
        /// </summary>
        public static Comparison<SpriteSequence> Compare = (sqa, sqb) =>
            sqa.spose == sqb.spose ? sqa.aim - sqb.aim : SpritePose.Compare(sqa.spose, sqb.spose);

        #region 属性方法

        /// <summary>
        /// 索引器
        /// </summary>
        /// <param name="i"></param>
        public SpriteFrame this[int i] => GetFrame(i);

        #endregion
        
        #region ctor

        public SpriteSequence(SpritePose spose, int aim, SpriteFrame[] Aframe = null) {
            schara = spose.schara;
            this.spose = spose;
            this.aim = aim;
            this.Aframe = Aframe == null ? new SpriteFrame[0] : Aframe;
        }

        #endregion
        
        #region 加载方法

        // /// <summary>
        // /// sprite类型的sequence载入
        // /// </summary>
        // /// <param name="Asp"></param>
        // public void LoadSprite(Sprite[] Asp) {
        //     Array.Resize(ref Aframe, Asp.Length);
        //     for (int i = 0; i < Aframe.Length; i++) {
        //         if (width == 0 || height == 0) {
        //             Rect rc = Asp[0].rect; // warning 设置的是spriteEditor中设置的rect，并非实际像素的textureRect
        //             width = (int)rc.width;
        //             height = (int)rc.height;
        //         }
        //
        //         SpriteFrame frame = new SpriteFrame(this);
        //         frame.LoadSprite(Asp[i], i);
        //         Aframe[i] = frame;
        //     }
        // }

        /// <summary>
        /// 转换comment
        /// </summary>
        private void ParseComment() {
            loop_to = varitem.Get("loop_to", -1);
            varitem = null;
        }

        /// <summary>
        /// 读取序列的帧
        /// </summary>
        /// <param name="pose_data"></param>
        /// <param name="sequence_tag"></param>
        internal void LoadFrameA(AseJsonCharacter._PoseData pose_data, AseJsonCharacter._AimData sequence_tag) {
            // parse meta数据
            varitem = sequence_tag.meta;
            ParseComment();

            width = spose.width;
            height = spose.height;
            int frame_cnt = sequence_tag.FrameCount;
            Array.Resize(ref Aframe, frame_cnt);
            for (int i = 0; i < frame_cnt; i++) {
                SpriteFrame frame = new SpriteFrame(this);
                Aframe[i] = frame;
                frame.LoadLayerA(pose_data, sequence_tag, sequence_tag.Aframe[i]);
            }
        }

        #endregion

        /// <summary>
        /// 计数frame数量
        /// </summary>
        /// <returns></returns>
        public int CountFrames() => Aframe.Length;

        /// <summary>
        /// 复制一个flip
        /// </summary>
        /// <param name="aim"></param>
        /// <param name="flip_x"></param>
        /// <param name="flip_y"></param>
        /// <returns></returns>
        public SpriteSequence CopyFlip(int aim, bool flip_x = true, bool flip_y = false) {
            int frame_len = CountFrames();
            SpriteFrame[] Aframe = new SpriteFrame[frame_len];
            SpriteSequence sequence = new SpriteSequence(spose, aim, Aframe);
            sequence.width = width;
            sequence.height = height;
            sequence.loop_to = loop_to;
            sequence.flipped = (byte)((flip_x ? FLIPX_BIT : 0) | (flip_y ? FLIPY_BIT : 0));
            for (int i = 0; i < frame_len; i++) {
                Aframe[i] = this.Aframe[i].CopyFlip(sequence, flip_x, flip_y);
            }

            return sequence;
        }

        /// <summary>
        /// 获取指定frame的index
        /// </summary>
        /// <param name="frame"></param>
        /// <returns></returns>
        public int GetIndex(SpriteFrame frame) {
            int len = Aframe.Length;
            for (int i = 0; i < len; i++) {
                if (Aframe[i] == frame) {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 获取指定name的frame
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public SpriteFrame GetFrameByName(string title) {
            int len = Aframe.Length;
            for (int i = 0; i < len; i++) {
                if (Aframe[i].name == title) {
                    return Aframe[i];
                }
            }

            return null;
        }

        /// <summary>
        /// 获取frame
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public SpriteFrame GetFrame(int i) => Helper.BetweenCO(i, 0, Aframe.Length) ? Aframe[i] : null;

        /// <summary>
        /// 获取指定frame和layer的image
        /// </summary>
        /// <param name="frame_index"></param>
        /// <param name="layer_index"></param>
        /// <returns></returns>
        public SpriteImage GetImage(int frame_index, int layer_index = 0) =>
            Aframe[frame_index].GetLayer(layer_index).Image;

        /// <summary>
        /// 指定frame所在的index
        /// </summary>
        /// <param name="frame"></param>
        /// <returns></returns>
        public int IndexOf(SpriteFrame frame) {
            int len = Aframe.Length;
            for (int i = 0; i < len; i++) {
                if (Aframe[i] == frame) {
                    return i;
                }
            }

            return -1;
        }

        public override string ToString() => "." + spose.title + "@" + aim;
    }
}