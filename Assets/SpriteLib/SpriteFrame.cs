using System;
using System.Collections.Generic;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 单个sprite帧
    /// </summary>
    public class SpriteFrame {
        public string name = "";
        public float duration = 1; // 帧的持续时间毫秒
        public float end_ref60; // 帧在动画中的结束时间
        public SpriteSequence sseq; // 父级sequence
        public SpriteLayer[] Alayer; // 子layer
        internal META varitem;

        /// <summary>
        /// 网格绘制器
        /// </summary>
        public SpriteMeshDrawer meshDrawer;

        #region 属性方法

        /// <summary>
        /// 在sequence内的index
        /// </summary>
        public int Index => sseq == null ? 0 : sseq.IndexOf(this);

        /// <summary>
        /// 主纹理
        /// </summary>
        public Texture TextureUse => Alayer.Length > 0 ? Alayer[0].UseTexture : null;
        
        /// <summary>
        /// 所属的character
        /// </summary>
        public SpriteCharacter SCharacter => sseq.schara;

        /// <summary>
        /// 所属的pose
        /// </summary>
        public SpritePose SPose => sseq == null ? null : sseq.spose;

        /// <summary>
        /// 宽度px
        /// </summary>
        public float Width => sseq == null ? SpriteCharacter.DEFAULT_SIZE_WH : sseq.spose.width;
        
        /// <summary>
        /// 高度px
        /// </summary>
        public float Height => sseq == null ? SpriteCharacter.DEFAULT_SIZE_WH : sseq.spose.height;

        #endregion

        #region ctor

        public SpriteFrame(SpriteSequence sseq, SpriteLayer[] Alayer = null) {
            this.sseq = sseq;
            this.Alayer = Alayer == null ? new SpriteLayer[0] : Alayer;
        }

        #endregion
        
        #region 加载方法

        // /// <summary>
        // /// 加载sprite类型
        // /// </summary>
        // /// <param name="sp"></param>
        // public void LoadSprite(Sprite sp, int frame_i) {
        //     name = ssequence + "_" + frame_i;
        //     int pre_len = Alayer.Length;
        //     Array.Resize(ref Alayer, pre_len + 1);
        //     for (int i = pre_len; i < Alayer.Length; i++) {
        //         Alayer[i] = new SpriteLayer(this);
        //         Alayer[i].LoadSprite(sp);
        //     }
        // }
        
        /// <summary>
        /// 转换comment
        /// </summary>
        private void ParseComment() {
            name = varitem.Get("frame_name");

            varitem = null;
        }
        
        /// <summary>
        /// 读取aseprite文件
        /// </summary>
        /// <param name="pose_data"></param>
        /// <param name="sequence_tag"></param>
        /// <param name="frame_data"></param>
        internal void LoadLayerA(AseJsonCharacter._PoseData pose_data, AseJsonCharacter._AimData sequence_tag, AseJsonCharacter._FrameData frame_data) {
            // parse meta数据
            varitem = frame_data.meta;
            ParseComment();

            name = frame_data.framename;
            duration = frame_data.duration;
            List<AseJsonCharacter._LayerData> Alayer_data = frame_data.Alayer; // 从frame内获取所有的cell
            int len = Alayer_data.Count;
            Array.Resize(ref Alayer, len);
            for (int i = 0; i < len; i++) {
                SpriteLayer layer = new SpriteLayer(this);
                Alayer[i] = layer;
                layer.LoadImageA(pose_data, sequence_tag, frame_data, Alayer_data[i]);
            }
        }
        
        #endregion

        /// <summary>
        /// copy当前frame的信息生成一个新的frame
        /// </summary>
        /// <param name="src"></param>
        /// <param name="flip_x"></param>
        /// <param name="flip_y"></param>
        /// <returns></returns>
        public SpriteFrame CopyFlip(SpriteSequence src, bool flip_x = true, bool flip_y = false) {
            int len = CountLayers();
            SpriteLayer[] Alayer = new SpriteLayer[len];
            SpriteFrame frame = new SpriteFrame(src, Alayer);
            frame.name = name;
            frame.duration = duration;
            // 复制layer信息
            for (int i = 0; i < len; i++) {
                Alayer[i] = this.Alayer[i].CopyFlip(frame, flip_x, flip_y);
            }

            return frame;
        }

        /// <summary>
        /// 计数layer数
        /// </summary>
        /// <returns></returns>
        public int CountLayers() => Alayer.Length;

        /// <summary>
        /// 根据layer的index获取layer
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public SpriteLayer GetLayer(int index) => !Helper.BetweenCO(index, 0, Alayer.Length) ? null : Alayer[index];

        /// <summary>
        /// 根据layer的name获取layer
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public SpriteLayer GetLayerByName(string name) {
            int len = Alayer.Length;
            for (int i = 0; i < len; i++) {
                if (Alayer[i].name == name) {
                    return Alayer[i];
                }
            }

            return null;
        }

        /// <summary>
        /// 获取正在使用的texture
        /// </summary>
        /// <returns></returns>
        public Texture GetImageTexture() => TextureUse;

        /// <summary>
        /// 获取用来绘制的mesh
        /// </summary>
        /// <param name="recreate"></param>
        /// <param name="offset_pixel_x"></param>
        /// <param name="offset_pixel_y"></param>
        /// <returns></returns>
        public Mesh GetDrawMesh(bool recreate = false, float offset_pixel_x = 0f, float offset_pixel_y = 0f) {
            return GetMeshDrawer(recreate, offset_pixel_x, offset_pixel_y).GetMesh();
        }

        /// <summary>
        /// 获取spritemesh
        /// </summary>
        /// <param name="recreate"></param>
        /// <param name="offset_pixel_x"></param>
        /// <param name="offset_pixel_y"></param>
        /// <param name="using_triangle_cache">使用三角形的cache</param>
        /// <returns></returns>
        public SpriteMeshDrawer GetMeshDrawer(bool recreate = false, float offset_pixel_x = 0f,
            float offset_pixel_y = 0f, bool using_triangle_cache = false) {
            if (meshDrawer == null) {
                // 注释为先前版本，每个frame都会创建一个mesh，空间开销可能较大
                // meshDrawer = new SpriteMeshDrawer();
                meshDrawer = new SpriteMeshDrawer(true);
                recreate = true; // 重构网格
            }

            // 使用三角形cache时
            if (using_triangle_cache) {
                meshDrawer.PrepareForTriCache();
            }

            // 当需要重新创建网格时
            if (recreate) {
                meshDrawer.MakeMesh(this, offset_pixel_x, offset_pixel_y);
            }
            else {
                meshDrawer.Offset(offset_pixel_x, offset_pixel_y); // 进行网格位置偏移
            }

            return meshDrawer;
        }

        /// <summary>
        /// 释放绘制的网格
        /// </summary>
        public void ReleaseDrawnMesh() {
            meshDrawer.Destruct();
            meshDrawer = null;
        }

        /// <summary>
        /// 是否x方向flip
        /// </summary>
        /// <returns></returns>
        public bool IsXFlipped() => sseq != null && (sseq.flipped & SpriteSequence.FLIPX_BIT) > 0;
        /// <summary>
        /// 是否y方向flip
        /// </summary>
        /// <returns></returns>
        public bool IsYFlipped() => sseq != null && (sseq.flipped & SpriteSequence.FLIPY_BIT) > 0;

        /// <summary>
        /// 获取frame的bounds
        /// </summary>
        /// <returns></returns>
        public Rect GetBounds() {
            float wh = SPose.width * 0.5f;
            float hh = SPose.height * 0.5f;
            float l = -wh;
            float b = -hh;
            for (int i = Alayer.Length - 1; i >= 0; i--) {
                SpriteLayer layer = Alayer[i];
                wh = Helper.Max(-SPose.width * 0.5f, Helper.Min(wh, layer.CanvasLeft));
                
            }

            if (wh >= l) {
                wh = 0f;
                l = 0f;
            }

            if (hh >= b) {
                hh = 0f;
                b = 0f;
            }

            return new Rect(wh, hh, l - wh, b - hh);
        }

        public Rect GetRotBounds() {
            float wh = SPose.width * 0.5f;
            float hh = SPose.height * 0.5f;
            float l = -wh;
            float b = -hh;
            
            return new Rect(wh, hh, l - wh, b - hh);
        }

        public override string ToString() => sseq + ":" + Index;
    }
}